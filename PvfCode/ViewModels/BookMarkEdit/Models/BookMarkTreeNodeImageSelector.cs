using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.TreeList;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.interfaces;

using System.Collections.Generic;
using System.Windows.Media;

namespace PvfCode.ViewModels.BookMarkEdit.Models
{
    internal class BookMarkTreeNodeImageSelector : TreeListNodeImageSelector
    {
        public override ImageSource Select(TreeListRowData rowData)
        {
            if (rowData == null)
            {
                return null;
            }
            KeyValuePair<string, BookMarkDto> row = (KeyValuePair<string, BookMarkDto>)rowData.Row;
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
    }
}