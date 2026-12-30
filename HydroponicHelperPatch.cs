using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine.Localization.SmartFormat;

namespace ProbablyBetterSC
{
    [HarmonyPatch(typeof(HydroponicHelper))]
    public static class HydroponicHelperPatch
    {
        [HarmonyPatch("AddSeedStatLine")]
        [HarmonyPrefix]
        public static bool TranslateBase(RichTextBuilder builder, string effectiveText, int baseValue, bool showBase)
        {
            if (!ProbablyBetterSC.IsReady || !ProbablyBetterSC.isSC || !showBase)
            {
                return true;
            }

            builder.Add(effectiveText, RenderHandler.ColorPalette.LightCyan, " ", false, false, false, false, RenderHandler.ColorPalette.None, RenderHandler.ColorPalette.None, RenderHandler.ColorPalette.None);
            builder.AddLine(string.Format(ProbablyBetterSC.TranslateCustom("(Base: {0})"), baseValue.ToString()), true, RenderHandler.ColorPalette.Gray, false, false, false, false, RenderHandler.ColorPalette.None, RenderHandler.ColorPalette.None, RenderHandler.ColorPalette.None);
            return false;
        }
    }
}
