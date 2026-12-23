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
                //ProbablyBetterSC.Log.Warning("Get: Custom localization table not ready yet");
                return true;
            }

            if (ProbablyBetterSC.isSC
                && ProbablyBetterSC.translations.TryGetValue(table, out var translationTable)
                && translationTable.TryGetValue(key, out var text))
            {
                try
                {
                    __result = arguments != null ? string.Format(text, arguments) : text;
                    return false;
                }
                catch (FormatException ex)
                {
                    ProbablyBetterSC.Log.Error($"Translation formatting failed: Table={table}, Key={key}, Text={text}, Error={ex}");

                    return true;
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
                //ProbablyBetterSC.Log.Warning("GetLocalizedOrDefault: Custom localization table not ready yet");
                return true;
            }

            if (ProbablyBetterSC.isSC
                && ProbablyBetterSC.translations.TryGetValue(table, out var translationTable)
                && translationTable.TryGetValue(key, out var text))
            {
                try
                {
                    __result = arguments != null ? string.Format(text, arguments) : text;
                    return false;
                }
                catch (FormatException ex)
                {
                    ProbablyBetterSC.Log.Error($"Translation formatting failed: Table={table}, Key={key}, Text={text}, Error={ex}");

                    return true;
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
                //ProbablyBetterSC.Log.Warning("HasEntry: Custom localization table not ready yet");
                return true;
            }

            if (ProbablyBetterSC.isSC
                && ProbablyBetterSC.translations.TryGetValue(table, out var translationTable)
                && translationTable.TryGetValue(key, out var text))
            {
                __result = true;
                return false;
            }

            return true;
        }
    }
}
