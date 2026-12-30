using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using HarmonyLib;

namespace ProbablyBetterSC
{
    [HarmonyPatch(typeof(ItemSelectHandler))]
    public static class ItemSelectHandlerPatch
    {
        [HarmonyPatch("OnEventUpdate")]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> TranslateMessage(IEnumerable<CodeInstruction> instructions)
        {
            var method = AccessTools.Method(
                typeof(ProbablyBetterSC),
                nameof(ProbablyBetterSC.TranslateCustom)
            );

            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr && instruction.operand is string str && (str == "Use and activate " || str == "Cannot activate "))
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
