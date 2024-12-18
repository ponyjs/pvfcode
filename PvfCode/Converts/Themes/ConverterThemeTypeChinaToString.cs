using PvfCode.Models.BatchOperation.Enums;
using PvfCode.Models.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.Themes
{
    /// <summary>
    /// 语言包和主题枚举转换器
    /// </summary>
    public class ConverterThemeTypeToString : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((ThemeType)value)
            {
                case ThemeType.VS2019Blue:
                    return AppCore.Logger.GetStr("ViewGlobalOptions_Label_ColorTheme_Blue");

                case ThemeType.VS2019Dark:
                    return AppCore.Logger.GetStr("ViewGlobalOptions_Label_ColorTheme_Dark");

                default:
                    return AppCore.Logger.GetStr("ViewGlobalOptions_Label_ColorTheme_Light");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            if (value.ToString() == AppCore.Logger.GetStr("ViewGlobalOptions_Label_ColorTheme_Blue"))
            {
                return ThemeType.VS2019Blue;
            }
            else if (value.ToString() == AppCore.Logger.GetStr("ViewGlobalOptions_Label_ColorTheme_Dark"))
            {
                return ThemeType.VS2019Dark;
            }
            return ThemeType.VS2019Light;
        }
    }
}