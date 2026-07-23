using HarmonyLib;

namespace Marioalexsan.ScavgameLocaleAdditions.HarmonyPatches;

static class Locale_Patch
{
    [HarmonyPatch(typeof(Locale), nameof(Locale.GetCharacter), [typeof(string), typeof(int)])]
    public static class GetCharacter2
    {
        public static void Prefix(ref string str, int chr)
        {
            BepInExPlugin.Logger.LogDebug("Playing " + str + " for " + chr);
            str = Utils.TryRemapLimbText(str, chr);
            BepInExPlugin.Logger.LogDebug("Playing remapped " + str + " for " + chr);
        }
    }

    [HarmonyPatch(typeof(Locale), nameof(Locale.GetCharacter), [typeof(string), typeof(int), typeof(int)])]
    public static class GetCharacter3
    {
        public static void Prefix(ref string str, int chr)
        {
            BepInExPlugin.Logger.LogDebug("Playing " + str + " for " + chr);
            str = Utils.TryRemapLimbText(str, chr);
            BepInExPlugin.Logger.LogDebug("Playing remapped " + str + " for " + chr);
        }
    }
}