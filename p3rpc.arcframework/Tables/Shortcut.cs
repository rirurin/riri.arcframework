using RyoTune.Reloaded;

namespace p3rpc.arcframework.Tables;

public class ShortcutFactory : BaseArcTableFactory<Shortcut> 
{
    protected override Shortcut FromStream(BinaryReader reader, byte[] buf)
    {
        return new Shortcut
        {
            TableId = reader.ReadInt16(),
            Major = reader.ReadInt16(),
            Minor = reader.ReadInt16(),
            Sub = reader.ReadInt16(),
            Shortcuts = reader.ReadInt16Array(buf),
        };
    }
}

public class Shortcut : BaseArcTableEntry 
{
    [YamlField(["TableId", "Field0"])] public short? TableId { get; set; }
    [YamlField(["MajorId", "Field1"])] public short? Major { get; set; }
    [YamlField(["MinorId", "Field2"])] public short? Minor { get; set; }
    [YamlField(["SubId", "Field3"])] public short? Sub { get; set; }
    [YamlField(["Shortcuts", "Field4"], 12)] public short[]? Shortcuts { get; set; }
    
    public override void Print()
    {
        if (TableId.HasValue) Log.Debug($"TABLE ID: {TableId.Value}");
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (Shortcuts != null) Log.Debug($"SHORTCUTS: [{string.Join(",", Shortcuts)}]");
    }

    public override int SizeOf() => 0x20;
}