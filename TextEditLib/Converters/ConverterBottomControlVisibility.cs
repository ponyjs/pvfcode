using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TextEditLib.Converters
{
    /// <summary>
    /// 底部 水平滚动条控件 是否可见转换器
    /// </summary>
    internal class ConverterBottomControlVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Visible;

            TextEditorType type = (TextEditorType)value;
            if (type == TextEditorType.Editor)
            {
                return Visibility.Visible;
            }
            else
            {
                return Visibility.Collapsed;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}