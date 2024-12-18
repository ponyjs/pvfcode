using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.PvfTree
{
    /// <summary>
    /// 文件资源管理器 Row 的图标转换器
    /// </summary>
    public class ConverterTreeImage : IMultiValueConverter
    {
        private int num = 0;

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[1] is DevExpress.Xpf.Grid.TreeList.TreeListRowData rowData)
            {
                num++;
                //AppCore.Logger.Error(num.ToString());
                if (rowData == null) return null;
                if (values[0] == null) return null;

                KeyValuePair<string, PvfTreeFileBase> row = (KeyValuePair<string, PvfTreeFileBase>)values[0];
                var val = row.Value;
                if (val.IsFile)
                {
                    switch (AppSetting.Instance.PvfConfig.GetPvfFileType(System.IO.Path.GetExtension(row.Key)))
                    {
                        case PvfFileType.lst:
                            return Res.Instance.TreeFiles.Lst;

                        case PvfFileType.str:

                            return Res.Instance.TreeFiles.Str;

                        case PvfFileType.ani:
                            return Res.Instance.TreeFiles.Ani;

                        case PvfFileType.ui:
                            return Res.Instance.TreeFiles.Ui;

                        default:
                            if (val.File != null && val.Pvf != null && ImagePack2Service.Instance.TreeGetIcon(val.Pvf, val.File, out var imageSource) && imageSource != null)
                            {
                                return imageSource;
                            }
                            return Res.Instance.TreeFiles.Script_16x;
                    }
                }
                else
                {
                    if (rowData.IsExpanded)
                    {
                        return Res.Instance.TreeFiles.FolderOpened;
                    }
                    return Res.Instance.TreeFiles.FolderClosed;
                }
            }

            return null;
            //if (value is PvfTreeFileBase tree)
            //{
            //    if (tree.IsFile)
            //    {
            //    }
            //    else
            //    {
            //    }
            //}
        }

        public object[] ConvertBack(
          object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}