using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts
{
    /// <summary>
    /// 枚举转可见
    /// </summary>
    internal class ConvertEnumToVisibility: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null ? System.Windows.Visibility.Collapsed : value.Equals(parameter)?System.Windows.Visibility.Visible: System.Windows.Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null && value.Equals(System.Windows.Visibility.Visible) ? parameter : Binding.DoNothing;
        }
    }
}
