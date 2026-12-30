using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine.Localization.SmartFormat;

namespace ProbablyBetterSC
{
    [HarmonyPatch(typeof(DialoguePhoneUIManager))]
    public static class DialoguePhoneUIManagerPatch
    {
        [HarmonyPatch("UpdateDialogHistory")]
        [HarmonyPrefix]
        public static void TranslatePlayerName(ref string text)
        {
            if (!ProbablyBetterSC.IsReady || !ProbablyBetterSC.isSC)
            {
                return;
            }

            if (text.Contains("Player"))
            {
                text = text.Replace("Player", ProbablyBetterSC.TranslateCustom("Player"));
            }
        }
    }
}
