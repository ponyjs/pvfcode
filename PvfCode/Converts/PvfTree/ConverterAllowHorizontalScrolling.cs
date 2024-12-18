using DevExpress.Xpf.Grid;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 树列表水平滚动条转换器
    /// </summary>
    public class ConverterAllowHorizontalScrolling : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (value == null) return new GridColumnWidth(1000, GridColumnUnitType.Pixel);

            return System.Convert.ToBoolean(value) ? "Auto" : new GridColumnWidth(1000, GridColumnUnitType.Pixel);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
}