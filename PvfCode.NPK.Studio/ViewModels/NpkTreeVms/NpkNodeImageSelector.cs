using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.TreeList;
using PvfCode.NPK.Studio.Themes;
using PvfCode.NPK.Utils.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.NPK.Studio.ViewModels.NpkTreeVms
{
    internal class NpkNodeImageSelector : TreeListNodeImageSelector
    {
        public override ImageSource Select(TreeListRowData rowData)
        {
            if (rowData == null)
            {
                return null;
            }
            if (rowData.Row is KeyValuePair<string, NpkFile> npkFile)
            {
                if (rowData.IsExpanded)
                {
                    return Res.FolderOpen_16x;
                }
                return Res.FolderClosed_16x;
            }
            else if (rowData.Row is ImagePack)
            {
                return Res.Image_16x16;
            }
            return null;
        }
    }
}