using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Dot;
using System;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// 编辑树列表注释
    /// </summary>
    public class ViewEditTreeCommentViewModel : ViewModelBase, IWindowBindingBase
    {
        public TreelistCommentRes TreeListComment { get; set; }
        public Action CloseAction { get; set; }

        private readonly PvfTreeFileBase TreeFile;

        public ViewEditTreeCommentViewModel(PvfTreeFileBase treeFile, Action closeAction)
        {
            this.CloseAction = closeAction;
            this.TreeFile = treeFile;
            AppSetting.Instance.PvfConfig.TreelistCommentDic.TryGetValue(treeFile.FullPath, out var treeListComment);

            this.TreeListComment = treeListComment == null ? new TreelistCommentRes
            {
                FilePath = treeFile.FullPath,
            } : treeListComment;

            this.TreeListComment.MasterIsShare = true;
        }

        [Command]
        public async void OnSave()
        {
            TreeListComment.Create = DateTime.Now;
            var status = await ServiceCloud.Instance.SaveTreelistComment(this.TreeListComment);
            if (status.IsError)
            {
                AppCore.Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveTreeListCommentError") + status.Msg);
                AppCore.ShowMsg(status.Msg);
            }
            else
            {
                this.TreeFile.CommentDoNotify();
                this.CloseAction();
            }
        }
    }
}