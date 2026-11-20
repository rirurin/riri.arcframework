using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace p3rpc.arcframework.Tables;

public class ShortcutIndiv
{
    public static ShortcutIndiv FromStream(Stream stream)
        => throw new NotImplementedException();
}

public class ShortcutIndivConverter : IYamlTypeConverter
{
    public static readonly IYamlTypeConverter Instance = new ShortcutIndivConverter();
    
    public bool Accepts(Type type) => type == typeof(ShortcutIndiv);

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
        => throw new NotImplementedException();

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        => throw new NotImplementedException();
}