using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.AniDesigner
{
    /// <summary>
    /// ani设计器中的 旋转图像 触发器转换器
    /// </summary>
    public class ConverterTriggerValue_IMAGE_ROTATE : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return (float)0;
            if (value is float)
            {
                return value;
            }
            return (float)0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}