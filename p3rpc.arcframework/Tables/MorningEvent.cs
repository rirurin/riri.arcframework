using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace p3rpc.arcframework.Tables;

public class MorningEvent
{
    public byte[] Data { get; set; }
    
    public static MorningEvent FromStream(Stream stream)
        => throw new NotImplementedException();
}

public class MorningEventConverter : IYamlTypeConverter
{
    public static readonly IYamlTypeConverter Instance = new MorningEventConverter();
    
    public bool Accepts(Type type) => type == typeof(MorningEvent);

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer rootDeserializer)
        => throw new NotImplementedException();

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        => throw new NotImplementedException();
}