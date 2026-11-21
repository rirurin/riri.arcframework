using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class FukaboriFactory : BaseArcTableFactory<Fukabori> 
{
    protected override Fukabori FromStream(BinaryReader reader, byte[] buf)
    {
        return new Fukabori
        {
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            Sub = reader.ReadInt16(),
            FukaboriFlag = reader.ReadFbdString(buf),
            LockFlag = reader.ReadFbdString(buf),
            AvailableOnDay = reader.ReadBoolArray(buf),
        };
    }
}

public class Fukabori : BaseArcTableEntry 
{
    [YamlField(["MajorId", "Field0"])] public short? Major { get; set; }
    [YamlField(["MinorId", "Field1"])] public short? Minor { get; set; }
    [YamlField(["SubId", "Field2"])] public short? Sub { get; set; }
    [YamlField(["FukaboriFlag", "Field3"])] public string? FukaboriFlag { get; set; }
    [YamlField(["LockFlag", "Field4"])] public string? LockFlag { get; set; }
    [YamlField(["AvailableOnDay", "Field5"])] public bool[]? AvailableOnDay { get; set; }
    
    public override void Print()
    {
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (FukaboriFlag != null) Log.Debug($"FUKABORI FLAG: {FukaboriFlag}");
        if (LockFlag != null) Log.Debug($"LOCK FLAG: {LockFlag}");
        if (AvailableOnDay != null) Log.Debug($"AVAILABLE: {AvailableOnDay.AsCalendar()}");
    }

    public override int SizeOf() => 0x1c4;
}