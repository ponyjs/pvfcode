using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    public class ConvertTreeItemName : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            var treeFile = (PvfTreeFileBase)value;
            if (!treeFile.IsFile) return null;
            return AppCore.ViewModelBase.PVF.GetItemName(treeFile.FullPath);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}