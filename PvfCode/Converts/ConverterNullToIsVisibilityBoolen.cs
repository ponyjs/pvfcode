using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts
{
    /// <summary>
    /// Bool可见状态转换器 Null为不可见
    /// </summary>
    public class ConverterNullToIsVisibilityBoolen : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}