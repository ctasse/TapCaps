using TapCaps.Core;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace TapCaps.Desktop.Services
{
    public static class ThemeService
    {
        private static WindowBackdropType CurrentBackdrop { get; set; } = WindowBackdropType.Mica;

        public static void Apply(AppThemeMode mode, System.Windows.Window window, bool updateAccent = true)
        {
            if (!window.IsLoaded)
            {
                System.Windows.RoutedEventHandler handler = null;
                handler = (_, __) =>
                {
                    window.Loaded -= handler;
                    Apply(mode, window, updateAccent);
                };
                window.Loaded += handler;
                return;
            }
            SystemThemeWatcher.UnWatch(window);

            switch (mode)
            {
                case AppThemeMode.Light:
                    ApplicationThemeManager.Apply(ApplicationTheme.Light, CurrentBackdrop, updateAccent);
                    break;
                case AppThemeMode.Dark:
                    ApplicationThemeManager.Apply(ApplicationTheme.Dark, CurrentBackdrop, updateAccent);
                    break;
                default:
                    ApplicationThemeManager.ApplySystemTheme(updateAccent);
                    SystemThemeWatcher.Watch(window, CurrentBackdrop, updateAccent);
                    break;
            }
        }
    }
}
