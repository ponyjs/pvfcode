using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 树节点差异转换器 返回True表示该节点有差异
    /// </summary>
    public class ConvertTreeRowIsDiff : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            PvfTreeFileDiff file = (PvfTreeFileDiff)value;
            if (file.IsFile)
            {
                var val = file.Diffs != null && file.Diffs.Count > 0;

                if (val)
                {
                    int i = 0;
                }
                return val;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}