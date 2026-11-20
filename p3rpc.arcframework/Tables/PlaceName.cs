using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class PlaceNameFactory : BaseArcTableFactory<PlaceName> 
{
    protected override PlaceName FromStream(BinaryReader reader, byte[] buf)
    {
        return new PlaceName
        {
            TableId = reader.ReadInt16(),
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            Sub = reader.ReadInt16(),
            AccessFlag = reader.ReadFbdString(buf),
            Field30 = reader.ReadInt16(),
            Field32 = reader.ReadInt16(),
            Field34 = reader.ReadInt16(),
        };
    }
}

public class PlaceName : BaseArcTableEntry 
{
    [YamlField(["TableId", "Field0"])] public short? TableId { get; set; }
    [YamlField(["Major", "Field1"])] public short? Major { get; set; }
    [YamlField(["Minor", "Field2"])] public short? Minor { get; set; }
    [YamlField(["Sub", "Field3"])] public short? Sub { get; set; }
    [YamlField(["AccessFlag", "Field4"])] public string? AccessFlag { get; set; }
    [YamlField(["Field30", "Field5"])] public short? Field30 { get; set; }
    [YamlField(["Field32", "Field6"])] public short? Field32 { get; set; }
    [YamlField(["Field34", "Field7"])] public short? Field34 { get; set; }
    
    public override void Print()
    {
        if (TableId.HasValue) Log.Debug($"TABLE ID: {TableId.Value}");
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (AccessFlag != null) Log.Debug($"WHICH FLAG: {AccessFlag}");
        if (Field30.HasValue) Log.Debug($"FIELD30: {Field30.Value}");
        if (Field32.HasValue) Log.Debug($"FIELD32: {Field32.Value}");
        if (Field34.HasValue) Log.Debug($"FIELD34: {Field34.Value}");
    }

    public override int SizeOf() => 0x36;
}