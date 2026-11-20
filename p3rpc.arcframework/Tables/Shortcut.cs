using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace p3rpc.arcframework.Tables;

public class Shortcut
{
    public short TableId { get; set; }
    public short Major { get; set; }
    public short Minor { get; set; }
    
    public static Shortcut FromStream(Stream stream)
        => throw new NotImplementedException();
}

public class ShortcutConverter : IYamlTypeConverter
{
    public static readonly IYamlTypeConverter Instance = new ShortcutConverter();
    
    public bool Accepts(Type type) => type == typeof(Shortcut);

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
        => throw new NotImplementedException();

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        => throw new NotImplementedException();
}