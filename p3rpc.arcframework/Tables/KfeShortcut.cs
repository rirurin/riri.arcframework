using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace p3rpc.arcframework.Tables;

public class KfeShortcut
{
    public static KfeShortcut FromStream(Stream stream)
        => throw new NotImplementedException();   
}

public class KfeShortcutConverter : IYamlTypeConverter
{
    public static readonly IYamlTypeConverter Instance = new KfeShortcutConverter();
    
    public bool Accepts(Type type) => type == typeof(KfeShortcut);

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
        => throw new NotImplementedException();

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        => throw new NotImplementedException();
}