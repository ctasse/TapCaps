using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using TapCaps.Core;
using TapCaps.Desktop.Services;
using TapCaps.Desktop.ViewModels;
using TapCaps.Desktop.Views;

namespace TapCaps.Desktop
{
    public partial class App : Application
    {
        private const string MutexName = "Global\\TapCaps_E5CE010D_4F6B_4C1B_9E9E_9D05A4A91234";

        private Mutex _mutex;
        private UserSettings _settings;
        private LogicHandler _handler;
        private HudWindow _hud;
        private bool _startHidden;

        public App()
        {
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool createdNew;
            _mutex = new Mutex(true, MutexName, out createdNew);
            if (!createdNew)
            {
                MessageBox.Show("TapCaps 已在运行，无需重复启动。", "TapCaps", MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown();
                return;
            }

            _startHidden = e != null && e.Args != null &&
                Array.Exists(e.Args, a => string.Equals(a, "--auto-start", StringComparison.OrdinalIgnoreCase));

            _settings = UserSettingsStore.Load() ?? new UserSettings();
            AutoStartManager.SetAutoStart(_settings.AutoStartEnabled);

            _handler = new LogicHandler
            {
                EnableMacCapsLock = _settings.EnableMacCapsLock,
                EnableKeyMapping = _settings.EnableKeyMapping,
                EnableHud = _settings.EnableHud,
                LongPressThresholdMs = _settings.LongPressThresholdMs,
                SwitchHotkey = _settings.SwitchHotkey
            };
            _handler.SetKeyMappings(_settings.KeyMappings);

            _hud = new HudWindow();
            _hud.SetSize(_settings.HudSize);
            _handler.Hud = new WpfHudPresenter(_hud, Dispatcher);
            var main = new MainWindow(_handler);
            var viewModel = new MainViewModel(_handler, _settings, SaveSettings);
            main.DataContext = viewModel;
            viewModel.TrayChanged += (_, enabled) =>
            {
                if (enabled)
                    main.RegisterTray();
                else
                {
                    main.UnregisterTray();
                    main.RestoreFromTray();
                }
            };
            viewModel.ThemeChanged += (_, mode) => ThemeService.Apply(mode, main);
            viewModel.HudSizeChanged += (_, size) => _hud.SetSize(size);
            MainWindow = main;
            ThemeService.Apply(_settings.ThemeMode, main);

            main.Show();
            if (_startHidden)
            {
                Dispatcher.BeginInvoke(new Action(main.HideToTray), DispatcherPriority.Loaded);
            }
        }

        public void SaveSettings()
        {
            if (_settings == null || _handler == null) return;
            _settings.EnableMacCapsLock = _handler.EnableMacCapsLock;
            _settings.EnableKeyMapping = _handler.EnableKeyMapping;
            _settings.EnableHud = _handler.EnableHud;
            _settings.LongPressThresholdMs = _handler.LongPressThresholdMs;
            _settings.SwitchHotkey = _handler.SwitchHotkey;
            _settings.KeyMappings = _handler.GetKeyMappings().ToList();
            UserSettingsStore.Save(_settings);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            SaveSettings();
            _hud?.Close();
            _mutex?.Dispose();
            base.OnExit(e);
        }
    }
}
