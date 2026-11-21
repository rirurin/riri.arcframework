using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class ShortcutIndivFactory : BaseArcTableFactory<ShortcutIndiv> 
{
    protected override ShortcutIndiv FromStream(BinaryReader reader, byte[] buf)
    {
        return new ShortcutIndiv
        {
            TableId = reader.ReadInt16(),
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            Sub = reader.ReadInt16(),
            Unk1 = reader.ReadInt16(),
            Unk2 = reader.ReadInt16(),
            EnableFlag = reader.ReadFbdString(buf),
            MonthStart = reader.ReadInt16(),
            DayStart = reader.ReadInt16(),
            MonthEnd = reader.ReadInt16(),
            DayEnd = reader.ReadInt16(),
            TimeAvailable = reader.ReadInt16(),
            DisableFlag0 = reader.ReadFbdString(buf),
            DisableFlag1 = reader.ReadFbdString(buf),
            DisableFlag2 = reader.ReadFbdString(buf),
            DisableFlag3 = reader.ReadFbdString(buf),
            DisableFlag4 = reader.ReadFbdString(buf),
        };
    }
}

public class ShortcutIndiv : BaseArcTableEntry 
{
    [YamlField(["TableId", "Field0"])] public short? TableId { get; set; }
    [YamlField(["MajorId", "Field1"])] public short? Major { get; set; }
    [YamlField(["MinorId", "Field2"])] public short? Minor { get; set; }
    [YamlField(["SubId", "Field3"])] public short? Sub { get; set; }
    [YamlField(["Unk1", "Field4"])] public short? Unk1 { get; set; }
    [YamlField(["Unk2", "Field5"])] public short? Unk2 { get; set; }
    [YamlField(["EnableFlag", "Field6"])] public string? EnableFlag { get; set; }
    [YamlField(["MonthStart", "Field7"])] public short? MonthStart { get; set; }
    [YamlField(["DayStart", "Field8"])] public short? DayStart { get; set; }
    [YamlField(["MonthEnd", "Field9"])] public short? MonthEnd { get; set; }
    [YamlField(["DayEnd", "Field10"])] public short? DayEnd { get; set; }
    [YamlField(["TimeAvailable", "Field11"])] public short? TimeAvailable { get; set; }
    [YamlField(["DisableFlag0", "Field12"])] public string? DisableFlag0 { get; set; }
    [YamlField(["DisableFlag1", "Field13"])] public string? DisableFlag1 { get; set; }
    [YamlField(["DisableFlag2", "Field14"])] public string? DisableFlag2 { get; set; }
    [YamlField(["DisableFlag3", "Field15"])] public string? DisableFlag3 { get; set; }
    [YamlField(["DisableFlag4", "Field16"])] public string? DisableFlag4 { get; set; }
    
    public override void Print()
    {
        if (TableId.HasValue) Log.Debug($"TABLE ID: {TableId.Value}");
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (Unk1.HasValue) Log.Debug($"UNK1: {Unk1.Value}");
        if (Unk2.HasValue) Log.Debug($"UNK2: {Unk2.Value}");
        if (EnableFlag != null) Log.Debug($"ENABLE FLAG: {EnableFlag}");
        if (MonthStart.HasValue) Log.Debug($"MONTH START: {MonthStart.Value}");
        if (DayStart.HasValue) Log.Debug($"DAY START: {DayStart.Value}");
        if (MonthEnd.HasValue) Log.Debug($"MONTH END: {MonthEnd.Value}");
        if (DayEnd.HasValue) Log.Debug($"DAY END: {DayEnd.Value}");
        // In decimal: ABC, where C is available in day, B is available at night and A is available in Dark Hour
        // So 11 would be available at day and night
        if (TimeAvailable.HasValue) Log.Debug($"TIME AVAILABLE: {TimeAvailable.Value}");
        if (DisableFlag0 != null) Log.Debug($"DISABLE FLAG[0]: {DisableFlag0}");
        if (DisableFlag1 != null) Log.Debug($"DISABLE FLAG[1]: {DisableFlag1}");
        if (DisableFlag2 != null) Log.Debug($"DISABLE FLAG[2]: {DisableFlag2}");
        if (DisableFlag3 != null) Log.Debug($"DISABLE FLAG[3]: {DisableFlag3}");
        if (DisableFlag4 != null) Log.Debug($"DISABLE FLAG[4]: {DisableFlag4}");
    }

    public override int SizeOf() => 0x106;
}