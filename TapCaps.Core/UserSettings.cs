using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace TapCaps.Core
{
    public enum AppThemeMode
    {
        System = 0,
        Light = 1,
        Dark = 2
    }

    public enum HudSize
    {
        Small = 0,
        Medium = 1,
        Large = 2
    }

    [DataContract]
    public class UserSettings
    {
        [DataMember] public bool EnableMacCapsLock { get; set; } = true;
        [DataMember] public bool EnableKeyMapping { get; set; } = false;
        [DataMember] public bool EnableHud { get; set; } = true;
        [DataMember] public bool TrayIconEnabled { get; set; } = true;
        [DataMember] public bool AutoStartEnabled { get; set; } = true;
        [DataMember] public int LongPressThresholdMs { get; set; } = AppConfig.LongPressThresholdMs;
        [DataMember] public ImeSwitchHotkey SwitchHotkey { get; set; } = ImeSwitchHotkey.WinSpace;
        [DataMember] public List<KeyMappingRule> KeyMappings { get; set; } = new List<KeyMappingRule>();
        [DataMember] public AppThemeMode ThemeMode { get; set; } = AppThemeMode.System;
        [DataMember] public HudSize HudSize { get; set; } = HudSize.Medium;

        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            // DataContractJsonSerializer does not call property initializers for missing fields.
            EnableMacCapsLock = true;
            EnableKeyMapping = false;
            EnableHud = true;
            TrayIconEnabled = true;
            AutoStartEnabled = true;
            LongPressThresholdMs = AppConfig.LongPressThresholdMs;
            SwitchHotkey = ImeSwitchHotkey.WinSpace;
            KeyMappings = new List<KeyMappingRule>();
            ThemeMode = AppThemeMode.System;
            HudSize = HudSize.Medium;
        }
    }

    public static class UserSettingsStore
    {
        private const string FileName = "settings.json";

        private static string SettingsDirectory
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "TapCaps");
            }
        }

        // Exposed for tests; defaults to %APPDATA%\TapCaps\settings.json.
        internal static string ResolveSettingsPath(string appDataPath = null)
        {
            var dir = !string.IsNullOrEmpty(appDataPath)
                ? Path.Combine(appDataPath, "TapCaps")
                : SettingsDirectory;
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            return Path.Combine(dir, FileName);
        }

        private static bool IsKnownSwitchHotkey(ImeSwitchHotkey value)
        {
            return value == ImeSwitchHotkey.CtrlSpace || value == ImeSwitchHotkey.WinSpace;
        }

        private static bool IsKnownThemeMode(AppThemeMode value)
        {
            return value == AppThemeMode.System || value == AppThemeMode.Light || value == AppThemeMode.Dark;
        }

        private static bool IsKnownHudSize(HudSize value)
        {
            return value == HudSize.Small || value == HudSize.Medium || value == HudSize.Large;
        }

        public static UserSettings Load()
        {
            return LoadFrom(ResolveSettingsPath());
        }

        internal static UserSettings LoadFrom(string path)
        {
            if (!File.Exists(path))
            {
                return new UserSettings();
            }

            try
            {
                var json = File.ReadAllText(path, Encoding.UTF8);
                using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
                {
                    var serializer = new DataContractJsonSerializer(typeof(UserSettings));
                    var settings = (UserSettings)serializer.ReadObject(stream);
                    if (settings == null) return new UserSettings();

                    if (json.IndexOf("AutoStartEnabled", StringComparison.OrdinalIgnoreCase) < 0)
                        settings.AutoStartEnabled = true;
                    if (json.IndexOf("SwitchHotkey", StringComparison.OrdinalIgnoreCase) < 0 ||
                        !IsKnownSwitchHotkey(settings.SwitchHotkey))
                        settings.SwitchHotkey = ImeSwitchHotkey.WinSpace;
                    if (json.IndexOf("ThemeMode", StringComparison.OrdinalIgnoreCase) < 0 ||
                        !IsKnownThemeMode(settings.ThemeMode))
                        settings.ThemeMode = AppThemeMode.System;
                    if (json.IndexOf("HudSize", StringComparison.OrdinalIgnoreCase) < 0 ||
                        !IsKnownHudSize(settings.HudSize))
                        settings.HudSize = HudSize.Medium;
                    if (settings.LongPressThresholdMs < 50 || settings.LongPressThresholdMs > 2000)
                        settings.LongPressThresholdMs = AppConfig.LongPressThresholdMs;
                    if (settings.KeyMappings == null)
                        settings.KeyMappings = new List<KeyMappingRule>();

                    return settings;
                }
            }
            catch
            {
                return new UserSettings();
            }
        }

        public static void Save(UserSettings settings)
        {
            if (settings != null)
            {
                SaveTo(ResolveSettingsPath(), settings);
            }
        }

        internal static void SaveTo(string path, UserSettings settings)
        {
            if (settings == null) return;

            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var temp = path + ".tmp";
            try
            {
                using (var stream = File.Create(temp))
                {
                    var serializer = new DataContractJsonSerializer(typeof(UserSettings));
                    serializer.WriteObject(stream, settings);
                }

                if (File.Exists(path))
                {
                    File.Replace(temp, path, null);
                }
                else
                {
                    File.Move(temp, path);
                }
            }
            catch
            {
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            }
        }
    }
}
