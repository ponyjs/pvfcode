using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.Options.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.StoreList
{
    internal class ConverterStoreDataType : IValueConverter
    {
        private string Bookmark = AppSetting.Instance.GetIlogger().GetStr("ViewStoreList_StoreDataType_Bookmark");
        private string Macro = AppSetting.Instance.GetIlogger().GetStr("ViewStoreList_StoreDataType_Macro");
        private string FileListComment = AppSetting.Instance.GetIlogger().GetStr("ViewStoreList_StoreDataType_FileListComment");
        private string ScriptFileTabComment = AppSetting.Instance.GetIlogger().GetStr("ViewStoreList_StoreDataType_ScriptFileTabComment");
        private string ItemCodeHover = AppSetting.Instance.GetIlogger().GetStr("ViewStoreList_StoreDataType_ItemCodeHover");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //StoreType
            if (value == null) return null;

            switch ((StoreType)value)
            {
                case StoreType.书签:

                    return Bookmark;

                case StoreType.宏:
                    return Macro;

                case StoreType.文件资源管理器注释:
                    return FileListComment;
                case StoreType.脚本文件标签翻译:
                    return ScriptFileTabComment;
                case StoreType.代码智能提示:
                    return ItemCodeHover;
            }

            return ItemCodeHover;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            var val = value.ToString();
            if (val == (Bookmark))
            {
                return StoreType.书签;
            }
            else if (val == (Macro))
            {
                return StoreType.宏;
            }
            else if (val == (FileListComment))
            {
                return StoreType.文件资源管理器注释;
            }
            else if (val == (ScriptFileTabComment))
            {
                return StoreType.脚本文件标签翻译;
            }
            return StoreType.代码智能提示;
        }
    }
}