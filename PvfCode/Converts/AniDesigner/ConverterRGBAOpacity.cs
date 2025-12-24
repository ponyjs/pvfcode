using PvfCode.NPK.Utils.AniModel;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.AniDesigner
{
    /// <summary>
    /// RGBA透明度值转换器，将RGBA的A值转换为WPF Opacity (0.0-1.0)
    /// </summary>
    public class ConverterRGBAOpacity : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 1.0;
            if (value is RGBA rgba)
            {
                // 如果RGBA未设置（全为0），返回完全不透明
                if (rgba.IsNull())
                {
                    return 1.0;
                }
                return rgba.A / 255.0;
            }
            return 1.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
