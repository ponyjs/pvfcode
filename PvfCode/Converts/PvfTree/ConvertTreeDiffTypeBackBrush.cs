using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 差异比较器 差异行颜色转换器
    /// </summary>
    public class ConvertTreeDiffTypeBackBrush : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            PvfTreeFileDiff file = (PvfTreeFileDiff)value;
            if (file.IsFile && file.Diffs != null)
            {
                if (file.Diffs.Contains(Models.Pvf.PvfFileDiffModels.Enums.PvfFileDiffType.FilePath))
                {
                    return App.Current.TryFindResource("TreePvfDiffRowBackBrush");
                }
                return "#A7CD97";
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}