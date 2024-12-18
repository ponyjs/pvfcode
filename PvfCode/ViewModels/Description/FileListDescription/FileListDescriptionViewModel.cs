using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Dot;
using PvfCode.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.Description.FileListDescription
{
    /// <summary>
    /// 文件资源管理器注释 ViewModel
    /// </summary>
    public class FileListDescriptionViewModel : ViewModelBase
    {
        private Dictionary<string, TreelistCommentRes> Source { get; set; }
        public PvfTreeViewModel TreeViewModel { get; set; }

        public TreelistCommentRes SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }

            set { SetProperty(() => SelectedItem, value); }
        }

        /// <summary>
        /// 要添加的数据
        /// </summary>
        public TreelistCommentRes AddData { get; set; }

        private readonly Action Close;

        public FileListDescriptionViewModel(Action close)
        {
            this.Source = new Dictionary<string, TreelistCommentRes>(AppSetting.Instance.PvfConfig.TreelistCommentDic);
            AddData = new TreelistCommentRes();
            this.TreeViewModel = new PvfTreeViewModel(PvfCode.ViewModels.TreeFolder.TreeViewType.FileListDescription);
            TreeViewModel.SelectedRowChangedEvent += TreeViewModel_SelectedRowChangedEvent;
            Close = close;
        }

        /// <summary>
        /// 删除选中
        /// </summary>
        [Command]
        public void OnDeleteSelectedItems()
        {
            if (this.TreeViewModel.IsSelectedNodes)
            {
                var fileList = this.TreeViewModel.GetSelectedFilePaths(TreeFolder.GetTreeType.All);

                foreach (var path in fileList)
                {
                    if (this.Source.ContainsKey(path))
                    {
                        this.Source.Remove(path);
                    }
                }
                TreeViewModel.RemoveSelectedNodes();
            }
        }

        [Command]
        public async void Loaded()
        {
            await TreeViewModel.TreeGroupData.CreateFileListDescriptionTrees(this.Source.Keys, this.Source);
        }

        [Command]
        public void OnSelectedFilePath()
        {
        }

        [Command]
        public async void OnAdd()
        {
            if (string.IsNullOrEmpty(this.AddData.FilePath))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputFilePath"));//请先输入文件路径
                return;
            }
            if (string.IsNullOrEmpty(this.AddData.Comment))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputComment"));// 请先输入注释
                return;
            }
            AddTreelistComment(this.AddData.CloneData());
            this.TreeViewModel.TreeGroupData.Clear();
            await TreeViewModel.TreeGroupData.CreateFileListDescriptionTrees(this.Source.Keys, this.Source);
            await Task.Delay(100);
            UpDateFileListComment(AddData.FilePath);

            //await AppSetting.Instance.SaveSetting();
        }

        /// <summary>
        /// 添加文件资源管理器注释
        /// </summary>
        public void AddTreelistComment(TreelistCommentRes treelistCommentRes)
        {
            if (Source.ContainsKey(treelistCommentRes.FilePath))
            {
                Source.Remove(treelistCommentRes.FilePath);
            }
            Source.Add(treelistCommentRes.FilePath, treelistCommentRes);
        }

        /// <summary>
        /// 更新文件资源管理器
        /// </summary>
        private void UpDateFileListComment(string filePath)
        {
            //更新注释
            var row = this.TreeViewModel.TreeGroupData.FilePathGetTreeNode(filePath);
            row?.Value.CommentDoNotify();

            row = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(filePath);
            row?.Value.CommentDoNotify();
            row = AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.FilePathGetTreeNode(filePath);
            row?.Value.CommentDoNotify();
            this.TreeViewModel.GoToNode(filePath);
        }

        /// <summary>
        /// 保存选中行注释
        /// </summary>
        [Command]
        public void OnSaveSelectedItem()
        {
            if (this.TreeViewModel.IsSelectedNodes && this.SelectedItem != null)
            {
                if (string.IsNullOrEmpty(this.SelectedItem.Comment))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputComment"));
                    return;
                }

                UpDateFileListComment(this.SelectedItem.FilePath);
                //await AppSetting.Instance.SaveSetting();
            }
        }

        /// <summary>
        /// 选择行更改
        /// </summary>
        /// <param name="selectedRow"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void TreeViewModel_SelectedRowChangedEvent(KeyValuePair<string, PvfTreeFileBase> selectedRow)
        {
            if (Source.TryGetValue(selectedRow.Value.FullPath, out var val))
            {
                SelectedItem = val;
            }
            else
            {
                SelectedItem = null;
            }
        }

        /// <summary>
        /// 保存
        /// </summary>
        [Command]
        public async void OnSave()
        {
            AppSetting.Instance.PvfConfig.TreelistCommentDic = this.Source;
            await AppSetting.Instance.SaveSetting();
            foreach (var item in AppSetting.Instance.PvfConfig.TreelistCommentDic)
            {
                AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(item.Key)?.Value.CommentDoNotify();
            }
            this.Close?.Invoke();
        }

        /// <summary>
        /// 卸载
        /// </summary>
        [Command]
        public void Unloaded()
        {
            TreeViewModel.SelectedRowChangedEvent -= TreeViewModel_SelectedRowChangedEvent;
        }
    }
}