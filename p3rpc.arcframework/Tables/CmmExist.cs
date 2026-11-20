using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class CmmExistFactory : BaseArcTableFactory<CmmExist> 
{
    protected override CmmExist FromStream(BinaryReader reader, byte[] buf)
    {
        return new CmmExist
        {
            ArcanaId = reader.ReadInt16(),
            OkBitflag = reader.ReadFbdString(buf), // CMM_01MAGICIAN___CMM_OK
            PreOpenBitflag = reader.ReadFbdString(buf), // CMM_02POPESS_____PRE_OPEN
            Field3 = reader.ReadFbdString(buf),
            NgplusBitflag = reader.ReadFbdString(buf, 120), // CMM_02POPESS_____PLAY_NG
            AvailableOnDay = reader.ReadBoolArray(buf),
            NpcBitflag = reader.ReadFbdString(buf, 120), // CMM_02POPESS_____NPC
            SysHolidayFlag = reader.ReadFbdString(buf), // SYS_HOLIDAY
            NationalHolidayFlag = reader.ReadFbdString(buf), // CMM_NATIONAL_HOLIDAY
            AvailableOnHoliday = reader.ReadBoolArray(buf)
        };
    }
}

public class CmmExist : BaseArcTableEntry 
{
    [YamlField(["ArcanaId", "Field0"])] public short? ArcanaId { get; set; }
    [YamlField(["OkBitflag", "Field1"])] public string? OkBitflag { get; set; }
    [YamlField(["PreOpenBitflag", "Field2"])] public string? PreOpenBitflag { get; set; }
    [YamlField(["Field3"])] public string? Field3 { get; set; }
    [YamlField(["NGPlusBitflag", "Field4"], 120)] public string? NgplusBitflag { get; set; }
    [YamlField(["AvailableOnDay", "Field5"])] public bool[]? AvailableOnDay { get; set; }
    [YamlField(["NPCBitflag", "Field6"], 120)] public string? NpcBitflag { get; set; }
    [YamlField(["SysHolidayFlag", "Field7"])] public string? SysHolidayFlag { get; set; }
    [YamlField(["NationalHolidayFlag", "Field8"])] public string? NationalHolidayFlag { get; set; }
    [YamlField(["AvailableOnHolilday", "Field9"])] public bool[]? AvailableOnHoliday { get; set; }
    
    public override void Print()
    {
        if (ArcanaId.HasValue) Log.Debug($"ARCANA ID: {ArcanaId.Value}");
        if (OkBitflag != null) Log.Debug($"OK BITFLAG: {OkBitflag}");
        if (PreOpenBitflag != null) Log.Debug($"PREOPEN BITFLAG: {PreOpenBitflag}");
        if (Field3 != null) Log.Debug(Field3);
        if (NgplusBitflag != null) Log.Debug($"NGPLUS BITFLAG: {NgplusBitflag}");
        if (AvailableOnDay != null) Log.Debug($"AVAILABLE CALENDAR: {AvailableOnDay.AsCalendar()}");
        if (NpcBitflag != null) Log.Debug($"NPC BITFLAG: {NpcBitflag}");
        if (SysHolidayFlag != null) Log.Debug($"SYS HOLIDAY: {SysHolidayFlag}");
        if (NationalHolidayFlag != null) Log.Debug($"NATIONAL HOLIDAY: {NationalHolidayFlag}");
        if (AvailableOnHoliday != null) Log.Debug($"AVAILABLE CALENDAR (HOLIDAY): {AvailableOnHoliday.AsCalendar()}");
    }

    public override int SizeOf() => 0x4bc;
}