using System.Diagnostics.CodeAnalysis;
using Reloaded.Mod.Interfaces;
using riri.arcframework.Interfaces;
using riri.modutils.StateManagement;
using RyoTune.Reloaded;

namespace p3rpc.arcframework;

// ReSharper disable once ClassNeverInstantiated.Global
public class ArcRegistry : ModuleBase<ArcContext>, IArcTableRegister
{
    private Dictionary<string, IArcTableFactory> FactoryByFilename = [];
    private List<(Func<string, bool>, IArcTableFactory)> FactoryByFilePattern = [];
    private readonly Dictionary<string, List<string>> PendingYamls = [];

    public void RegisterFactory(string filename, IArcTableFactory tableFactory)
    {
        if (!FactoryByFilename.TryAdd(filename, tableFactory))
        {
            Log.Warning($"A factory for \"{filename}\" already exists");
        }
    }
    
    public void RegisterFactory(Func<string, bool> nameMatch, IArcTableFactory tableFactory)
        => FactoryByFilePattern.Add((nameMatch, tableFactory));

    public override void Load()
    {
        base.Load();
        Context.ModLoader!.AddOrReplaceController<IArcTableRegister>(Context.Mod, this);
    }

    public override void Unload()
    {
        base.Unload();
        Context.ModLoader!.RemoveController<IArcTableRegister>();
    }

    public bool TryGetFactory(string filename, [NotNullWhen(true)] out IArcTableFactory? result)
    {
        result = null;
        if (FactoryByFilename.TryGetValue(filename, out var table)) result = table;
        else foreach (var (pattern, table2) in FactoryByFilePattern)
        {
            if (!pattern(filename)) continue;
            result = table2;
            break;
        }
        return result != null;
    }

    public int GetTotalAddedEntrySize()
    {
        return FactoryByFilename
            .Select(x => x.Value.GetAddEntries().Count * x.Value.SizeOf())
            .Concat(FactoryByFilePattern 
                .Select(x => x.Item2.GetAddEntries().Count * x.Item2.SizeOf()))
            .Sum();
    }

    public override void OnModLoaderInitialized()
    {
        base.OnModLoaderInitialized();
        foreach (var (file, yamls) in PendingYamls)
        {
            if (!TryGetFactory(file, out var factory)) continue;
            foreach (var yaml in yamls) factory.FromYamlFile(yaml);
        }
    }
    
    public override void OnModLoading(IMod mod, IModConfig modConfig)
    {
        base.OnModLoading(mod, modConfig);
        if (!modConfig.ModDependencies.Contains(Context.ModConfig!.ModId)) return;
        var assetFolder = Path.Join(Context.ModLoader!.GetDirectoryForModId(modConfig.ModId), "ArcAsset");
        if (!Path.Exists(assetFolder)) return;
        var arcYamls = Directory.EnumerateFiles(assetFolder, "*.*", SearchOption.AllDirectories)
            .Where(x =>
            {
                var extension = Path.GetExtension(x);
                return extension != string.Empty && Constants.YAML_EXTENSION.Contains(extension[1..]);
            });
        foreach (var path in arcYamls)
        {
            var key = Path.GetFileNameWithoutExtension(path);
            PendingYamls.TryAdd(key, []);
            PendingYamls[key].Add(path);
        }
    }
}