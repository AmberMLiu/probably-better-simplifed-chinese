using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;

namespace ProbablyBetterSC
{
    [HarmonyPatch(typeof(PlantGeneticsText))]
    public static class PlantGeneticsTextPatch
    {
        [HarmonyPatch("TraitNoEffectOn")]
        [HarmonyPrefix]
        public static void TranslateCropNames(ref string cropNames)
        {
            if (!ProbablyBetterSC.IsReady)
            {
                //ProbablyBetterSC.Log.Error("Custom localization table not ready yet");
                return;
            }

            if (ProbablyBetterSC.isSC)
            {
                string[] cropNamesList = cropNames.Split(", ");

                for (int i = 0; i < cropNamesList.Length; i++)
                {
                    cropNamesList[i] = ProbablyBetterSC.TranslateCustom(cropNamesList[i]);
                }

                cropNames = string.Join("、", cropNamesList);
            }
        }

        [HarmonyPatch("BlockNoEffectOnCrop")]
        [HarmonyPrefix]
        public static void TranslateCropName(ref string cropName)
        {
            if (!ProbablyBetterSC.IsReady)
            {
                //ProbablyBetterSC.Log.Error("Custom localization table not ready yet");
                return;
            }

            if (ProbablyBetterSC.isSC)
            {
                cropName = ProbablyBetterSC.TranslateCustom(cropName);
            }
        }
    }
}
