using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    internal class ConvertTreeDiffStrMess : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            PvfTreeFileDiff file = (PvfTreeFileDiff)value;
            if (file.IsFile)
            {
                if (file.Diffs != null && file.Diffs.Count > 0)
                {
                    if (file.Diffs.Contains(Models.Pvf.PvfFileDiffModels.Enums.PvfFileDiffType.FilePath))
                    {
                        return "Path";
                    }
                    else
                    {
                        return "Content";
                    }
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}