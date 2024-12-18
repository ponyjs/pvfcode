using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 导入文件 文件资源管理器 文件是否为新增
    /// </summary>
    public class ConverterImportFileIsNewFile : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Visibility result = Visibility.Collapsed;

            var row = (PvfTreeFileBase)value;
            if (!row.IsFile) return result;
            var pvf = AppCore.ViewModelBase.PVF;
            if (pvf.PvfIsOpen)
            {
                result = !pvf.FileAny(row.FullPath) ? Visibility.Visible : Visibility.Collapsed;
            }
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}