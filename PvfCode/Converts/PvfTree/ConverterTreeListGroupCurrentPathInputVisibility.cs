using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    internal class ConverterTreeListGroupCurrentPathInputVisibility : IMultiValueConverter
    {
        //public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    return System.Windows.Visibility.Collapsed;
        //    if (System.Convert.ToBoolean(value))
        //    {
        //        var type = (TreeViewType)parameter;
        //        return type == TreeViewType.FileList ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        //    }
        //    //return System.Windows.Visibility.Collapsed;
        //}

        //public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    throw new NotImplementedException();
        //}
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (System.Convert.ToBoolean(values[1]))
            {
                if (!(values[0] is TreeViewType))
                {
                    return System.Windows.Visibility.Collapsed;

                }
                var type = (TreeViewType)values[0];
                return type == TreeViewType.FileList ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            }
            return System.Windows.Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}