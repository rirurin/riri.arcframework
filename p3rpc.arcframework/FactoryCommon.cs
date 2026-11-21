using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using riri.arcframework.Interfaces;
using RyoTune.Reloaded;
using YamlDotNet.RepresentationModel;

namespace p3rpc.arcframework;

public static class FactoryCommon
{
    public static Dictionary<string, PropertyInfo> GetModelProperties(Type type)
    {
        Dictionary<string, PropertyInfo> result = [];
        foreach (var prop in type.GetProperties())
        {
            foreach (var fieldName in prop.GetCustomAttribute<YamlFieldAttribute>()?.Names ?? [prop.Name])
            {
                if (!result.TryAdd(fieldName, prop))
                {
                    Log.Warning($"The field name \"{fieldName}\" is used more than once in {type.Name}, please change this!");
                }
            }   
        }
        return result;
    }
}

public class FactoryEntries<TModel> where TModel: IArcTableEntry
{
    internal readonly Dictionary<int, TModel> _replaceEntries = [];
    internal readonly List<TModel> _addEntries = [];
    private readonly Type _modelType = typeof(TModel);
    private Dictionary<string, PropertyInfo> _modelProperties;
    
    public FactoryEntries()
    {
        _modelProperties = FactoryCommon.GetModelProperties(_modelType);
    }
    
    private TModel? GetEntry(string entryIndex, Func<TModel> ctor)
    {
        if (entryIndex.StartsWith(Constants.ADD_ENTRY))
        {
            _addEntries.Add(ctor());
            return _addEntries.Last();
        }
        if (int.TryParse(entryIndex, out var replaceIndex))
        {
            _replaceEntries.TryAdd(replaceIndex, ctor());
            return _replaceEntries[replaceIndex];
        }
        Log.Warning($"Invalid array index \"{entryIndex}\", expected either a number or a \"+\" to add a new entry");
        return default;
    }
    
    public void FromYamlString(string text, Func<TModel> ctor)
    {
        var reader = new YamlStream();
        reader.Load(new StringReader(text));
        var table = reader.Documents[0].RootNode.Cast<YamlMappingNode>() 
                    ?? throw new Exception("Expected a mapping at the top-level");
        foreach (var entry in table)
        {
            var entryIndex = entry.Key.Cast<YamlScalarNode>()?.Value ?? throw new Exception("Expected a string for the key");
            var fields = entry.Value.Cast<YamlMappingNode>() ?? throw new Exception("Expected a mapping for the array value");
            var entryModel = GetEntry(entryIndex, ctor);
            if (entryModel == null) continue;
            foreach (var field in fields)
            {
                var fieldKey = field.Key.Cast<YamlScalarNode>()?.Value ?? throw new Exception("Expected a string for the key");
                if (_modelProperties.TryGetValue(fieldKey, out var prop))
                {
                    if (PropertySetters.Instance.TryGetPropSetter(prop.PropertyType, out var propCallback))
                        propCallback(prop, entryModel, field.Value);
                }
                else
                {
                    Log.Warning($"The property \"{fieldKey}\" is not registered for {_modelType.Name}!");
                }
            }
            entryModel.Print();
        }
    }

    internal bool HasEntries() => _replaceEntries.Count > 0 || _addEntries.Count > 0;

    internal int SizeOf()
    {
        if (_replaceEntries.Count > 0) return _replaceEntries.First().Value.SizeOf();
        return _addEntries.Count > 0 ? _addEntries.First().SizeOf() : 0;
    }

    public bool TryReplace(int index, [NotNullWhen(true)] out IArcTableEntry? entry)
    {
        entry = null;
        if (_replaceEntries.TryGetValue(index, out var entryCast)) entry = entryCast;
        return entry != null;
    }

    public List<IArcTableEntry> GetAddEntries() => _addEntries.Select(x => (IArcTableEntry)x).ToList();
}

public abstract class BaseArcTableFactory<TModel> : IArcTableFactory where TModel: IArcTableEntry, new()
{
    protected readonly FactoryEntries<TModel> _entries = new();

    public void FromYamlString(string text) => _entries.FromYamlString(text, () => new());

    public IArcTableEntry Read(Stream stream)
    {
        using var reader = new BinaryReader(stream);
        var buf = new byte[365];
        return FromStream(reader, buf);
    }

    protected abstract TModel FromStream(BinaryReader reader, byte[] buf);

    public bool HasEntries() => _entries.HasEntries();
    public int SizeOf() => _entries.SizeOf();

    public bool TryReplace(int index, [NotNullWhen(true)] out IArcTableEntry? entry) 
        => _entries.TryReplace(index, out entry);

