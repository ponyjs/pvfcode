using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Enums;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PvfCode.Converts.TextEdit.Search
{
    public class ConverterSearchResultNumVisibility : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Visibility.Collapsed;
            SourceType type = (SourceType)value;
            return type != SourceType.所有打开的文档 ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}