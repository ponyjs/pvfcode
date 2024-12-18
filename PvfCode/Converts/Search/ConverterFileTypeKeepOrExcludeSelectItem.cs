using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.SearchModel.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.Search
{
    /// <summary>
    /// 文件类型保留或排除 SelectedItemConvert
    /// </summary>
    public class ConverterFileTypeKeepOrExcludeSelectItem : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            if (value == null) return null;
            switch ((RemoveOrKeepFileType)value)
            {
                case RemoveOrKeepFileType.排除:
                    return AppCore.Logger.GetStr("GlobalSearchWindow_FileTypeOption_Exclude");

              
                case RemoveOrKeepFileType.保留:
                    return AppCore.Logger.GetStr("GlobalSearchWindow_FileTypeOption_Keep");

               
       
            }
            return AppCore.Logger.GetStr("GlobalSearchWindow_FileTypeOption_Keep");

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (value == null) return null;
            if (value.ToString() ==(AppCore.Logger.GetStr("GlobalSearchWindow_FileTypeOption_Keep")))
            {
                return RemoveOrKeepFileType.保留;
            }
            return RemoveOrKeepFileType.排除;
        }
    }
}
