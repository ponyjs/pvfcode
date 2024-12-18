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
    /// 转换图像缩放 0=1
    /// </summary>
    public class ConverterImageRate : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 1;
            if (value is float f)
            {
                if (f == 0)
                {
                    return 1;
                }
                return f;
            }
            return 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
