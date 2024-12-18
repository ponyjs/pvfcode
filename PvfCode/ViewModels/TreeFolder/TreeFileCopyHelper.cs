using Collections.Pooled;
using PvfCode.ViewModels.TreeFolder.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// 树文件 剪贴板操作类
    /// </summary>
    internal class TreeFileCopyHelper : ModelBase
    {
        private static TreeFileCopyHelper _Instance;

        public static TreeFileCopyHelper Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new();
                }

                return _Instance;
            }
        }

        /// <summary>
        /// 待复制或剪切的文件
        /// </summary>
        public HashSet<string>? CopyFileList { get; set; }

        public TreeFileCopyStatus? CopyStatus { get; set; }

        public TreeViewType? TreeType { get; set; }

        public bool PasedIsEnabled
        {
            get
            {
                return CopyFileList != null;
            }
        }

        public async Task Add(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> treeFiles, TreeFileCopyStatus? status, TreeViewType? treeType)
        {
            await ClearOlCutStatus();

            TreeGroup treeGroup = TreeType == TreeViewType.SearchResult ? AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData : AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData;
            if (status == TreeFileCopyStatus.剪切)
            {
                await Task.Run(() => treeGroup.SetFilesCutStatus(treeFiles));
            }

            if (AppSetting.Instance.TreeSetting.CopyFilesSetToClipboard)
            {
                var files = treeGroup.SelectedNodesToFilePaths(treeFiles, GetTreeType.File);
                if (files != null && files.Count > 0)
                {
                    AppCore.CopyString(string.Join("\r\n", files));
                }
                else
                {
                    AppCore.CopyString("");
                }
            }

            CopyFileList = treeFiles.Select(it => it.Value.FullPath).ToHashSet();
            CopyStatus = status;
            TreeType = treeType;
            this.DoNotify(nameof(PasedIsEnabled));
        }

        /// <summary>
        /// 清除旧的树列表剪切状态
        /// </summary>
        public async Task ClearOlCutStatus()
        {
            if (CopyStatus == TreeFileCopyStatus.剪切)
            {
                TreeGroup treeGroup = TreeType == TreeViewType.SearchResult ? AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData : AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData;

                await Task.Run(() => treeGroup.ClearFileCopyStatus(this.CopyFileList));
            }
        }

        public async void OnPaste(string sourcePath)
        {
            if (CopyFileList == null)
            {
                return;
            }
            if (CopyStatus == TreeFileCopyStatus.从磁盘导入)
            {
            }
            else
            {
                var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Pasting"), App.Current.MainWindow);
                loading.Show();
                TreeGroup treeGroup = TreeType == TreeViewType.SearchResult ? AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData : AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData;
                var pvf = AppCore.ViewModelBase.PVF;
                if (CopyStatus == TreeFileCopyStatus.剪切)
                {
                    treeGroup.DeleteTreeNode(CopyFileList);
                }

                List<string> fileList = new List<string>();
                foreach (var item in CopyFileList)
                {
                    foreach (var re in pvf.MoveFile(item, sourcePath, CopyStatus == TreeFileCopyStatus.剪切))
                    {
                        fileList.Add(re);
                    }
                }
                if (fileList.Count > 0)
                {
                    await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(fileList));
                }
                loading.Close();
            }
            Clear();
        }

        public void Clear()
        {
            CopyFileList = null;
            CopyStatus = null;
            TreeType = null;
            this.DoNotify(nameof(PasedIsEnabled));
        }
    }
}