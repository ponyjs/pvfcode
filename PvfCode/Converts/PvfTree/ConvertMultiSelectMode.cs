using DevExpress.Xpf.Grid;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 树列表选择模式
    /// </summary>
    public class ConvertMultiSelectMode : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var re = MultiSelectMode.Row;
            if (value == null) return re;

            switch ((TreeViewType)value)
            {
                case TreeViewType.SelectFolder:
                    re = MultiSelectMode.None;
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