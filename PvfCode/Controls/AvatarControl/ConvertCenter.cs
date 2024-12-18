using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PvfCode.Controls.AvatarControl
{
    public class ConvertCenter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return null;
            }
            var val = double.Parse(value.ToString()) / 2;

            return new Point(val, val);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}