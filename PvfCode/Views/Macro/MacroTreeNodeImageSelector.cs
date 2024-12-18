using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.TreeList;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.Macro;
using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace PvfCode.Views.Macro
{
    internal class MacroTreeNodeImageSelector : TreeListNodeImageSelector
    {
        public override ImageSource Select(TreeListRowData rowData)
        {
            if (rowData == null)
            {
                return null;
            }
            KeyValuePair<string, MacroData> row = (KeyValuePair<string, MacroData>)rowData.Row;
            var val = row.Value;
            if (val.IsFile)
            {
                return Res.Instance.MacroIcon;
            }
            else
            {
                if (row.Value.IsRoot)
                {
                    var type = (MacroType)Enum.Parse(typeof(MacroType), row.Key);
                    switch (type)
                    {
                        case MacroType.全局搜索:
                            return Res.Instance.FindinFiles_16x;

                        case MacroType.批量处理:
                            return Res.Instance.CollapseGroup_16x;
                    }
                    return null;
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
}