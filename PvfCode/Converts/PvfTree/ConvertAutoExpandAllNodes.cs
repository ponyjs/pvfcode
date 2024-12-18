using PvfCode.ViewModels.TreeFolder;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    public class ConvertAutoExpandAllNodes : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return false;
            var re = false;
            switch ((TreeViewType)value)
            {
                case TreeViewType.SearchResult:
                    //case TreeViewType.ImportFiles:
                    re = false;
                    break;
            }
            return re;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}