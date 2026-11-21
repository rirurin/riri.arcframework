using p3rpc.arcframework.Configuration;
using Reloaded.Hooks.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using riri.modutils.ContextRyoTune;
using riri.yamlscans.ReloadedII;
using RyoTune.Reloaded;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Interfaces;

namespace p3rpc.arcframework;

public class ArcContext : RyoTuneContext
{
    
    public IReloadedHooks Hooks { get; }
    public IUnrealObjects UnrealObjects { get; }
    public IUnrealFactory UnrealFactory { get; }
    public IUnrealMemory UnrealMemory { get; }
    
    public ArcContext(IModConfig modConfig, IModLoader modLoader, ILogger log, IConfigurable userConfig, IMod mod, 
        IReloadedHooks hooks) : base(modConfig, modLoader, log, userConfig, mod, null, null)
    {
        UnrealObjects = YamlScans.GetDependency<IUnrealObjects>();
        UnrealFactory = YamlScans.GetDependency<IUnrealFactory>();
        UnrealMemory = YamlScans.GetDependency<IUnrealMemory>();
        Hooks = hooks;
        Log.LogLevel = Config.LogLevel;
    }

    public Config Config
    {
        get => (Config)ConfigInner!;
        set => ConfigInner = value;
    }

    public override void OnConfigUpdated(IConfigurable newConfig)
    {
        base.OnConfigUpdated(newConfig);
        Log.LogLevel = Config.LogLevel;
    }
}