using PvfCode.NPK.Utils.AniModel;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.NPK.Utils.Converter
{
    public class ConverterColorToRgba : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return System.Windows.Media.Color.FromArgb(0, 0, 0, 0);

            if (value is RGBA rgba)
            {
                return System.Windows.Media.Color.FromArgb((byte)rgba.A, (byte)rgba.R, (byte)rgba.G, (byte)rgba.B);
            }
            return System.Windows.Media.Color.FromArgb(0, 0, 0, 0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return new RGBA();
            if (value is System.Windows.Media.Color color)
            {
                return new RGBA(color.R, color.G, color.B, color.A);
            }
            return null;
        }
    }
}