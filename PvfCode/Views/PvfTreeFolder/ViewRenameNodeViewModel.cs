using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.Views.PvfTreeFolder
{
    public class ViewRenameNodeViewModel : ViewModelBase
    {
        private readonly KeyValuePair<string, PvfTreeFileBase> TreeFileDic;
        public PvfTreeFileBase TreeFile { get; set; }
        private readonly Action ActionClose;
        public string Caption { get; set; }

        public string NewFileName
        {
            get { return GetProperty(() => NewFileName); }
            set { SetProperty(() => NewFileName, value); }
        }

        public ViewRenameNodeViewModel(KeyValuePair<string, PvfTreeFileBase> treeFileDic, Action actionClose)
        {
            this.TreeFileDic = treeFileDic;
            this.TreeFile = TreeFileDic.Value;
            Caption = TreeFile.IsFile ? AppSetting.Instance.GetIlogger().GetStr("ViewRenameNode_Label_FileName") : AppSetting.Instance.GetIlogger().GetStr("ViewRenameNode_Label_FolderName");

            ActionClose = actionClose;
            this.NewFileName = TreeFile.FileName;
        }

        [Command]
        public async void OnSave()
        {
            if (string.IsNullOrEmpty(this.NewFileName))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("ViewRenameNode_Label_PleaseInputNew"), Caption));
                return;
            }
            if (this.NewFileName == this.TreeFile.FileName)
            {
                //相等 关闭即可
                this.ActionClose();
            }
            this.NewFileName = this.NewFileName.Replace("\\", null).Replace("/", null).ToLower();
            bool isEx = !string.IsNullOrEmpty(System.IO.Path.GetExtension(this.NewFileName));
            string newFilePath = this.TreeFile.FullPath.Substring(0, this.TreeFile.FullPath.Length - this.TreeFile.FileName.Length)
                      + this.NewFileName.ToLower();
            if (AppCore.ViewModelBase.PVF.FileAny(newFilePath))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileAlreadyExists"), newFilePath));
                return;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            if (this.TreeFile.IsFile)
            {
                if (!isEx)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger().GetStr("mess_FileNameMustHaveExtension"), true);
                    return;
                }
                else
                {
                    AppCore.ViewModelBase.PVF.RenameFile(this.TreeFile.FullPath, newFilePath);

                    var group = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData;
                    group.DeleteTreeNode(this.TreeFileDic);
                    await group.CreateTrees(new PooledList<string>() { newFilePath }, null, group._Trees);
                    if (group.ShowSearchResulTrees)
                    {
                        await group.CreateTrees(new PooledList<string>() { newFilePath }, null, group._SearchResultTrees);
                    }
                    var sss = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(newFilePath);
                    if (sss != null)
                    {
                        AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(sss.Value);
                    }
                    this.ActionClose();
                }
            }
            else
            {
                if (isEx)
                {
                    var exName = System.IO.Path.GetExtension(this.NewFileName);
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FolderNameCannotHaveExtension"), exName));
                    return;
                }

                pvf.RenameFolder(this.TreeFile.FullPath, this.TreeFile.FileName, this.NewFileName);

                AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.DeleteTreeNode(this.TreeFileDic);

                await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(pvf.GetFiles(newFilePath)));
                var sss = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(newFilePath);
                //AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.Trees.NotifyObserversOfChange();
                //await Task.Delay(1000);
                if (sss != null)
                {
                    AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(sss.Value);
                }
                this.ActionClose();
            }
        }

        [Command]
        public void OnCancel()
        {
            this.ActionClose();
        }
    }
}