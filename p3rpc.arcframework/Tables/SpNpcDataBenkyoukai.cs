using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class BenkyoukaiFactory : BaseArcTableFactory<Benkyoukai> 
{
    protected override Benkyoukai FromStream(BinaryReader reader, byte[] buf)
    {
        return new Benkyoukai
        {
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            Sub = reader.ReadInt16(),
            StudyFlag = reader.ReadFbdString(buf),
            AvailableOnDay = reader.ReadBoolArray(buf),
        };
    }
}

public class Benkyoukai : BaseArcTableEntry 
{
    [YamlField(["Major", "Field0"])] public short? Major { get; set; }
    [YamlField(["Minor", "Field1"])] public short? Minor { get; set; }
    [YamlField(["Sub", "Field2"])] public short? Sub { get; set; }
    [YamlField(["StudyFlag", "Field3"])] public string? StudyFlag { get; set; }
    [YamlField(["AvailableOnDay", "Field4"])] public bool[]? AvailableOnDay { get; set; }
    
    public override void Print()
    {
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (StudyFlag != null) Log.Debug($"WHICH FLAG: {StudyFlag}");
        if (AvailableOnDay != null) Log.Debug($"AVAILABLE: {AvailableOnDay.AsCalendar()}");
    }

    public override int SizeOf() => 0x19c;
}