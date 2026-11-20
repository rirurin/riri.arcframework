using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using p3rpc.arcframework.Tables;
using riri.modutils.StateManagement;
using RyoTune.Reloaded;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.P3RTypes;

namespace p3rpc.arcframework;

// ReSharper disable once ClassNeverInstantiated.Global
public class ArcMerger : ModuleBase<ArcContext>
{
    public override void Load()
    {
        base.Load();
        Context.UnrealObjects.OnObjectLoadedByClass<UArcAsset_Repr>(x =>
        {
            unsafe
            {
                Log.Debug($"Loaded {x.Name} @ 0x{(nint)x.Self:x}");
                var arc = x.Self->ToManaged(Context.UnrealFactory);
                ReadArc(x.Name, arc.mBuffer_);
            }
        });
    }

    public override void PostLoad()
    {
        base.PostLoad();
        var api = MustGetModule<ArcRegistry>();
        
        // AF_FldBinaryData
        api.RegisterFactory(x => Regex.IsMatch(x, @"F\d{3}_NpcExistTable"), new NpcExistFactory());
        api.RegisterFactory("NpcUnreadTable", new NpcUnreadFactory());
        api.RegisterFactory("CmmExistTable", new CmmExistFactory());
        api.RegisterFactory("SpNpcDataTable_FUKABORI", new FukaboriFactory());
        api.RegisterFactory("SpNpcDataTable_RYOSEIKATSU", new RyoseikatsuFactory());
        api.RegisterFactory("SpNpcDataTable_BENKYOUKAI", new BenkyoukaiFactory());
        // api.RegisterFactory("FldShortcutIndivTable.fbd", typeof(ShortcutIndiv), ShortcutIndiv.FromStream, ShortcutIndivConverter.Instance);
        // api.RegisterFactory("FldShortcutListTable.fbd", typeof(Shortcut), Shortcut.FromStream, ShortcutConverter.Instance);
        // api.RegisterFactory("FldKfevShortcutTable.fbd", typeof(KfeShortcut), KfeShortcut.FromStream, KfeShortcutConverter.Instance);
        api.RegisterFactory("FldPlaceNameTable", new PlaceNameFactory());
        
        // AF_ScheBinaryData
        // api.RegisterFactory("ScheMorningEventTable.fbd", typeof(MorningEvent), MorningEvent.FromStream, MorningEventConverter.Instance);
        // api.RegisterFactory("ScheTeachingEventTable.fbd", typeof(TeachingEvent), TeachingEvent.FromStream, TeachingEventConverter.Instance);
    }

    private unsafe void ReadArc(string filename, TArray<byte>* buf)
    {
        using var reader = new BinaryReader(new UnmanagedMemoryStream(buf->AllocatorInstance, buf->ArrayNum, buf->ArrayNum, FileAccess.Read));
        var api = MustGetModule<ArcRegistry>();
        var fileCount = reader.ReadInt32();
        Log.Debug($"\t{filename}: {fileCount} files");
        Span<byte> fileHead = new byte[36];
        for (var i = 0; i < fileCount; i++)
        {
            reader.BaseStream.ReadExactly(fileHead);
            fixed (byte* pFileHead = fileHead)
            {
                var pHeader = (ArcFileHeader*)pFileHead;
                Log.Debug($"\t\t{pHeader->Name}: {pHeader->Size} bytes");
                if (!api.TryGetFactory(Path.GetFileNameWithoutExtension(pHeader->Name), out var factory) 
                    || !factory.HasEntries())
                {
                    reader.BaseStream.Seek(pHeader->Size, SeekOrigin.Current);
                    continue;
                }
                // Read table
                var startOf = reader.BaseStream.Position;
                var entryCount = reader.ReadInt16();
                for (var k = 0; k < entryCount; k++)
                {
                    if (factory.TryReplace(k, out var model))
                    {
                        using var writer = new UnmanagedMemoryStream(buf->AllocatorInstance, buf->ArrayNum, buf->ArrayNum, FileAccess.Write);
                        writer.Seek(startOf + sizeof(short) + factory.SizeOf() * k, SeekOrigin.Begin);
                        Log.Debug($"REPLACE {pHeader->Name}[{k}]");
                        model.Write(writer);
                    }
                }
                reader.BaseStream.Seek(startOf + pHeader->Size, SeekOrigin.Begin);
            }   
        }
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x24)]
public unsafe struct ArcFileHeader
{
    [FieldOffset(0x0)] private fixed char NameInner[32];
    [FieldOffset(0x20)] public int Size;

    public override string ToString() => $"{Name}, {Size} bytes";

    public string Name
    {
        get
        {
            fixed (char* pName = NameInner)
            {
                var asSpan = new ReadOnlySpan<byte>(pName, 32);
                var len = asSpan.IndexOf<byte>(0) switch { -1 => 32, var v => v };
                return Encoding.UTF8.GetString((byte*)pName, len);
            }          
        }
    }
}