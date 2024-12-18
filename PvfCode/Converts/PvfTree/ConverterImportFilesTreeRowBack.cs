using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PvfCode.Converts.PvfTree
{
    public class ConverterImportFilesTreeRowBack : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            var row = (KeyValuePair<string, PvfTreeFileBase>)value;
            var tree = row.Value;
            if (tree.IsFile && tree.FileIsNull())
            {
                return new SolidColorBrush(Colors.Red);
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}