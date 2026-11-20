using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace p3rpc.arcframework.Tables;

public class TeachingEvent
{
    public byte[] Data { get; set; }

    public static TeachingEvent FromStream(Stream stream)
        => throw new NotImplementedException();
}

public class TeachingEventConverter : IYamlTypeConverter
{
    public static readonly IYamlTypeConverter Instance = new TeachingEventConverter();
    
    public bool Accepts(Type type) => type == typeof(TeachingEvent);

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
        => throw new NotImplementedException();

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        => throw new NotImplementedException();
}