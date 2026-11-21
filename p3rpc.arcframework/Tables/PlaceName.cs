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
            ShowFloorNo = reader.ReadInt16(),
            FloorNo = reader.ReadInt16(),
            MinimapPlace = reader.ReadInt16(),
        };
    }
}

public class PlaceName : BaseArcTableEntry 
{
    [YamlField(["TableId", "Field0"])] public short? TableId { get; set; }
    [YamlField(["MajorId", "Field1"])] public short? Major { get; set; }
    [YamlField(["MinorId", "Field2"])] public short? Minor { get; set; }
    [YamlField(["SubId", "Field3"])] public short? Sub { get; set; }
    [YamlField(["AccessFlag", "Field4"])] public string? AccessFlag { get; set; }
    [YamlField(["ShowFloorNo", "Field5"])] public short? ShowFloorNo { get; set; }
    [YamlField(["FloorNo", "Field6"])] public short? FloorNo { get; set; }
    [YamlField(["MinimapPlace", "Field7"])] public short? MinimapPlace { get; set; }
    
    public override void Print()
    {
        if (TableId.HasValue) Log.Debug($"TABLE ID: {TableId.Value}");
        if (Major.HasValue) Log.Debug($"MAJOR ID: {Major.Value}");
        if (Minor.HasValue) Log.Debug($"MINOR ID: {Minor.Value}");
        if (Sub.HasValue) Log.Debug($"SUB ID: {Sub.Value}");
        if (AccessFlag != null) Log.Debug($"ACCESS FLAG: {AccessFlag}");
        if (ShowFloorNo.HasValue) Log.Debug($"SHOW FLOOR NO: {ShowFloorNo.Value}");
        if (FloorNo.HasValue) Log.Debug($"FLOOR NO: {FloorNo.Value}");
        // 0: School, 1: Base, 2: Mall, 3: Club, 4: Station Plaza
        // 5: Back Street, 6: Station, 7: Strip Mall, 8: Shrine, 9: Beach
        // 10: Forest, 11: Inn, 12: Hot Springs, 13: Tartarus, 14: Monorail
        // 15: Hotel, 16: Bridge, 17: Military Base
        if (MinimapPlace.HasValue) Log.Debug($"MINIMAP PLACE: {MinimapPlace.Value}");
    }

    public override int SizeOf() => 0x36;
}