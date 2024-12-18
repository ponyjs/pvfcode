using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TextEditLib.Converters
{
    /// <summary>
    /// 垂直滚动条可见性转换器
    /// </summary>
    public class ConverterVerticalScrollBarVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Visible;

            TextEditorType type = (TextEditorType)value;
            if (type == TextEditorType.Diff)
            {
                return Visibility.Visible;
            }
            else
            {
                return Visibility.Visible;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}