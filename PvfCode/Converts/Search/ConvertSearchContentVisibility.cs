using PvfCode.Services.SearchModel;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PvfCode.Converts.Search
{
    public class ConvertSearchContentVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Visible;
            var type = (SearchType)value;
            if (parameter.ToString() == "脚本文件搜索内容")
            {
                return type == SearchType.ScriptContent ? Visibility.Visible : Visibility.Collapsed;
            }
            else
            {
                return type != SearchType.ScriptContent ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}