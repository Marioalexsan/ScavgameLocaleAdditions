using UnityEngine;

namespace Marioalexsan.ScavgameLocaleAdditions;

static class Utils
{
    public static string? CurrentLimbName { get; private set; }

    public static Dictionary<string, string> LimbKeysToRemap = new()
    {
        ["limbmuscle"] = "muscle",
        ["limbinfected"] = "infected",
        ["limbskin"] = "skin",
        ["pain"] = "pain",
    };
    public static Dictionary<string, List<string>> TextOptionsPerLimb;

    static Utils()
    {
        SetLimb(null);
        TextOptionsPerLimb = new(StringComparer.InvariantCultureIgnoreCase)
        {
            ["Head"] = [],
            ["UpTorso"] = ["Torso"],
            ["DownTorso"] = ["Abdomen"],
            ["UpArmF"] = ["UpArm", "Arm"],
            ["UpArmB"] = ["UpArm", "Arm"],
            ["DownArmF"] = ["DownArm", "Arm"],
            ["DownArmB"] = ["DownArm", "Arm"],
            ["HandF"] = ["Hand"],
            ["HandB"] = ["Hand"],
            ["ThighF"] = ["Thigh", "Leg"],
            ["ThighB"] = ["Thigh", "Leg"],
            ["CrusF"] = ["Crus", "Leg"],
            ["CrusB"] = ["Crus", "Leg"],
            ["FootF"] = ["Foot"],
            ["FootB"] = ["Foot"],
        };
        
        // The limb key itself is always the first preference
        foreach (var limb in TextOptionsPerLimb)
            limb.Value.Insert(0, limb.Key);
    }

    public static void SetLimb(Limb? limb)
    {
        if (limb == null)
        {
            CurrentLimbName = null;
            return;
        }

        CurrentLimbName = limb.gameObject.name.ToLowerInvariant();
    }

    public static string TryRemapLimbText(string original, int chr)
    {
        if (CurrentLimbName == null || !LimbKeysToRemap.TryGetValue(original, out var keySuffix))
            return original;
        
        if (!TextOptionsPerLimb.TryGetValue(CurrentLimbName, out var localeKeyOptions))
            return original;

        if (!(0 <= chr && chr < Locale.currentLang.character.Length))
            return original;

        foreach (var limbPrefix in localeKeyOptions)
        {
            var specificLimbKey = limbPrefix.ToLowerInvariant() + keySuffix;
            
            if (Locale.currentLang.character[chr].ContainsKey(specificLimbKey))
            {
                BepInExPlugin.Logger.LogDebug("Using remapped key " + specificLimbKey + " for limb " + CurrentLimbName);
                return specificLimbKey;
            }
        }

        return original;
    }

    public static Sprite? LoadImageReplacement(string desiredTex, Sprite original)
    {
        try
        {
            _ = Locale.currentLang.other.TryGetValue("texreplacement-" + desiredTex, out var path);

            if (path == null)
            {
                BepInExPlugin.Logger.LogDebug($"No replacement image present in locale for {desiredTex}.");
                return null;
            }

            var fullPath = Path.Combine(Application.dataPath, "Lang", path);

            if (!File.Exists(fullPath))
            {
                BepInExPlugin.Logger.LogWarning($"Couldn't load replacement image \"{fullPath}\" for {desiredTex}! File does not exist.");
                return null;
            }

            var data = File.ReadAllBytes(fullPath);
            var texture = new Texture2D(1, 1);
            texture.LoadImage(data, true);

            BepInExPlugin.Logger.LogDebug($"Loaded replacement image \"{fullPath}\" for {desiredTex}.");
            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(texture.width / 2f, texture.height / 2f)
            );
        }
        catch (Exception e)
        {
            BepInExPlugin.Logger.LogWarning($"Couldn't load replacement image for {desiredTex}! An exception was thrown: {e.Message}.");
            return null;
        }
    }
}