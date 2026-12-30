using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using HarmonyLib;

namespace ProbablyBetterSC
{
    [HarmonyPatch(typeof(PlayerStore))]
    public static class PlayerStorePatch
    {
        [HarmonyPatch("Repo")]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> TranslateRepoName(IEnumerable<CodeInstruction> instructions)
        {
            var method = AccessTools.Method(
                typeof(ProbablyBetterSC),
                nameof(ProbablyBetterSC.TranslateCustom)
            );

            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr && instruction.operand is string str && str == "Repo Slip")
                {
                    yield return instruction;
                    yield return new CodeInstruction(OpCodes.Call, method);
                }
                else
                {
                    yield return instruction;
                }
            }
        }
    }
}