    public List<IArcTableEntry> GetAddEntries() => _entries.GetAddEntries();
}

public class PropertySetters
{
    public static readonly PropertySetters Instance = new();
    
    private readonly Dictionary<Type, Action<PropertyInfo, IArcTableEntry, YamlNode>> _modelPropertySetters = [];
    private readonly Dictionary<Type, Action<PropertyInfo, IArcTableEntry, BinaryWriter>> _writePropertyToBinary = [];

    public bool TryGetPropSetter(Type type, [NotNullWhen(true)] out Action<PropertyInfo, IArcTableEntry, YamlNode>? callback)
        => _modelPropertySetters.TryGetValue(type, out callback);
    
    public bool TryGetPropWriter(Type type, [NotNullWhen(true)] out Action<PropertyInfo, IArcTableEntry, BinaryWriter>? callback)
        => _writePropertyToBinary.TryGetValue(type, out callback);

    private PropertySetters()
    {
        _modelPropertySetters[typeof(short?)] = (prop, model, node) =>
        {
            if (!short.TryParse(node.Cast<YamlScalarNode>()?.Value, out var value)) throw new Exception("Excepted a number");
            prop.SetMethod!.Invoke(model, [value]);
        };
        _writePropertyToBinary[typeof(short?)] = (prop, model, writer) =>
        {
            var value = (short?)prop.GetMethod!.Invoke(model, []);
            if (value != null) writer.Write(value.Value);
            else writer.Seek(sizeof(short), SeekOrigin.Current);
        };
        
        _modelPropertySetters[typeof(string)] = (prop, model, node) =>
        {
            var value = node.Cast<YamlScalarNode>()?.Value ?? throw new Exception("Excepted a string");
            prop.SetMethod!.Invoke(model, [value]);
        };
        _writePropertyToBinary[typeof(string)] = (prop, model, writer) =>
        {
            var value = (string?)prop.GetMethod!.Invoke(model, []);
            var strlen = prop.GetCustomAttribute<YamlFieldAttribute>()?.Length ?? 40;
            if (value != null) writer.WriteFbdString(value, strlen);
            else writer.Seek(strlen, SeekOrigin.Current);
        };

        _modelPropertySetters[typeof(bool[])] = (prop, model, node) =>
        {
            var arrNode = node.Cast<YamlSequenceNode>() ?? throw new Exception("Excepted a sequence");
            var array = arrNode.Children.Select(x =>
            {
                if (!byte.TryParse(x.Cast<YamlScalarNode>()?.Value, out var value))
                    throw new Exception("Excepted a number");
                return value != 0;
            }).ToArray();
            prop.SetMethod!.Invoke(model, [array]);
        };
        _writePropertyToBinary[typeof(bool[])] = (prop, model, writer) =>
        {
            var value = (bool[]?)prop.GetMethod!.Invoke(model, []);
            if (value != null) writer.WriteBoolArray(value);
            else writer.Seek(365, SeekOrigin.Current);
        };
        
        _modelPropertySetters[typeof(short[])] = (prop, model, node) =>
        {
            var arrNode = node.Cast<YamlSequenceNode>() ?? throw new Exception("Excepted a sequence");
            var array = arrNode.Children.Select(x =>
            {
                if (!short.TryParse(x.Cast<YamlScalarNode>()?.Value, out var value))
                    throw new Exception("Excepted a number");
                return value;
            }).ToArray();
            prop.SetMethod!.Invoke(model, [array]);
        };
        _writePropertyToBinary[typeof(short[])] = (prop, model, writer) =>
        {
            var value = (short[]?)prop.GetMethod!.Invoke(model, []);
            var arrLen = prop.GetCustomAttribute<YamlFieldAttribute>()?.Length ?? 12;
            if (value != null) writer.WriteInt16Array(value, arrLen);
            else writer.Seek(sizeof(short) * arrLen, SeekOrigin.Current);
        };
    }
}

public abstract class BaseArcTableEntry : IArcTableEntry
{
    public void Write(Stream stream)
    {
        using var writer = new BinaryWriter(stream, Encoding.UTF8);
        foreach (var prop in GetType().GetProperties())
            if (PropertySetters.Instance.TryGetPropWriter(prop.PropertyType, out var callback))
                callback(prop, this, writer);
    }
    
    public abstract void Print();
    public abstract int SizeOf();
}

public class YamlFieldAttribute(string[] names, int length = 40) : Attribute
{
    public string[] Names { get; } = names;
    public int Length { get; } = length;
}