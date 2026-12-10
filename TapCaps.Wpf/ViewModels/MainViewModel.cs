using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using TapCaps.Core;

namespace TapCaps.Desktop.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly LogicHandler _handler;
        private readonly UserSettings _settings;
        private readonly Action _saveSettings;
        private bool _isLoading = true;

        public ObservableCollection<KeyMappingRule> Mappings { get; } = new ObservableCollection<KeyMappingRule>();

        public bool EnableMacCapsLock
        {
            get => _handler.EnableMacCapsLock;
            set { if (_handler.EnableMacCapsLock == value) return; _handler.EnableMacCapsLock = value; OnPropertyChanged(); Persist(); }
        }

        public bool EnableHud
        {
            get => _handler.EnableHud;
            set { if (_handler.EnableHud == value) return; _handler.EnableHud = value; OnPropertyChanged(); Persist(); }
        }

        public bool EnableKeyMapping
        {
            get => _handler.EnableKeyMapping;
            set { if (_handler.EnableKeyMapping == value) return; _handler.EnableKeyMapping = value; OnPropertyChanged(); Persist(); }
        }

        public int LongPressThresholdMs
        {
            get => _handler.LongPressThresholdMs;
            set { if (_handler.LongPressThresholdMs == value) return; _handler.LongPressThresholdMs = value; OnPropertyChanged(); Persist(); }
        }

        public bool UseCtrlSpace
        {
            get => _handler.SwitchHotkey == ImeSwitchHotkey.CtrlSpace;
            set { if (UseCtrlSpace == value) return; _handler.SwitchHotkey = value ? ImeSwitchHotkey.CtrlSpace : ImeSwitchHotkey.WinSpace; OnPropertyChanged(); Persist(); }
        }

        public bool TrayIconEnabled
        {
            get => _settings.TrayIconEnabled;
            set { if (_settings.TrayIconEnabled == value) return; _settings.TrayIconEnabled = value; OnPropertyChanged(); TrayChanged?.Invoke(this, value); Persist(); }
        }

        public HudSize HudSize
        {
            get => _settings.HudSize;
            set { if (_settings.HudSize == value) return; _settings.HudSize = value; OnPropertyChanged(); HudSizeChanged?.Invoke(this, value); Persist(); }
        }

        public bool AutoStartEnabled
        {
            get => _settings.AutoStartEnabled;
            set { if (_settings.AutoStartEnabled == value) return; _settings.AutoStartEnabled = value; AutoStartManager.SetAutoStart(value); OnPropertyChanged(); Persist(); }
        }

        public AppThemeMode ThemeMode
        {
            get => _settings.ThemeMode;
            set { if (_settings.ThemeMode == value) return; _settings.ThemeMode = value; OnPropertyChanged(); ThemeChanged?.Invoke(this, value); Persist(); }
        }

        public event EventHandler<bool> TrayChanged;
        public event EventHandler<AppThemeMode> ThemeChanged;
        public event EventHandler<HudSize> HudSizeChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel(LogicHandler handler, UserSettings settings, Action saveSettings)
        {
            _handler = handler;
            _settings = settings;
            _saveSettings = saveSettings;
            foreach (var rule in _handler.GetKeyMappings())
                Mappings.Add(new KeyMappingRule { Source = rule.Source, Target = rule.Target });
            _isLoading = false;
        }

        public void AddMapping(string source, string target)
        {
            Mappings.Add(new KeyMappingRule { Source = source ?? string.Empty, Target = target ?? string.Empty });
            CommitMappings();
        }

        public void RemoveMappings(System.Collections.Generic.IEnumerable<KeyMappingRule> items)
        {
            foreach (var item in new System.Collections.Generic.List<KeyMappingRule>(items))
                Mappings.Remove(item);
            CommitMappings();
        }

        public void UpdateMapping()
        {
            CommitMappings();
        }

        private void CommitMappings()
        {
            _handler.SetKeyMappings(Mappings);
            Persist();
        }

        private void Persist()
        {
            if (_isLoading) return;
            _saveSettings?.Invoke();
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
