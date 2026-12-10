using System;
using System.Globalization;
using System.Windows.Data;
using TapCaps.Core;

namespace TapCaps.Desktop
{
    // WPF 4.7 没有 XAML 直接绑定 enum 的简便写法，这里用 Int→Enum 转换器。
    public class ThemeModeToIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)(value is AppThemeMode mode ? mode : AppThemeMode.System);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int index && index >= 0 && index <= 2)
                return (AppThemeMode)index;
            return AppThemeMode.System;
        }
    }

    public class HudSizeToIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)(value is HudSize size ? size : HudSize.Medium);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int index && index >= 0 && index <= 2)
                return (HudSize)index;
            return HudSize.Medium;
        }
    }

    public class BoolToIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool b && b ? 0 : 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is int index && index == 0;
        }
    }
}
