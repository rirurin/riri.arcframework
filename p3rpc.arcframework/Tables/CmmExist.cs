using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class CmmExistFactory : BaseArcTableFactory<CmmExist> 
{
    protected override CmmExist FromStream(BinaryReader reader, byte[] buf)
    {
        return new CmmExist
        {
            ArcanaId = reader.ReadInt16(),
            CmmEnableBitflag0 = reader.ReadFbdString(buf), // CMM_01MAGICIAN___CMM_OK
            CmmEnableBitflag1 = reader.ReadFbdString(buf), // CMM_02POPESS_____PRE_OPEN
            CmmEnableBitflag2 = reader.ReadFbdString(buf),
            CmmDisableBitflag0 = reader.ReadFbdString(buf), // CMM_02POPESS_____PLAY_NG
            CmmDisableBitflag1 = reader.ReadFbdString(buf),
            CmmDisableBitflag2 = reader.ReadFbdString(buf),
            CmmAvailableOnDay = reader.ReadBoolArray(buf),
            NormalEnableBitflag0 = reader.ReadFbdString(buf),
            NormalEnableBitflag1 = reader.ReadFbdString(buf),
            NormalEnableBitflag2 = reader.ReadFbdString(buf),
            NormalDisableBitflag0 = reader.ReadFbdString(buf),
            NormalDisableBitflag1 = reader.ReadFbdString(buf),
            NormalDisableBitflag2 = reader.ReadFbdString(buf),
            NormalAvailableOnDay = reader.ReadBoolArray(buf),
        };
    }
}

public class CmmExist : BaseArcTableEntry 
{
    [YamlField(["ArcanaId", "Field0"])] public short? ArcanaId { get; set; }
    [YamlField(["CmmEnableBitflag0", "Field1"])] public string? CmmEnableBitflag0 { get; set; }
    [YamlField(["CmmEnableBitflag1", "Field2"])] public string? CmmEnableBitflag1 { get; set; }
    [YamlField(["CmmEnableBitflag2", "Field3"])] public string? CmmEnableBitflag2 { get; set; }
    [YamlField(["CmmDisableBitflag0", "Field4"])] public string? CmmDisableBitflag0 { get; set; }
    [YamlField(["CmmDisableBitflag1", "Field5"])] public string? CmmDisableBitflag1 { get; set; }
    [YamlField(["CmmDisableBitflag2", "Field6"])] public string? CmmDisableBitflag2 { get; set; }
    [YamlField(["CmmAvailableOnDay", "Field7"])] public bool[]? CmmAvailableOnDay { get; set; }
    [YamlField(["NormalEnableBitflag0", "Field8"])] public string? NormalEnableBitflag0 { get; set; }
    [YamlField(["NormalEnableBitflag1", "Field9"])] public string? NormalEnableBitflag1 { get; set; }
    [YamlField(["NormalEnableBitflag2", "Field10"])] public string? NormalEnableBitflag2 { get; set; }
    [YamlField(["NormalDisableBitflag0", "Field11"])] public string? NormalDisableBitflag0 { get; set; }
    [YamlField(["NormalDisableBitflag1", "Field12"])] public string? NormalDisableBitflag1 { get; set; }
    [YamlField(["NormalDisableBitflag2", "Field13"])] public string? NormalDisableBitflag2 { get; set; }
    [YamlField(["NormalAvailableOnDay", "Field14"])] public bool[]? NormalAvailableOnDay { get; set; }
    
    public override void Print()
    {
        if (ArcanaId.HasValue) Log.Debug($"ARCANA ID: {ArcanaId.Value}");
        if (CmmEnableBitflag0 != null) Log.Debug($"CMM ENABLE FLAG[0]: {CmmEnableBitflag0}");
        if (CmmEnableBitflag1 != null) Log.Debug($"CMM ENABLE FLAG[1]: {CmmEnableBitflag1}");
        if (CmmEnableBitflag2 != null) Log.Debug($"CMM ENABLE FLAG[2]: {CmmEnableBitflag2}");
        if (CmmDisableBitflag0 != null) Log.Debug($"CMM DISABLE FLAG[0]: {CmmDisableBitflag0}");
        if (CmmDisableBitflag1 != null) Log.Debug($"CMM DISABLE FLAG[1]: {CmmDisableBitflag1}");
        if (CmmDisableBitflag2 != null) Log.Debug($"CMM DISABLE FLAG[2]: {CmmDisableBitflag2}");
        if (CmmAvailableOnDay != null) Log.Debug($"CMM AVAILABLE CALENDAR: {CmmAvailableOnDay.AsCalendar()}");
        if (NormalEnableBitflag0 != null) Log.Debug($"NORMAL ENABLE FLAG[0]: {NormalEnableBitflag0}");
        if (NormalEnableBitflag1 != null) Log.Debug($"NORMAL ENABLE FLAG[1]: {NormalEnableBitflag1}");
        if (NormalEnableBitflag2 != null) Log.Debug($"NORMAL ENABLE FLAG[2]: {NormalEnableBitflag2}");
        if (NormalDisableBitflag0 != null) Log.Debug($"NORMAL DISABLE FLAG[0]: {NormalDisableBitflag0}");
        if (NormalDisableBitflag1 != null) Log.Debug($"NORMAL DISABLE FLAG[1]: {NormalDisableBitflag1}");
        if (NormalDisableBitflag2 != null) Log.Debug($"NORMAL DISABLE FLAG[2]: {NormalDisableBitflag2}");
        if (NormalAvailableOnDay != null) Log.Debug($"NORMAL AVAILABLE CALENDAR: {NormalAvailableOnDay.AsCalendar()}");
    }

    public override int SizeOf() => 0x4bc;
}