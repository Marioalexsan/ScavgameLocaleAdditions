using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace Marioalexsan.ScavgameLocaleAdditions.HarmonyPatches;

static class Talker_Patch
{
    private static MethodInfo TalkMethod = AccessTools.Method(typeof(Talker), nameof(Talker.Talk), [typeof(List<string>), typeof(Limb), typeof(bool), typeof(bool)]);
    private static MethodInfo GetCharacter = AccessTools.Method(typeof(Locale), nameof(Locale.GetCharacter), [typeof(string)]);

    [HarmonyPatch(typeof(Talker), nameof(Talker.Update))]
    private static class Update
    {
        // ReSharper disable once UnusedMember.Local
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code)
        {
            var matcher = new CodeMatcher(code);

            var matches = 0;

            while (true)
            {
                matcher.MatchForward(false,
                    new CodeMatch(x => x.IsLdarg(0)),
                    new CodeMatch(x => x.opcode == OpCodes.Ldstr),
                    new CodeMatch(x => x.Calls(GetCharacter)),
                    new CodeMatch(x => x.opcode != OpCodes.Ldnull),
                    new CodeMatch(_ => true),
                    new CodeMatch(_ => true),
                    new CodeMatch(x => x.Calls(TalkMethod))
                );

                if (matcher.IsInvalid)
                    break;

                matches++;

                var limbArg = matcher.InstructionAt(3);

                matcher.InsertAndAdvance(
                    new CodeInstruction(limbArg.opcode, limbArg.operand),
                    CodeInstruction.Call(typeof(Utils), nameof(Utils.SetLimb))
                );
                matcher.Advance(7);
                matcher.InsertAndAdvance(
                    new CodeInstruction(OpCodes.Ldnull),
                    CodeInstruction.Call(typeof(Utils), nameof(Utils.SetLimb))
                );
            }

            BepInExPlugin.Logger.LogDebug($"Patched {matches} locations in {nameof(Talker.Update)}");
            return matcher.InstructionEnumeration();
        }
    }
}