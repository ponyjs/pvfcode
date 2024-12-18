using PvfCode.Models.BatchOperation.Enums;
using PvfCode.Models.Pvf.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.Batch
{
    public class ConverterBatchSourceComboxItem : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((TreeFilesSourceType)value)
            {
                case TreeFilesSourceType.所有待处理文件:
                    return AppCore.Logger.GetStr("BatchOperationView_Source_AllFiles");

                case TreeFilesSourceType.选中文件:
                    return AppCore.Logger.GetStr("BatchOperationView_Source_SelectedFiles");

                default:
                    return AppCore.Logger.GetStr("BatchOperationView_Source_SelectedFiles");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            if (value.ToString() == (AppCore.Logger.GetStr("BatchOperationView_Source_AllFiles")))
            {
                return TreeFilesSourceType.所有待处理文件;
            }
            return TreeFilesSourceType.选中文件;
        }
    }
}