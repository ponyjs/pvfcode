using PvfCode.ViewModels.independent_drop.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace PvfCode.Converts.independent_drop
{
    /// <summary>
    /// 独立掉落右侧信息面板 根据掉落类型来显示
    /// </summary>
    public class Converter_independent_drop_DropInfoPanelVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return System.Windows.Visibility.Collapsed;
            }
            var type = ((DropType)value);
            if (parameter == null)
            {
                return System.Windows.Visibility.Collapsed;
            }
            if (type == DropType.Default && parameter.ToString() == "Default")
            {
                return System.Windows.Visibility.Visible;
            }
            else if ((type == DropType.List || type == DropType.DropFile) && parameter.ToString() == "List")
            {
                return System.Windows.Visibility.Visible;
            }

            return System.Windows.Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}