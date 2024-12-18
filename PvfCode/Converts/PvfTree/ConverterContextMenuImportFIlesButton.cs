using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 导入到：XXX 转换器
    /// </summary>
    public class ConverterContextMenuImportFIlesButton : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            PvfTreeFileBase tree = (PvfTreeFileBase)value;
            if (tree.IsFile)
            {
                return System.IO.Path.GetDirectoryName(tree.FullPath)?.Replace('\\', '/');
            }
            else
            {
                return tree.FullPath;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}