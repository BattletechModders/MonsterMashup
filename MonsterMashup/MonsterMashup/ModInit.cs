using HBS.Logging;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace MonsterMashup
{
    public static class Mod
    {

        public const string HarmonyPackage = "us.frostraptor.MonsterMashup";

        public static NullableLogger Log = NullableLogger.GetLogger("MonsterMashup", NullableLogger.TraceLogLevel);
        public static string ModDir;
        internal static ModConfig Config;
        internal static ModText LocalizedText;

        public static readonly Random Random = new Random();

        public static void Init(string modDirectory, string settingsJSON)
        {
            ModDir = modDirectory;
            Log.Debug?.Log($"ModDir is:{modDirectory}");

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }
            Mod.Config.InitUnsetValues();
            Mod.Config.LogConfig();

            // Read localization
            string localizationPath = Path.Combine(modDirectory, "./localized_text.json");
            try
            {
                string jsonS = File.ReadAllText(localizationPath);
                Mod.LocalizedText = JsonConvert.DeserializeObject<ModText>(jsonS);
                Mod.Log.Info?.Log("Successfully read mod localization files.");
            }
            catch (Exception e)
            {
                Mod.LocalizedText = new ModText();
                Mod.Log.Error?.Log($"Failed to read localizations from: {localizationPath} due to error!", e);
            }
            Mod.LocalizedText.InitUnsetValues();
            Mod.LocalizedText.LogConfig();

            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"Assembly version: {fvi.FileVersion}");

            Log.Debug?.Log($"ModDir is:{modDirectory}");
            Log.Debug?.Log($"mod.json settings are:({settingsJSON})");

            // Initialize custom components
            CustomComponents.Registry.RegisterSimpleCustomComponents(Assembly.GetExecutingAssembly());

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);
        }

        public static void FinishedLoading(List<string> loadOrder)
        {
            Mod.Log.Info?.Log("Invoking FinishedLoading");

            // Check for RolePlayer and use it's BehaviorVar link instead
            //InitRoleplayerLink();
        }

    }
}
