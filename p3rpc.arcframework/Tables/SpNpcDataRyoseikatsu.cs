using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class RyoseikatsuFactory : BaseArcTableFactory<Ryoseikatsu> 
{
    protected override Ryoseikatsu FromStream(BinaryReader reader, byte[] buf)
    {
        return new Ryoseikatsu
        {
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            Sub = reader.ReadInt16(),
            WhichFlag = reader.ReadFbdString(buf),
            UnkFlag = reader.ReadFbdString(buf),
            DormAFlag = reader.ReadFbdString(buf),
            DormBFlag = reader.ReadFbdString(buf),
            AvailableOnDay = reader.ReadBoolArray(buf),
        };
    }
}

public class Ryoseikatsu : BaseArcTableEntry 
{
    [YamlField(["MajorId", "Field0"])] public short? Major { get; set; }
    [YamlField(["MinorId", "Field1"])] public short? Minor { get; set; }
    [YamlField(["SubId", "Field2"])] public short? Sub { get; set; }
    [YamlField(["WhichFlag", "Field3"])] public string? WhichFlag { get; set; }
    [YamlField(["UnkFlag", "Field4"])] public string? UnkFlag { get; set; }
    [YamlField(["DormAFlag", "Field5"])] public string? DormAFlag { get; set; }
    [YamlField(["DormBFlag", "Field6"])] public string? DormBFlag { get; set; }
    [YamlField(["AvailableOnDay", "Field7"])] public bool[]? AvailableOnDay { get; set; }
    
    public override void Print()
    {
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (WhichFlag != null) Log.Debug($"WHICH FLAG: {WhichFlag}");
        if (UnkFlag != null) Log.Debug($"UNK FLAG: {UnkFlag}");
        if (DormAFlag != null) Log.Debug($"DORM A FLAG: {DormAFlag}");
        if (DormBFlag != null) Log.Debug($"DORM B FLAG: {DormBFlag}");
        if (AvailableOnDay != null) Log.Debug($"AVAILABLE: {AvailableOnDay.AsCalendar()}");
    }

    public override int SizeOf() => 0x214;
}