using PvfCode.Models.Options.Enums;
using PvfCode.ViewModels.PvfDiffTool.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.PvfDiff
{
    internal class ConverterPvfDiffShowMode : IValueConverter
    {
        private string PathDiff = AppSetting.Instance.GetIlogger().GetStr("PvfDiffControl_ShowMode_PathDiff");
        private string FileContentDiff = AppSetting.Instance.GetIlogger().GetStr("PvfDiffControl_ShowMode_FileContentDiff");
        private string PathAndFileDiff = AppSetting.Instance.GetIlogger().GetStr("PvfDiffControl_ShowMode_PathAndFileDiff");
        private string AllFile = AppSetting.Instance.GetIlogger().GetStr("PvfDiffControl_ShowMode_AllFile");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((PvfDiffTreeShowFilesType)value)
            {
                case PvfDiffTreeShowFilesType.路径差异:
                    return PathDiff;
                case PvfDiffTreeShowFilesType.文件内容差异:
                    return FileContentDiff;
                case PvfDiffTreeShowFilesType.路径差异和文件差异:
                    return PathAndFileDiff;
                case PvfDiffTreeShowFilesType.所有文件:
                    return AllFile;

            }
                    return AllFile;


        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            var val = value.ToString();
            if (val == (PathDiff))
            {
                return PvfDiffTreeShowFilesType.路径差异;
            }
            else if (val == (FileContentDiff))
            {
                return PvfDiffTreeShowFilesType.文件内容差异;
            }
            else if (val == (PathAndFileDiff))
            {
                return PvfDiffTreeShowFilesType.路径差异和文件差异;
            }
            return PvfDiffTreeShowFilesType.所有文件;
        }
    }
}