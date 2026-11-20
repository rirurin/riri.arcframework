using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class NpcUnreadFactory : BaseArcTableFactory<NpcUnread> 
{
    protected override NpcUnread FromStream(BinaryReader reader, byte[] buf)
    {
        return new NpcUnread
        {
            Bitflag = reader.ReadFbdString(buf),
            AvailableOnDay0 = reader.ReadBoolArray(buf),
            AvailableOnDay1 = reader.ReadBoolArray(buf)
        };
    }
}

public class NpcUnread : BaseArcTableEntry
{
    [YamlField(["Bitflag", "Field0"])] public string? Bitflag { get; set; }
    [YamlField(["AvailableOnDay0", "Field1"])] public bool[]? AvailableOnDay0 { get; set; }
    [YamlField(["AvailableOnDay1", "Field2"])] public bool[]? AvailableOnDay1 { get; set; }
    
    public override void Print()
    {
        if (Bitflag != null) Log.Debug($"FLAG: {Bitflag}");
        if (AvailableOnDay0 != null) Log.Debug($"AVAILABLE[0]: {AvailableOnDay0.AsCalendar()}");
        if (AvailableOnDay1 != null) Log.Debug($"AVAILABLE[1]: {AvailableOnDay1.AsCalendar()}");
    }

    public override int SizeOf() => 0x302;
}