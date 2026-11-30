using HarmonyLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ProbablyBetterSC
{
    public class ProbablyBetterSC : IMod
    {
        public static ModLog Log;
        public static Dictionary<string, Dictionary<string, string>> translations;
        public static bool IsReady { get; private set; }

        public void Init(ModManifest manifest)
        {
            Log = new ModLog(manifest);
        }

        public void OnEnable()
        {
            ModHook.OnModAssetsLoaded += OnAssetsLoaded;
        }

        public void OnDisable()
        {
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
                string json = ModHelper.ReadModFileText("probably_better_sc", "data/translations.json");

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
                Log.Log($"Translations initialized.");
            }
            catch (Exception ex)
            {
                Log.Error($"Translation initialization failed: {ex}");

                translations = new Dictionary<string, Dictionary<string, string>>();

                IsReady = true;
            }
        }

        public static string TranslateCustom(string text)
        {
            if (translations.ContainsKey("ProbablyBetterSC")) {
                if (translations["ProbablyBetterSC"].ContainsKey(text))
                {
                    return translations["ProbablyBetterSC"][text];
                }
            }

            return text;
        }
    }
}