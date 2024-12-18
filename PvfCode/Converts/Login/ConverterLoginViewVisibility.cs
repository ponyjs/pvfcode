using PvfCode.ViewModels.Login;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PvfCode.Converts.Login
{
    public class ConverterLoginViewVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return Visibility.Visible;
            }
            var val = (LoginViewType)value;

            if (value.ToString() == parameter.ToString())
            {
                return Visibility.Visible;
            }
            if (val == LoginViewType.ForgetPassword && parameter.ToString() == "Register")
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}