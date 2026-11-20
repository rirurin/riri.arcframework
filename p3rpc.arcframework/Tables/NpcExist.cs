using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class NpcExistFactory : BaseArcTableFactory<NpcExist> 
{
    protected override NpcExist FromStream(BinaryReader reader, byte[] buf)
    {
        return new NpcExist
        {
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            EnableBitflag0 = reader.ReadFbdString(buf),
            EnableBitflag1 = reader.ReadFbdString(buf),
            EnableBitflag2 = reader.ReadFbdString(buf),
            DisableBitflag0 = reader.ReadFbdString(buf),
            DisableBitflag1 = reader.ReadFbdString(buf),
            DisableBitflag2 = reader.ReadFbdString(buf),
            AvailableOnDay = reader.ReadBoolArray(buf),
            AvailableOnNight = reader.ReadBoolArray(buf)
        };
    }
}

public class NpcExist : BaseArcTableEntry
{
    [YamlField(["Major", "Field0"])] public short? Major { get; set; }
    [YamlField(["Minor", "Field1"])] public short? Minor { get; set; }
    [YamlField(["EnableBitflag0", "Field2"])] public string? EnableBitflag0 { get; set; }
    [YamlField(["EnableBitflag1", "Field3"])] public string? EnableBitflag1 { get; set; }
    [YamlField(["EnableBitflag2", "Field4"])] public string? EnableBitflag2 { get; set; }
    [YamlField(["DisableBitflag0", "Field5"])] public string? DisableBitflag0 { get; set; }
    [YamlField(["DisableBitflag1", "Field6"])] public string? DisableBitflag1 { get; set; }
    [YamlField(["DisableBitflag2", "Field7"])] public string? DisableBitflag2 { get; set; }
    [YamlField(["AvailableOnDay", "Field8"])] public bool[]? AvailableOnDay { get; set; }
    [YamlField(["AvailableOnNight", "Field9"])] public bool[]? AvailableOnNight { get; set; }
    
    public override void Print()
    {
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (EnableBitflag0 != null) Log.Debug($"ENABLE FLAG[0]: {EnableBitflag0}");
        if (EnableBitflag1 != null) Log.Debug($"ENABLE FLAG[1]: {EnableBitflag1}");
        if (EnableBitflag2 != null) Log.Debug($"ENABLE FLAG[2]: {EnableBitflag2}");
        if (DisableBitflag0 != null) Log.Debug($"DISABLE FLAG[0]: {DisableBitflag0}");
        if (DisableBitflag1 != null) Log.Debug($"DISABLE FLAG[1]: {DisableBitflag1}");
        if (DisableBitflag2 != null) Log.Debug($"DISABLE FLAG[2]: {DisableBitflag2}");
        if (AvailableOnDay != null) Log.Debug($"AVAILABLE DAY: {AvailableOnDay.AsCalendar()}");
        if (AvailableOnNight != null) Log.Debug($"AVAILABLE NIGHT: {AvailableOnNight.AsCalendar()}");
    }

    public override int SizeOf() => 0x3ce;
}