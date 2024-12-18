using Collections.Pooled;
using PvfCode;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.ViewModels.TreeFolder.Drop;
using System.Text;

namespace ViewModels.TreeFolder.Drop.DropDocument
{
    /// <summary>
    /// 文本编辑器默认的投放 投放代码！
    /// </summary>
    internal class DropDocument_Default : DropDocumentModelBase
    {
        public override void Drop(PooledSet<string> fileList, TextEditorBase editor, PvfFileDocument vm)
        {
            if (fileList == null || fileList.Count == 0)
            {
                AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverFail_NoFile"));
                return;
            }

            var files = AppCore.ViewModelBase.PVF.GetFiles(fileList);
            if (files == null && files.Count == 0)
            {
                AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeliverFail_NoFile"));
                return;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            PooledList<int> codes = new PooledList<int>();
            foreach (var item in files)
            {
                if (item.ItemCode != null)
                {
                    codes.Add(item.ItemCode.Value);
                }
            }
            if (codes.Count > 0)
            {
                StringBuilder bui = new StringBuilder();
                int num = 0;
                foreach (var item in codes)
                {
                    num++;
                    if (num == 15)
                    {
                        bui.Append("\r\n");
                        num = 0;
                    }
                    bui.Append(item + "\t");
                }
                this.DocumentAppend(bui, editor);
            }
        }
    }
}