using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.TreeList;
using System.Collections.Generic;
using System.Windows.Media;

namespace PvfCode.ViewModels.TreeFolder
{
    internal class PvfTreeNodeImageSelector : TreeListNodeImageSelector
    {
        public override ImageSource Select(TreeListRowData rowData)
        {
            if (rowData == null)
            {
                return null;
            }
            KeyValuePair<string, PvfTreeFileBase> row = (KeyValuePair<string, PvfTreeFileBase>)rowData.Row;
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
                        if (val.File!= null && val.Pvf!= null && ImagePack2Service.Instance.TreeGetIcon(val.Pvf,val.File,out var imageSource) && imageSource!= null)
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
    }
}