using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TextEditLib.Converters
{
    public class ConverterEditorTypeToVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Visible;

            TextEditorType type = (TextEditorType)value;
            switch (type)
            {
                case TextEditorType.Editor:
                case TextEditorType.OutPut:
                case TextEditorType.Diff:
                    return Visibility.Visible;

                default:
                    return Visibility.Collapsed;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}