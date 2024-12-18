using PvfCode.Models.Enums;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.VsCodeEditor
{
    /// <summary>
    /// VsCode编辑器设定默认背景色 动态转换器
    /// </summary>
    public class ConverterVsCodeEditorDefaultBackColor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ThemeType theme = (ThemeType)Enum.Parse(typeof(ThemeType), value.ToString());

            switch (theme)
            {
                case ThemeType.VS2019Blue:
                    return System.Drawing.Color.FromName("#d6dbe9");

                case ThemeType.VS2019Dark:
                    return System.Drawing.Color.FromName("#1e1e1e");

                case ThemeType.VS2019Light:
                    return System.Drawing.Color.FromName("#eeeef2");
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}