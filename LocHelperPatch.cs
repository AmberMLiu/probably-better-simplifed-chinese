using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;

namespace ProbablyBetterSC
{
    [HarmonyPatch(typeof(LocHelper))]
    public static class LocHelperPatch
    {
        [HarmonyPatch("Get")]
        [HarmonyPrefix]
        public static bool GetPatch(string table, string key, object[] arguments, ref string __result)
        {
            if (!ProbablyBetterSC.IsReady)
            {
                ProbablyBetterSC.Log.Error("Custom localization table not ready yet");
                return true;
            }

            if (LocHelper.GetCurrentLocaleCode() == "zh" && ProbablyBetterSC.translations.ContainsKey(table))
            {
                Dictionary<string, string> translationTable = ProbablyBetterSC.translations[table];
                if (translationTable.ContainsKey(key))
                {
                    string text = translationTable[key];
                    ProbablyBetterSC.Log.Log("Replaced [" + table + "|" + key + "] with [" + text + "]");
                    if (arguments != null)
                    {
                        text = string.Format(text, arguments);
                    }
                    __result = text;
                    return false;
                }
            }

            return true;
        }

        [HarmonyPatch("GetLocalizedOrDefault")]
        [HarmonyPrefix]
        public static bool GetLocalizedOrDefaultPatch(string table, string key, string englishFallback, object[] arguments, ref string __result)
        {
            if (!ProbablyBetterSC.IsReady)
            {
                ProbablyBetterSC.Log.Error("Custom localization table not ready yet");
                return true;
            }

            if (LocHelper.GetCurrentLocaleCode() == "zh" && ProbablyBetterSC.translations.ContainsKey(table))
            {
                Dictionary<string, string> translationTable = ProbablyBetterSC.translations[table];
                if (translationTable.ContainsKey(key))
                {
                    string text = translationTable[key];
                    ProbablyBetterSC.Log.Log("Replaced [" + table + "|" + key + "] with [" + text + "]");
                    if (arguments != null)
                    {
                        text = string.Format(text, arguments);
                    }
                    __result = text;
                    return false;
                }
            }

            return true;
        }

        [HarmonyPatch("HasEntry")]
        [HarmonyPrefix]
        public static bool HasEntryPatch(string table, string key, ref bool __result)
        {
            if (!ProbablyBetterSC.IsReady)
            {
                ProbablyBetterSC.Log.Error("Custom localization table not ready yet");
                return true;
            }

            if (LocHelper.GetCurrentLocaleCode() == "zh" && ProbablyBetterSC.translations.ContainsKey(table))
            {
                Dictionary<string, string> translationTable = ProbablyBetterSC.translations[table];
                if (translationTable.ContainsKey(key))
                {
                    __result = true;
                    return false;
                }
            }

            return true;
        }
    }
}
