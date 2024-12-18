using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace PvfCode.Converts.independent_drop
{
    public class ConverterNameTooltip : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            return $"{value}\r\n{AppCore.Logger.GetStr("independent_drop_ConverterNameTooltip")}";
            return $"{value}\r\n单击复制名称";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}