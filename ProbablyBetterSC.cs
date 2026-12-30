using HarmonyLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ProbablyBetterSC
{
    public class ProbablyBetterSC : IMod
    {
        public static ModLog Log;
        public static Dictionary<string, Dictionary<string, string>> translations;
        public static bool IsReady { get; private set; }
        public static bool isSC { get; private set; }

        public void Init(ModManifest manifest)
        {
            Log = new ModLog(manifest);
        }

        public void OnEnable()
        {
            ModHook.OnModAssetsLoaded += OnAssetsLoaded;
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        }

        public void OnDisable()
        {
            ModHook.OnModAssetsLoaded -= OnAssetsLoaded;
            LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        }

        //public static void LoadTranslationsIfNotLoaded()
        //{
        //    if (translations == null)
        //    {
        //        string fileName = "data/translations.json";

        //        if (ModHelper.ModFileExists("probably_better_sc", fileName))
        //        {
        //            translations = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(
        //                ModHelper.ReadModFileText("probably_better_sc", fileName)
        //            );

        //            Log.Log($"Successfully loaded {fileName}");
        //        }
        //        else
        //        {
        //            translations = new Dictionary<string, Dictionary<string, string>>();
        //            Log.Error($"Failed to load {fileName}: ModHelper failed to locate the file.");
        //            Log.Error(ModHelper.GetModFolder("probably_better_sc"));
        //        }
        //    }
        //}

        private void OnAssetsLoaded(LoadedMod mod)
        {
            if (mod.Manifest.ID != "probably_better_sc")
            {
                return;
            }

            try
            {
                string json = ModHelper.ReadModFileText("probably_better_sc", "beta-branch/data/translations.json");
                //string json = ModHelper.ReadModFileText("probably_better_sc", "default-branch/data/translations.json");
                //string json = ModHelper.ReadModFileText("probably_better_sc", "data/translations.json");

                if (string.IsNullOrEmpty(json))
                {
                    Log.Error("translations.json is missing or empty.");

                    translations = new Dictionary<string, Dictionary<string, string>>();
                }
                else
                {
                    translations = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(json);

                    if (translations == null)
                    {
                        translations = new Dictionary<string, Dictionary<string, string>>();
                    }
                }

                IsReady = true;
                isSC = ModHelper.GetCurrentLocale().Identifier.Code == "zh";
                Log.Log($"Translations initialized.");
            }
            catch (Exception ex)
            {
                Log.Error($"Translation initialization failed: {ex}");

                translations = new Dictionary<string, Dictionary<string, string>>();

                isSC = ModHelper.GetCurrentLocale().Identifier.Code == "zh";
            }
        }

        private void OnLocaleChanged(Locale newLocale)
        {
            if (newLocale.Identifier.Code == "zh")
            {
                isSC = true;
            }
            else
            {
                isSC = false;
            }
        }

        public static string TranslateCustom(string text)
        {
            if (!IsReady)
            {
                //Log.Warning("TranslateCustom: Custom localization table not ready yet");
                return text;
            }

            if (IsReady && isSC) {
                if (translations.TryGetValue("ProbablyBetterSC", out var translationTable)
                    && translationTable.TryGetValue(text.Trim(), out var translated)) {
                    return translated;
                }
            }

            return text;
        }
    }
}