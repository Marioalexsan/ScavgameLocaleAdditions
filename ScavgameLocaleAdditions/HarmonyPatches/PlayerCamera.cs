using HarmonyLib;

namespace Marioalexsan.ScavgameLocaleAdditions.HarmonyPatches;

static class PlayerCamera_Patch
{
    [HarmonyPatch(typeof(PlayerCamera), nameof(PlayerCamera.Start))]
    public static class Start
    {
        public static void Prefix(PlayerCamera __instance) => ScavgameLocaleAdditions.LoadLastStandReplacements(__instance);
    }
}