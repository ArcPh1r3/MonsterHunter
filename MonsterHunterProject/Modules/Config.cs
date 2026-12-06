using BepInEx.Configuration;
using RiskOfOptions;
using RiskOfOptions.OptionConfigs;
using RiskOfOptions.Options;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace MonsterHunter.Modules
{
    internal static class Config
    {
        public static ConfigFile myConfig;

        public static ConfigEntry<KeyboardShortcut> restKey;
        public static ConfigEntry<KeyboardShortcut> tauntKey;
        public static ConfigEntry<KeyboardShortcut> danceKey;

        //public static ConfigEntry<bool> badass;
        public static ConfigEntry<bool> cursed;

        public static ConfigEntry<bool> showAllParts;


        internal static ConfigEntry<bool> CharacterEnableConfig(string characterName)
        {
            return Config.BindAndOptions("01 - General",
                         "Enabled",
                         true,
                         "Set to false to disable this character", true);
        }

        internal static ConfigEntry<bool> ForceUnlockConfig(string characterName)
        {
            return Config.BindAndOptions("01 - General",
                         "Force Unlock",
                         false,
                         "Makes this character unlocked by default", true);
        }

        internal static void ReadConfig()
        {
            cursed
= Config.BindAndOptions("01 - General",
"Cursed",
false,
"Enables unfinished, stupid and old content.", true);

            showAllParts = Config.BindAndOptions("01 - General", "Always Show Parts", false, "Displays all owned parts all the time.", false);

            #region Emotes
            restKey
                = Config.BindAndOptions("02 - Keybinds",
                         "Rest Emote",
                         new KeyboardShortcut(KeyCode.Alpha1),
                         "Key used to Rest");
            tauntKey
                = Config.BindAndOptions("02 - Keybinds",
                                     "Taunt Emote",
                                     new KeyboardShortcut(KeyCode.Alpha2),
                                     "Key used to Taunt");

            danceKey
                = Config.BindAndOptions("02 - Keybinds",
                                     "Dance Emote",
                                     new KeyboardShortcut(KeyCode.Alpha3),
                                     "Key used to Dance");
            #endregion
        }

        public static void InitROO(Sprite modSprite, string modDescription)
        {
            if (MainPlugin.rooInstalled) _InitROO(modSprite, modDescription);
        }

        public static void _InitROO(Sprite modSprite, string modDescription)
        {
            ModSettingsManager.SetModIcon(modSprite);
            ModSettingsManager.SetModDescription(modDescription);
        }

        public static ConfigEntry<T> BindAndOptionsSlider<T>(string section, string name, T defaultValue, float min = 0, float max = 20, string description = "", bool restartRequired = false) =>
            BindAndOptions<T>(section, name, defaultValue, min, max, description, restartRequired);
        public static ConfigEntry<T> BindAndOptions<T>(string section, string name, T defaultValue, string description = "", bool restartRequired = false) =>
            BindAndOptions<T>(section, name, defaultValue, 0, 20, description, restartRequired);
        public static ConfigEntry<T> BindAndOptions<T>(string section, string name, T defaultValue, float min, float max, string description = "", bool restartRequired = false)
        {
            if (string.IsNullOrEmpty(description))
            {
                description = name;
            }
            description += $"\nDefault: {defaultValue}";
            if (restartRequired)
            {
                description += "\n(restart required)";
            }

            ConfigEntry<T> configEntry = myConfig.Bind(section, name, defaultValue, description);

            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.rune580.riskofoptions"))
            {
                TryRegisterOption(configEntry, restartRequired, min, max);
            }

            return configEntry;
        }

        public static ConfigEntry<float> BindAndOptionsSlider(string section, string name, float defaultValue, string description = "", float min = 0, float max = 20, bool restartRequired = false)
        {
            if (string.IsNullOrEmpty(description))
            {
                description = name;
            }

            if (restartRequired)
            {
                description += " (restart required)";
            }

            ConfigEntry<float> configEntry = myConfig.Bind(section, name, defaultValue, description);

            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.rune580.riskofoptions"))
            {
                TryRegisterOptionSlider(configEntry, min, max, restartRequired);
            }

            return configEntry;
        }

        //add risk of options dll to your project libs and uncomment this for a soft dependency
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static void TryRegisterOption<T>(BepInEx.Configuration.ConfigEntry<T> entry, bool restartRequired, float min = 0, float max = 20)
        {
            if (entry is BepInEx.Configuration.ConfigEntry<float>)
            {
                ModSettingsManager.AddOption(new SliderOption(entry as BepInEx.Configuration.ConfigEntry<float>, new SliderConfig() { min = min, max = max, formatString = "{0:0.000}", restartRequired = restartRequired }));
            }
            if (entry is BepInEx.Configuration.ConfigEntry<int>)
            {
                ModSettingsManager.AddOption(new IntSliderOption(entry as BepInEx.Configuration.ConfigEntry<int>, new IntSliderConfig() { min = (int)min, max = (int)max, restartRequired = restartRequired }));
            }
            if (entry is BepInEx.Configuration.ConfigEntry<bool>)
            {
                ModSettingsManager.AddOption(new CheckBoxOption(entry as BepInEx.Configuration.ConfigEntry<bool>, restartRequired));
            }
            if (entry is BepInEx.Configuration.ConfigEntry<KeyboardShortcut>)
            {
                ModSettingsManager.AddOption(new KeyBindOption(entry as BepInEx.Configuration.ConfigEntry<KeyboardShortcut>, restartRequired));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static void TryRegisterOptionSlider(ConfigEntry<float> entry, float min, float max, bool restartRequired)
        {
            ModSettingsManager.AddOption(new SliderOption(entry as ConfigEntry<float>, new SliderConfig() { min = min, max = max, formatString = "{0:0.00}", restartRequired = restartRequired }));
        }

        public static void InitConfigAttributes(System.Type typeWithStaticConfigFieldsMakeSureTheyreStatic)
        {
            var fields = typeWithStaticConfigFieldsMakeSureTheyreStatic.GetFields();

            foreach (FieldInfo field in fields)
            {
                ConfigureAttribute attribute = field.GetCustomAttribute<ConfigureAttribute>();
                if (attribute != null)
                {
                    attribute.InitFromField(field);
                    try
                    {
                        field.SetValue(null, Config.BindAndOptions(attribute.section, attribute.name, attribute.defaultValue, attribute.min, attribute.max, attribute.description, attribute.restartRequired));
                    }
                    catch (System.Exception e)
                    {
                        Log.Error($"Error adding config {attribute.section}: {attribute.name}.\n{e}");
                    }
                }
                ConfigureComboAttribute comboAttribute = field.GetCustomAttribute<ConfigureComboAttribute>();
                if( comboAttribute != null)
                {
                    try
                    {
                        field.SetValue(null, Config.ConfigureCombo(comboAttribute.section, comboAttribute.name, comboAttribute.baseDuration, comboAttribute.startTime, comboAttribute.endTime, comboAttribute.earlyExitTime));
                    }
                    catch (System.Exception e)
                    {
                        Log.Error($"Error adding config {comboAttribute.section}: {comboAttribute.name}.\n{e}");
                    }
                }
            }
        }

        public static object BindAndOptions(string section, string name, System.ValueType defaultValue, float min, float max, string description = "", bool restartRequired = false)
        {
            if (defaultValue is float)
            {
                return BindAndOptions(section, name, (float)defaultValue, min, max, description, restartRequired);
            }
            if (defaultValue is int)
            {
                return BindAndOptions(section, name, (int)defaultValue, min, max, description, restartRequired);
            }
            if (defaultValue is bool)
            {
                return BindAndOptions(section, name, (bool)defaultValue, min, max, description, restartRequired);
            }
            if (defaultValue is KeyboardShortcut)
            {
                return BindAndOptions(section, name, (KeyboardShortcut)defaultValue, min, max, description, restartRequired);
            }
            if (defaultValue == null)
            {
                Log.Error($"defaultvalue was null somehow for {section}:{name} {defaultValue}");
            }
            Log.Error($"Configuring a field with unsupported type {defaultValue.GetType()} for {section}:{name}");
            return null;
        }

        public static ComboTimingConfig ConfigureCombo(string section, string prefix,
            float baseDuration = 1.2f,
            float startTime = 0.34f,
            float endTime = 0.5f,
            float earlyTime = 0.75f) => ConfigureCombo(new ComboTimingConfig(), section, prefix, baseDuration, startTime, endTime, earlyTime);
        public static ComboTimingConfig ConfigureCombo(this ComboTimingConfig comboConfig, string section, string prefix,
            float baseDuration = 1.2f,
            float startTime = 0.34f,
            float endTime = 0.5f,
            float earlyTime = 0.75f)
        {
            comboConfig.baseDuration = BindAndOptions(section, prefix + "baseDuration", baseDuration, 0f, 5f);
            comboConfig.startTime    = BindAndOptions(section, prefix + "startTime", startTime, 0f, 5f);
            comboConfig.endTime      = BindAndOptions(section, prefix + "endTime", endTime, 0f, 5f);
            comboConfig.earlyExitTime= BindAndOptions(section, prefix + "earlyExitTime", earlyTime, 0f, 5f);
            return comboConfig;
        }

        public static bool GetKeyPressed(ConfigEntry<KeyboardShortcut> entry)
        {
            foreach (var item in entry.Value.Modifiers)
            {
                if (!Input.GetKey(item))
                {
                    return false;
                }
            }
            return Input.GetKeyDown(entry.Value.MainKey);
        }
    }


    public class ComboTimingConfig
    {
        public ConfigEntry<float> baseDuration;
        public ConfigEntry<float> startTime;
        public ConfigEntry<float> endTime;
        public ConfigEntry<float> earlyExitTime;
    }

    public class StageSpawnInfo 
    {
        private string stageName;
        private int minStages;

        public StageSpawnInfo(string stageName, int minStages) {
            this.stageName = stageName;
            this.minStages = minStages;
        }

        public string GetStageName() { return stageName; }
        public int GetMinStages() { return minStages; }
    }
}