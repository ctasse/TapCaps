using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using TapCaps.Core;

namespace TapCaps.Core.Tests
{
    [TestClass]
    public class KeyStrokeTests
    {
        [TestMethod]
        public void TryParse_WithLegacyControlMenuNames_NormalizesModifiers()
        {
            Assert.IsTrue(KeyStroke.TryParse("Control + Alt + K", out var stroke));
            Assert.IsTrue(stroke.Ctrl);
            Assert.IsTrue(stroke.Alt);
            Assert.AreEqual(System.Windows.Forms.Keys.K, stroke.Key);
            Assert.AreEqual("Ctrl+Alt+K", stroke.ToDisplayString());
        }

        [TestMethod]
        public void TryParse_WithNavigationKey_KeepsKeysEnumName()
        {
            Assert.IsTrue(KeyStroke.TryParse("Ctrl+Alt+PageUp", out var stroke));
            Assert.AreEqual(System.Windows.Forms.Keys.PageUp, stroke.Key);
            Assert.AreEqual("Ctrl+Alt+PageUp", stroke.ToDisplayString());
        }

        [TestMethod]
        public void TryParse_RejectsInvalidOrModifierOnlyInput()
        {
            Assert.IsFalse(KeyStroke.TryParse("", out _));
            Assert.IsFalse(KeyStroke.TryParse("Ctrl+Shift", out _));
            Assert.IsFalse(KeyStroke.TryParse("Ctrl+NotAKey", out _));
        }

        [TestMethod]
        public void Equality_ComparesModifiersAndKey()
        {
            Assert.IsTrue(KeyStroke.TryParse("Ctrl+Alt+K", out var a));
            Assert.IsTrue(KeyStroke.TryParse("Alt+Ctrl+K", out var b));
            Assert.IsTrue(KeyStroke.TryParse("Ctrl+K", out var c));
            Assert.AreEqual(a, b);
            Assert.AreNotEqual(a, c);
        }
    }

    [TestClass]
    public class UserSettingsTests
    {
        [TestMethod]
        public void LegacyJsonWithMissingFields_UsesSafeDefaults()
        {
            var path = Path.Combine(Path.GetTempPath(), "tapcaps-legacy-" + Path.GetRandomFileName() + ".json");
            File.WriteAllText(path, "{\"EnableMacCapsLock\":false,\"LongPressThresholdMs\":5000}", Encoding.UTF8);
            try
            {
                var settings = UserSettingsStore.LoadFrom(path);
                Assert.IsFalse(settings.EnableMacCapsLock);
                Assert.AreEqual(AppConfig.LongPressThresholdMs, settings.LongPressThresholdMs);
                Assert.IsTrue(settings.EnableHud);
                Assert.IsTrue(settings.TrayIconEnabled);
                Assert.IsTrue(settings.AutoStartEnabled);
                Assert.AreEqual(ImeSwitchHotkey.WinSpace, settings.SwitchHotkey);
                Assert.AreEqual(AppThemeMode.System, settings.ThemeMode);
                Assert.AreEqual(HudSize.Medium, settings.HudSize);
                Assert.IsNotNull(settings.KeyMappings);
                Assert.AreEqual(0, settings.KeyMappings.Count);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void SaveTo_RoundTripsThemeAndMappings()
        {
            var path = Path.Combine(Path.GetTempPath(), "tapcaps-save-" + Path.GetRandomFileName() + ".json");
            try
            {
                var settings = new UserSettings
                {
                    ThemeMode = AppThemeMode.Dark,
                    HudSize = HudSize.Large,
                    SwitchHotkey = ImeSwitchHotkey.CtrlSpace,
                    AutoStartEnabled = false,
                    KeyMappings = new List<KeyMappingRule>
                    {
                        new KeyMappingRule { Source = "Ctrl+Alt+K", Target = "Ctrl+Alt+J" }
                    }
                };
                UserSettingsStore.SaveTo(path, settings);
                var loaded = UserSettingsStore.LoadFrom(path);
                Assert.AreEqual(AppThemeMode.Dark, loaded.ThemeMode);
                Assert.AreEqual(HudSize.Large, loaded.HudSize);
                Assert.AreEqual(ImeSwitchHotkey.CtrlSpace, loaded.SwitchHotkey);
                Assert.IsFalse(loaded.AutoStartEnabled);
                Assert.AreEqual(1, loaded.KeyMappings.Count);
                Assert.AreEqual("Ctrl+Alt+K", loaded.KeyMappings[0].Source);
            }
            finally
            {
                File.Delete(path);
                File.Delete(path + ".tmp");
            }
        }

        [TestMethod]
        public void UnknownThemeValue_FallsBackToSystem()
        {
            var path = Path.Combine(Path.GetTempPath(), "tapcaps-theme-" + Path.GetRandomFileName() + ".json");
            File.WriteAllText(path, "{\"ThemeMode\":99}", Encoding.UTF8);
            try
            {
                Assert.AreEqual(AppThemeMode.System, UserSettingsStore.LoadFrom(path).ThemeMode);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }

    [TestClass]
    public class LogicHandlerMappingTests
    {
        [TestMethod]
        public void SetKeyMappings_ParsesAndNormalizesRules()
        {
            var handler = new LogicHandler();
            handler.SetKeyMappings(new[]
            {
                new KeyMappingRule { Source = "Control + Alt + K", Target = "Ctrl+Alt+J" },
                new KeyMappingRule { Source = "not a key", Target = "Ctrl+Alt+J" }
            });
            var mappings = handler.GetKeyMappings();
            Assert.AreEqual(1, mappings.Count);
            Assert.AreEqual("Ctrl+Alt+K", mappings[0].Source);
            Assert.AreEqual("Ctrl+Alt+J", mappings[0].Target);
        }

        [TestMethod]
        public void SetKeyMappings_NullClearsMappings()
        {
            var handler = new LogicHandler();
            handler.SetKeyMappings(new[] { new KeyMappingRule { Source = "Ctrl+K", Target = "Ctrl+J" } });
            handler.SetKeyMappings(null);
            Assert.AreEqual(0, handler.GetKeyMappings().Count);
        }
    }
}
