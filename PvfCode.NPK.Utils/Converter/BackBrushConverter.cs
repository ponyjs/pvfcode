using System.Windows.Data;
using System.Windows.Media;

namespace PvfCode.NPK.Utils.Converter
{
    public class BackBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value != null)
            {
                return new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(value.ToString()));
            }
            return new SolidColorBrush((System.Windows.Media.Colors.Gray));
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value;
        }
    }
}