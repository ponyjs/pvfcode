using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.NPK.Utils.Converter
{
    public class ConverterColorToRgbaText : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            if (value is System.Windows.Media.Color color)
            {
                return $"{color.R},{color.G},{color.B},{color.A}";
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            if (value is string str)
            {
                var arr = str.Split(",", options: StringSplitOptions.RemoveEmptyEntries);
                if (arr.Length != 4)
                {
                    return System.Windows.Media.Color.FromArgb(0, 0, 0, 0);
                }
                return System.Windows.Media.Color.FromArgb(ToByte(arr[3]), ToByte(arr[0]), ToByte(arr[1]), ToByte(arr[2]));
            }
            return System.Windows.Media.Color.FromArgb(0, 0, 0, 0);
        }

        private byte ToByte(string str)
        {
            return byte.TryParse(str, out var b) ? b : (byte)0;
        }
    }
}