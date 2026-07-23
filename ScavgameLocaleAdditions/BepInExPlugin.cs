using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

namespace Marioalexsan.ScavgameLocaleAdditions;

[BepInPlugin(ScavgameLocaleAdditions.GUID, ScavgameLocaleAdditions.NAME, ScavgameLocaleAdditions.VERSION)]
public class BepInExPlugin : BaseUnityPlugin
{
    public new static ManualLogSource Logger { get; private set; } = null!;
    public new static ConfigFile Config { get; private set; } = null!;
    
    private void Awake()
    {
        Logger = base.Logger;
        Config = base.Config;
        
        var modObject = new GameObject(ScavgameLocaleAdditions.GUID, typeof(ScavgameLocaleAdditions));
        modObject.hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(modObject);
    }
}