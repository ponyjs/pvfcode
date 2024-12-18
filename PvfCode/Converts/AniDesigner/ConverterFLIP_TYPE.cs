using PvfCode.NPK.Utils.AniModel.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.AniDesigner
{
    /// <summary>
    /// 翻转类型 值转换器
    /// </summary>
    public class ConverterFLIP_TYPE_X : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 1;
            if (value is FLIP_TYPE_Item item)
            {
                return item == FLIP_TYPE_Item.VERTICAL ? -1 : 1;
            }
            return 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ConverterFLIP_TYPE_Y : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 1;
            if (value is FLIP_TYPE_Item item)
            {
                return item == FLIP_TYPE_Item.HORIZON ? -1 : 1;
            }
            return 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}