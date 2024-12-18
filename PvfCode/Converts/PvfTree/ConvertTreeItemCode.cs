using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    public class ConvertTreeItemCode : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            var treeFile = (PvfTreeFileBase)value;
            if (!treeFile.IsFile) return null;
            var file = AppCore.ViewModelBase.PVF.GetFile(treeFile.FullPath);
            if (file == null) return null;
            if (file.ItemCode == null) return null;
            return "(" + file.ItemCode + ")";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}