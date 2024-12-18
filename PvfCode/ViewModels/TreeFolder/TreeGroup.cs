using Collections.Pooled;
using DevExpress.Mvvm.Native;
using PvfCode.Dot;
using PvfCode.Models.Pvf.ImportModels;
using PvfCode.Models.Pvf.PvfFileDiffModels.Enums;
using Swordfish.NET.Collections;
using Swordfish.NET.Collections.Auxiliary;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.ViewModels.TreeFolder
{
    public class TreeGroup : ModelBase
    {
        private readonly TreeViewType TreeType;

        public ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> _Trees;

        /// <summary>
        /// 树列表 数据源
        /// </summary>
        public ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> Trees
        {
            get
            {
                return ShowSearchResulTrees ? _SearchResultTrees : _Trees;
            }
            set
            {
                _Trees = value;
                this.DoNotify(nameof(Trees));
                if (!ShowSearchResulTrees)
                {
                    this.UpdateFileCount();
                }
            }
        }

        /// <summary>
        /// 获取树所有节点 因Trees可能是搜索结果 所以请直接调用次函数获取
        /// </summary>
        /// <returns></returns>
        public ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> GetTrees()
        {
            return this._Trees;
        }

        /// <summary>
        /// 查找面板选项
        /// </summary>
        public ViewModels.TreeFolder.SearchPanelOptions SearchPanelOptions { get; set; }

        /// <summary>
        /// 查找结果
        /// </summary>
        public ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>? _SearchResultTrees;

        /// <summary>
        /// 显示查找结果
        /// </summary>
        public bool ShowSearchResulTrees { get; set; }

        /// <summary>
        ///
        /// </summary>
        public void ClearSearchResult()
        {
            this._SearchResultTrees = null;
            this.ShowSearchResulTrees = false;
            this.DoNotify(nameof(this.Trees));
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public TreeGroup(TreeViewType treeType)
        {
            SearchPanelOptions = new SearchPanelOptions();
            this.TreeType = treeType;
            this.Trees = new();
            InitChildSelector();
            switch (this.TreeType)
            {
                case TreeViewType.SearchResult:
                    this.LoadingTitle = AppSetting.Instance.GetIlogger().GetStr("mess_Searching");
                    break;

                default:
                    this.LoadingTitle = "Loading...";
                    break;
            }
        }

        private PVfTreeChildrenSelector _ChildNodesSelector;

        public PVfTreeChildrenSelector ChildNodesSelector
        {
            get { return _ChildNodesSelector; }
            set { _ChildNodesSelector = value; this.DoNotify(nameof(ChildNodesSelector)); }
        }

        private bool _Loading;

        public bool Loading
        {
            get { return _Loading; }
            set { _Loading = value; this.DoNotify(nameof(Loading)); }
        }

        private string _LoadingTitle;

        public string LoadingTitle
        {
            get { return _LoadingTitle; }
            set { _LoadingTitle = value; this.DoNotify(LoadingTitle); }
        }

        /// <summary>
        /// 文件数量
        /// </summary>
        public int FileCount
        {
            get { return GetFileCount(); }
        }

        /// <summary>
        /// 更新文件数量
        /// </summary>
        public void UpdateFileCount()
        {
            this.DoNotify(nameof(FileCount));
        }

        private IEnumerable GetChildItems(object obj)
        {
            if (obj == null) return null;
            KeyValuePair<string, PvfTreeFileBase>? item = (KeyValuePair<string, PvfTreeFileBase>)obj;
            if (item == null) return null;
            //if (item.Value.IsFile || !item.Value.HaveChildren()) return null;
            if (item.Value.Value.IsFileMethon()) return null;
            //.ToArray().OrderBy(it => it.Key).OrderBy(it => it.Value.IsFile)
            return item.Value.Value.Children;
        }

        /// <summary>
        /// 获取是文件夹的子节点
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private IEnumerable GetChildItemsInFolder(object obj)
        {
            if (obj == null) return null;
            KeyValuePair<string, PvfTreeFileBase> item = (KeyValuePair<string, PvfTreeFileBase>)obj;

            //if (item.Value.IsFile || !item.Value.HaveChildren()) return null;
            if (item.Value.IsFileMethon()) return null;
            //.OrderBy(it => it.Key)
            return GetFolderTreeFile(item.Value.Children);
        }

        private Dictionary<string, PvfTreeFileBase> GetFolderTreeFile(IDictionary<string, PvfTreeFileBase> trees)
        {
            Dictionary<string, PvfTreeFileBase> dic = new();
            foreach (var item in trees)
            {
                if (!item.Value.IsFile)
                {
                    dic.Add(item.Key, item.Value);
                }
            }
            return dic;
        }

        /// <summary>
        /// 初始化子节点选择器
        /// </summary>
        private void InitChildSelector()
        {
            switch (this.TreeType)
            {
                case TreeViewType.SelectFolder:
                    ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItemsInFolder);
                    break;

                default:
                    ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItems);
                    break;
            }
        }

        /// <summary>
        /// 清空
        /// </summary>
        public void Clear()
        {
            this._Trees = null;
            this._SearchResultTrees = null;
            this.Trees = null;
            ClearSearchResult();
        }

        private readonly char[] SplitStr = new[] { '\\', '/' };

        #region 文件资管理器创建树

        public async Task<ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>> CreateTrees(PooledList<string> fileList, PvfGroup? pvf = null, ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source = null)
        {
            //return null;
            if (Trees == null) Trees = new();
            if (source == null)
            {
                source = this._Trees;
            }

            if (fileList == null || fileList.Count() == 0)
            {
                return Trees;
            }

            var treesRoot = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();

            Loading = true;
            if (pvf == null)
            {
                pvf = AppCore.ViewModelBase.PVF;
            }

            await Task.Run(() => CreateTreeTaskAsync(fileList, pvf, source));
            this.UpdateFileCount();
            if (Trees != null)
            {
                //this.DoNotify(nameof(Trees));
                source.NotifyObserversOfChange();
            }
            //fileList.Dispose();

            Loading = false;
            return Trees;
        }

        private Task CreateTreeTaskAsync(IEnumerable<string> fileList, PvfGroup pvf, ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source)
        {
            if (!fileList.Any())
            {
                return Task.CompletedTask;
            }
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 1,
            };
            if (fileList.Count() >= 100)
            {
                options.MaxDegreeOfParallelism = 100;
            }
            else
            {
                options.MaxDegreeOfParallelism = 1;
            }
            var chrArray = SplitStr;
            bool sortRoot = false;

            Parallel.ForEach(fileList.Where(it => it != null), options, (fullPath, ct) =>
            {
                var list0 = source;
                var strArrays = fullPath.Split(chrArray);
                short level = 0;
                int nowCount = strArrays.Length - 1;
                StringBuilder nowFileName = new StringBuilder();

                foreach (var fileName in strArrays)
                {
                    lock (this)
                    {
                        if (level == 0)
                        {
                            nowFileName.Append(fileName);
                        }
                        else
                        {
                            nowFileName.Append("/");
                            nowFileName.Append(fileName);
                        }
                        if (list0.TryGetValue(fileName, out var tree))
                        {
                            list0 = tree.Children;
                        }
                        else
                        {
                            var treeFile = new PvfTreeFile(pvf, nowFileName.ToString(), fileName, level == nowCount, level);
                            if (level == 0)
                            {
                                sortRoot = true;
                            }
                            list0.AddTry(fileName, treeFile);

                            list0 = treeFile.Children;
                        }
                    }
                    level++;
                }
            });

            Stopwatch sw = new Stopwatch();
            sw.Start();
            if (sortRoot)
            {
                TreeFolderHelper.SortTrees(source);//给根节点排序
            }

            sw.Stop();
            TimeSpan timespan = sw.Elapsed;
            //AppCore.Logger.Error($"程序耗时:'{timespan}'秒");
            return Task.CompletedTask;
        }

        public async Task CreateTreesFolder(PooledList<string> fileList, PvfGroup? pvf = null, ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source = null)
        {
            //return null;
            if (Trees == null) Trees = new();
            if (source == null)
            {
                source = this._Trees;
            }

            if (fileList == null || fileList.Count() == 0)
            {
                return;
            }

            var treesRoot = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();

            Loading = true;
            if (pvf == null)
            {
                pvf = AppCore.ViewModelBase.PVF;
            }

            await Task.Run(() => CreateTreeFolderTaskAsync(fileList, pvf, source));
            this.UpdateFileCount();
            if (Trees != null)
            {
                //this.DoNotify(nameof(Trees));
                source.NotifyObserversOfChange();
            }
            //fileList.Dispose();

            Loading = false;
        }

        private Task CreateTreeFolderTaskAsync(IEnumerable<string> fileList, PvfGroup pvf, ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source)
        {
            if (!fileList.Any())
            {
                return Task.CompletedTask;
            }
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 1,
            };
            if (fileList.Count() >= 100)
            {
                options.MaxDegreeOfParallelism = 100;
            }
            else
            {
                options.MaxDegreeOfParallelism = 1;
            }
            var chrArray = SplitStr;
            bool sortRoot = false;
            Parallel.ForEach(fileList.Where(it => it != null), options, (fullPath, ct) =>
            {
                var list0 = source;
                var strArrays = fullPath.Split(chrArray);
                short level = 0;
                int nowCount = strArrays.Length - 1;
                StringBuilder nowFileName = new StringBuilder();

                foreach (var fileName in strArrays)
                {
                    lock (this)
                    {
                        if (level == 0)
                        {
                            nowFileName.Append(fileName);
                        }
                        else
                        {
                            nowFileName.Append("/");
                            nowFileName.Append(fileName);
                        }
                        if (list0.TryGetValue(fileName, out var tree))
                        {
                            list0 = tree.Children;
                        }
                        else
                        {
                            var treeFile = new PvfTreeFile(pvf, nowFileName.ToString(), fileName, false, level);
                            if (level == 0)
                            {
                                sortRoot = true;
                            }
                            list0.AddTry(fileName, treeFile);

                            list0 = treeFile.Children;
                        }
                    }
                    level++;
                }
            });

            Stopwatch sw = new Stopwatch();
            sw.Start();
            if (sortRoot)
            {
                TreeFolderHelper.SortTrees(source);//给根节点排序
            }

            sw.Stop();
            TimeSpan timespan = sw.Elapsed;
            //AppCore.Logger.Error($"程序耗时:'{timespan}'秒");
            return Task.CompletedTask;
        }

        #endregion 文件资管理器创建树

        #region 文件资源管理器注释管理器 创建树

        public async Task<ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>> CreateFileListDescriptionTrees(IEnumerable<string> fileList, Dictionary<string, TreelistCommentRes> treelistCommentSource, PvfGroup? pvf = null, ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source = null)
        {
            if (Trees == null) Trees = new();
            if (source == null)
            {
                source = this._Trees;
            }

            if (fileList == null || fileList.Count() == 0)
            {
                return Trees;
            }

            var treesRoot = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();

            Loading = true;
            if (pvf == null)
            {
                pvf = AppCore.ViewModelBase.PVF;
            }

            await Task.Run(() => CreateFileListDescriptionTreeTaskAsync(fileList, pvf, treelistCommentSource, source));

            if (Trees != null)
            {
                this.DoNotify(nameof(Trees));

                source.NotifyObserversOfChange();
            }

            this.UpdateFileCount();
            Loading = false;
            return Trees;
        }

        private Task CreateFileListDescriptionTreeTaskAsync(IEnumerable<string> fileList, PvfGroup pvf, Dictionary<string, TreelistCommentRes> treelistCommentSource, ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source)
        {
            if (!fileList.Any())
            {
                return Task.CompletedTask;
            }
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 1,
            };
            if (fileList.Count() >= 100)
            {
                options.MaxDegreeOfParallelism = 100;
            }
            else
            {
                options.MaxDegreeOfParallelism = 1;
            }
            var chrArray = SplitStr;

            Parallel.ForEach(fileList.Where(it => it != null), options, (fullPath, ct) =>
            {
                var list0 = source;
                var strArrays = fullPath.Split(chrArray);
                short level = 0;
                int nowCount = strArrays.Length - 1;
                string? nowFileName = null;
                foreach (var fileName in strArrays)
                {
                    if (level == 0)
                    {
                        nowFileName = fileName;
                    }
                    else
                    {
                        nowFileName += "/" + fileName;
                    }
                    lock (this)
                    {
                        if (list0.TryGetValue(fileName, out var tree))
                        {
                            list0 = tree.Children;
                        }
                        else
                        {
                            var treeFile = new PvfTreeFileFileListDescription(pvf, nowFileName, fileName, level == nowCount, level, treelistCommentSource);

                            list0.AddTry(fileName, treeFile);

                            list0 = treeFile.Children;
                        }
                    }
                    level++;
                }
            });
            TreeFolderHelper.SortTrees(source);//给根节点排序
            return Task.CompletedTask;
        }

        #endregion 文件资源管理器注释管理器 创建树

        #region 差异比较器创建树

        public async Task DiffCreateTrees(IDictionary<string, List<PvfFileDiffType>?> fileList, TreeViewType treeViewType)
        {
            if (Trees == null) Trees = new();
            if (fileList == null || fileList.Count() == 0)
            {
                return;
            }
            var treesRoot = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();

            Loading = true;

            await Task.Run(() => DiffCreateTreesTask(fileList, treeViewType));

            if (Trees != null)
            {
                this.DoNotify(nameof(Trees));

                this.Trees.NotifyObserversOfChange();
            }

            this.UpdateFileCount();
            Loading = false;
        }

        public Task DiffCreateTreesTask(IDictionary<string, List<PvfFileDiffType>?> fileList, TreeViewType treeViewType)
        {
            if (!fileList.Any())
            {
                return Task.CompletedTask;
            }
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 100,
            };
            if (fileList.Count() >= 100)
            {
                options.MaxDegreeOfParallelism = 100;
            }
            else
            {
                options.MaxDegreeOfParallelism = 1;
            }
            var chrArray = SplitStr;

            Parallel.ForEach(fileList.ToArray().Where(it => it.Key != null), options, (row, ct) =>
            {
                var list0 = Trees;
                var strArrays = row.Key.Split(chrArray);
                short level = 0;
                int nowCount = strArrays.Length - 1;
                StringBuilder nowFileName = new StringBuilder();
                foreach (var fileName in strArrays)
                {
                    lock (this)
                    {
                        if (level == 0)
                        {
                            nowFileName.Append(fileName);
                        }
                        else
                        {
                            nowFileName.Append("/");
                            nowFileName.Append(fileName);
                        }
                        if (list0.TryGetValue(fileName, out var tree))
                        {
                            list0 = tree.Children;
                        }
                        else
                        {
                            bool isFile = level == nowCount;
                            var treeFile = new PvfTreeFileDiff(AppCore.ViewModelBase.PVF, nowFileName.ToString(), fileName, isFile, level, isFile ? row.Value : null, treeViewType);
                            list0.AddTry(fileName, treeFile);

                            list0 = treeFile.Children;
                        }
                    }
                    level++;
                }
            });
            TreeFolderHelper.SortTrees(Trees);//给根节点排序
            return Task.CompletedTask;
        }

        #endregion 差异比较器创建树

        #region 导入文件创建树

        /// <summary>
        /// 导入文件创建树
        /// </summary>
        /// <param name="fileList"></param>
        /// <param name="targetPath"></param>
        /// <param name="is7zip"></param>
        /// <returns></returns>
        public async Task ImportFilesCreateTrees(IEnumerable<ImportFileItem> fileList, string targetPath, bool is7zip = false)
        {
            if (this.Trees == null) this.Trees = new();
            if (fileList == null) return;
            await Task.Run(() => ImportFilesCreateTreesTaskAsync(fileList.ToArray(), targetPath, is7zip));
            if (Trees != null)
            {
                this.Trees.NotifyObserversOfChange();
            }
            this.UpdateFileCount();
        }

        private async Task ImportFilesCreateTreesTaskAsync(IEnumerable<ImportFileItem> fileList, string targetPath, bool is7zip)
        {
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 1,
            };
            if (fileList.Count() >= 100)
            {
                options.MaxDegreeOfParallelism = 100;
            }
            else
            {
                options.MaxDegreeOfParallelism = 1;
            }
            if (is7zip)
            {
                if (!string.IsNullOrEmpty(targetPath))
                {
                    targetPath += "/";
                }
            }
            bool targetPathIsNull = targetPath == null;
            var chrArray = SplitStr;

            await Parallel.ForEachAsync(fileList, options, async (importItem, ct) =>
            {
                var list0 = Trees;
                string fullPathNew;
                if (targetPathIsNull)
                {
                    fullPathNew = importItem.FilePath;
                }
                else
                {
                    fullPathNew = targetPath + importItem.FilePath;
                }

                var strArrays = fullPathNew.ToLower().Split(chrArray, StringSplitOptions.RemoveEmptyEntries);
                short level = 0;
                int nowCount = strArrays.Length - 1;
                StringBuilder nowFileName = new StringBuilder();
                foreach (var fileName in strArrays)
                {
                    lock (this)
                    {
                        if (level == 0)
                        {
                            nowFileName.Append(fileName);
                        }
                        else
                        {
                            nowFileName.Append("/");
                            nowFileName.Append(fileName);
                        }
                        if (list0.TryGetValue(fileName, out var tree))
                        {
                            list0 = tree.Children;
                        }
                        else
                        {
                            bool isFile = level == nowCount;
                            var treeFile = new PvfTreeFileImport(AppCore.ViewModelBase.PVF, nowFileName.ToString(), fileName, isFile, level, isFile ? importItem : null);
                            list0.AddTry(fileName, treeFile);

                            list0 = treeFile.Children;
                        }
                    }
                    level++;
                }
            });
            TreeFolderHelper.SortTrees(Trees);//给根节点排序
        }

        #endregion 导入文件创建树

        /// <summary>
        /// 使用前自行判断是否重复 自行更新数据源
        /// </summary>
        /// <param name="key"></param>
        /// <param name="tree"></param>
        public void AddNode(string key, PvfTreeFileBase tree, IDictionary<string, PvfTreeFileBase>? source = null)
        {
            if (source == null)
            {
                source = this._Trees;
                source.Add(key, tree);
            }
            else
            {
                var list0 = _Trees;
                string[] arr = tree.FullPath.Split(this.SplitStr, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < arr.Length; i++)
                {
                    if (list0.ContainsKey(arr[i]))
                    {
                        list0 = list0[arr[i]].Children;
                    }
                }
                list0.Add(key, tree);
            }
            this.Trees.NotifyObserversOfChange();
        }

        public void AddFolder(string newFilePath, int level)
        {
        }

        /// <summary>
        /// 选中节点 转文件路径集合
        /// </summary>
        /// <param name="selecteddic"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public PooledSet<string> SelectedNodesToFilePaths(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> selecteddic, GetTreeType type)
        {
            PooledSet<string> re = new();
            if (selecteddic == null || selecteddic.Count() == 0) return re;

            foreach (var selected in selecteddic.OrderBy(it => it.Key).OrderByDescending(it => it.Value.IsFile))
            {
                switch (type)
                {
                    case GetTreeType.File:
                        if (selected.Value.IsFile)
                        {
                            re.Add(selected.Value.FullPath);
                        }
                        break;

                    case GetTreeType.Folder:
                        if (!selected.Value.IsFile)
                        {
                            re.Add(selected.Value.FullPath);
                        }
                        break;

                    case GetTreeType.All:
                        re.Add(selected.Value.FullPath);
                        break;
                }

                if (selected.Value.HaveChildren())
                {
                    var list = SelectedNodesToFilePaths(selected.Value.Children, type);
                    if (list.Count > 0)
                    {
                        re.AddRange(list.ToArray());
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 选中节点 转文件路径集合
        /// </summary>
        /// <param name="selecteddic"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public PooledSet<string> SelectedNodesToFilePaths(IDictionary<string, PvfTreeFileBase> dic, GetTreeType type)
        {
            PooledSet<string> re = new();
            foreach (var item in dic.OrderBy(it => it.Key).OrderByDescending(it => it.Value.IsFile))
            {
                switch (type)
                {
                    case GetTreeType.File:
                        if (item.Value.IsFile)
                        {
                            re.Add(item.Value.FullPath);
                        }
                        break;

                    case GetTreeType.Folder:
                        if (!item.Value.IsFile)
                        {
                            re.Add(item.Value.FullPath);
                        }
                        break;

                    case GetTreeType.All:
                        re.Add(item.Value.FullPath);
                        break;
                }
                if (item.Value.HaveChildren())
                {
                    PooledSet<string> list = SelectedNodesToFilePaths(item.Value.Children, type);
                    if (list.Count > 0)
                    {
                        re.AddRange(list.ToArray());
                    }
                }
            }

            return re;
        }

        public void DeleteTreeNodes(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> selecteddic)
        {
            Action<ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>> act = trees =>
            {
                foreach (KeyValuePair<string, PvfTreeFileBase> selected in selecteddic)
                {
                    string fullPath = selected.Value.FullPath;
                    if (fullPath.IndexOf("/") < 0)
                    {
                        trees.RemoveTry(selected.Key);
                    }
                    else
                    {
                        var list0 = trees;
                        string[] arr = fullPath.Split(this.SplitStr, StringSplitOptions.RemoveEmptyEntries);
                        PvfTreeFileBase tree = null;
                        for (int i = 0; i < arr.Length - 1; i++)
                        {
                            var strA = arr[i];
                            if (list0.TryGetValue(strA, out tree))
                                list0 = tree.Children;
                        }
                        list0.RemoveTry(arr[arr.Length - 1]);
                    }
                }
                trees.NotifyObserversOfChange();
            };
            //从文件资源管理器中删除
            if (this._Trees != null && this._Trees.Any())
            {
                act.Invoke(_Trees);
            }
            //从文件资源管理器查找结果中删除
            if (this._SearchResultTrees != null && this._SearchResultTrees.Any())
            {
                act.Invoke(_SearchResultTrees);
            }
        }

        public void DeleteTreeNode(KeyValuePair<string, PvfTreeFileBase> node)
        {
            Action<ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>> act = trees =>
            {
                if (trees == null)
                {
                    return;
                }
                string fullPath = node.Value.FullPath;
                if (fullPath.IndexOf("/") < 0)
                {
                    trees.RemoveTry(node.Key);
                }
                else
                {
                    var list0 = trees;
                    string[] arr = fullPath.Split(this.SplitStr, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < arr.Length - 1; i++)
                    {
                        var strA = arr[i];
                        if (list0.TryGetValue(strA, out var tree))
                            list0 = tree.Children;
                    }
                    list0.RemoveTry(arr[arr.Length - 1]);
                }
            };

            if (this.ShowSearchResulTrees)
            {
                act.Invoke(this._SearchResultTrees);
            }
            act.Invoke(this._Trees);

            this.Trees.NotifyObserversOfChange();
        }

        /// <summary>
        /// 使用路径删除 节点
        /// </summary>
        /// <param name="fileList"></param>
        public void DeleteTreeNode(IEnumerable<string> fileList)
        {
            if (fileList == null) return;
            HashSet<KeyValuePair<string, PvfTreeFileBase>> list = new();
            foreach (string file in fileList)
            {
                var node = FilePathGetTreeNode(file);
                if (node != null)
                {
                    list.Add(node.Value);
                }
            }
            DeleteTreeNodes(list);
        }

        public List<KeyValuePair<string, PvfTreeFileBase>> FilePathGetTreeNode(IEnumerable<string> fileList)
        {
            if (fileList == null)
            {
                return null;
            }
            List<KeyValuePair<string, PvfTreeFileBase>> result = new List<KeyValuePair<string, PvfTreeFileBase>>();
            foreach (var filePath in fileList)
            {
                var val = FilePathGetTreeNode(filePath);
                if (val != null)
                {
                    result.Add(val.Value);
                }
            }
            return result;
        }

        /// <summary>
        /// 使用文件路径获取 Node
        /// </summary>
        /// <param name="filePath"></param>
        public KeyValuePair<string, PvfTreeFileBase>? FilePathGetTreeNode(string filePath, IDictionary<string, PvfTreeFileBase>? source = null)
        {
            if (source == null)
            {
                source = this.Trees;
            }
            if (source == null)
            {
                return null;
            }
            if (filePath.IndexOf("/") < 0)
            {
                if (source.ContainsKey(filePath))
                {
                    return ToKeyValuePair(this.Trees, filePath);
                }
                return null;
            }

            var list0 = source;
            string[] arr = filePath.Split(this.SplitStr, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < arr.Length - 1; i++)
            {
                var strA = arr[i];
                if (list0.TryGetValue(strA, out var tree))
                    list0 = tree.Children;
            }
            return ToKeyValuePair(list0, arr[arr.Length - 1]);
        }

        private KeyValuePair<string, PvfTreeFileBase>? ToKeyValuePair(IDictionary<string, PvfTreeFileBase> dic, string key)
        {
            foreach (var item in dic)
            {
                if (item.Key == key)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取目录下的所有文件
        /// </summary>
        /// <param name="pvfTreeFile"></param>
        /// <returns></returns>
        public List<string> GetFolderChildren(PvfTreeFileBase pvfTreeFile)
        {
            List<string> fileList = new List<string>();
            foreach (var item in pvfTreeFile.Children)
            {
                if (item.Value.IsFile)
                {
                    fileList.Add(item.Value.FullPath);
                }
                else
                {
                    if (item.Value.HaveChildren())
                    {
                        var temp = GetFolderChildren(item.Value);
                        if (temp.Count > 0)
                        {
                            fileList.AddRange(temp);
                        }
                    }
                }
            }
            return fileList;
        }

        /// <summary>
        /// 获取目录下有多少个文件夹
        /// </summary>
        /// <returns></returns>
        public int GetFolderChildrenFolderCount(PvfTreeFileBase pvfTreeFile)
        {
            int count = 0;
            foreach (var item in pvfTreeFile.Children)
            {
                if (!item.Value.IsFile)
                {
                    if (item.Value.HaveChildren())
                    {
                        var temp = GetFolderChildrenFolderCount(item.Value);
                        count += temp;
                    }
                    count++;
                }
            }
            return count;
        }

        public IList<string> GetFolderPaths()
        {
            List<string> paths = new List<string>();
            foreach (var tree in this.Trees)
            {
                if (!tree.Value.IsFile)
                {
                    paths.Add(tree.Key);
                    if (tree.Value.HaveChildren())
                    {
                        var list = GetFolderPaths(tree.Value);
                        if (list.Any())
                        {
                            paths.AddRange(list);
                        }
                    }
                }
            }
            return paths;
        }

        public List<string> GetFolderPaths(PvfTreeFileBase treeFile)
        {
            List<string> paths = new();
            foreach (var tree in treeFile.Children)
            {
                if (!tree.Value.IsFile)
                {
                    paths.Add(tree.Value.FullPath);
                    if (tree.Value.HaveChildren())
                    {
                        var list = GetFolderPaths(tree.Value);
                        if (list.Any())
                        {
                            paths.AddRange(list);
                        }
                    }
                }
            }
            return paths;
        }

        /// <summary>
        /// 获取文件数量
        /// </summary>
        /// <returns></returns>
        private int GetFileCount()
        {
            if (this.Trees == null) return 0;
            int count = 0;
            foreach (var tree in this.Trees.ToArray())
            {
                if (tree.Value.IsFile)
                {
                    Interlocked.Increment(ref count);//带锁的递增

                    //count++;
                }
                else if (tree.Value.HaveChildren())
                {
                    count += GetFileCountChildren(tree.Value.Children.Values);
                }
            }
            return count;
        }

        private int GetFileCountChildren(IEnumerable<PvfTreeFileBase> values)
        {
            int count = 0;

            foreach (var tree in values.ToArray())
            {
                if (tree.IsFile)
                {
                    Interlocked.Increment(ref count);//带锁的递增
                    //count++;
                }
                else if (tree.HaveChildren())
                {
                    count += GetFileCountChildren(tree.Children.Values);
                }
            }
            return count;
        }

        /// <summary>
        /// 获取所有文件
        /// </summary>
        /// <returns></returns>
        public List<string> GetAllFilePaths()
        {
            List<string> paths = new();
            if (this.Trees == null)
            {
                return paths;
            }
            foreach (var tree in this.Trees.Values)
            {
                if (tree.IsFile)
                {
                    paths.Add(tree.FullPath);
                }
                else if (tree.HaveChildren())
                {
                    var temps = GetFilePaths(tree.Children.Values);
                    if (temps.Count > 0)
                    {
                        paths.AddRange(temps);
                    }
                }
            }
            return paths;
        }

        public List<string> GetFilePaths(IEnumerable<PvfTreeFileBase> values)
        {
            List<string> paths = new List<string>();
            foreach (var tree in values)
            {
                if (tree.IsFile)
                {
                    paths.Add(tree.FullPath);
                }
                else if (tree.HaveChildren())
                {
                    var temps = GetFilePaths(tree.Children.Values.ToList());
                    if (temps.Count > 0)
                    {
                        paths.AddRange(temps);
                    }
                }
            }
            return paths;
        }

        /// <summary>
        /// 获取所有待导入原始文件
        /// </summary>
        /// <returns></returns>
        public List<ImportFileItem> GetAllImportItems()
        {
            if (this.Trees == null) return null;
            List<ImportFileItem> re = new();
            foreach (PvfTreeFileImport tree in this.Trees.Values)
            {
                if (tree.IsFile)
                {
                    re.Add(tree.ImportItem);
                }
                else
                {
                    if (tree.HaveChildren())
                    {
                        var temp = GetImportItems(tree.Children.Values);
                        if (temp.Count > 0)
                        {
                            re.AddRange(temp);
                        }
                    }
                }
            }
            return re;
        }

        public List<ImportFileItem> GetImportItems(IEnumerable<PvfTreeFileBase> values)
        {
            List<ImportFileItem> re = new();
            foreach (PvfTreeFileImport tree in values)
            {
                if (tree.IsFile)
                {
                    re.Add(tree.ImportItem);
                }
                else
                {
                    if (tree.HaveChildren())
                    {
                        var temp = GetImportItems(tree.Children.Values);
                        if (temp.Count > 0)
                        {
                            re.AddRange(temp);
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 设置选中文件 复制剪切状态
        /// </summary>
        /// <param name="status"></param>
        public Task SetFilesCutStatus(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> treeFiles)
        {
            if (treeFiles == null)
            {
                return Task.CompletedTask;
            }

            Parallel.ForEach(treeFiles, row =>
            {
                if (row.Value.IsShearStatus == null)
                {
                    row.Value.IsShearStatus = true;

                    row.Value.DoNotifyStatus();
                }
            });
            return Task.CompletedTask;
        }

        /// <summary>
        /// 清空所有文件的 剪切状态
        /// </summary>
        public Task ClearFileCopyStatus(IEnumerable<string> fileList)
        {
            if (Trees == null || !Trees.Any())
            {
                return Task.CompletedTask;
            }
            Parallel.ForEach(fileList, path =>
            {
                var row = FilePathGetTreeNode(path);
                if (row != null)
                {
                    row.Value.Value.IsShearStatus = null;
                    row.Value.Value.DoNotifyStatus();
                }
            });
            return Task.CompletedTask;
        }

        /// <summary>
        /// 确定当前节点是否存在
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public bool Any(string filePath)
        {
            if (this.Trees == null || !this.Trees.Any())
            {
                return false;
            }
            if (filePath.IndexOf('/') < 0)
            {
                return this.Trees.ContainsKey(filePath);
            }
            var list0 = this.Trees;
            string[] arr = filePath.Split(this.SplitStr, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < arr.Length; i++)
            {
                var strA = arr[i];
                if (list0.TryGetValue(strA, out var tree))
                {
                    list0 = tree.Children;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 搜索树
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public Task<int> SearchFileList(string keyword)
        {
            if (AppSetting.Instance.PvfConfig.DefaultEncoding == Models.Pvf.Enums.EncodingType.TW && this.SearchPanelOptions.ConvertTw)
            {
                if (!AppSetting.Instance.TreeSetting.TwConvertSimplified)//当未启用文件资源管理器繁体转换简体时才转换为繁体中文
                {
                    keyword = Utools.ChineseHelper.ToTraditional(keyword);
                }
            }

            ConcurrentBag<KeyValuePair<string, PvfTreeFileBase>> result = new ConcurrentBag<KeyValuePair<string, PvfTreeFileBase>>();

            if (this._Trees != null && this._Trees.Any())
            {
                Action<KeyValuePair<string, PvfTreeFileBase>> treeAction = row =>
                {
                    lock (this)
                    {
                        var file = row.Value;
                        if (SearchPanelOptions.FilePath && file.FullPath.ToLower().Contains(keyword))
                        {
                            result.Add(row);

                            return;
                        }
                        if (SearchPanelOptions.ItemName && file.ItemName != null && file.ItemName.Contains(keyword))
                        {
                            result.Add(row);

                            return;
                        }
                        if (SearchPanelOptions.Comment && file.Comment != null && file.Comment.Contains(keyword))
                        {
                            result.Add(row);

                            return;
                        }
                        if (SearchPanelOptions.ItemCode && file.ItemCodeStr != null && file.ItemCodeStr.Contains(keyword))
                        {
                            result.Add(row);

                            return;
                        }
                    }
                };

                Parallel.ForEach(this._Trees, async (item) =>
                {
                    if (item.Value.IsFile)
                    {
                        treeAction(item);
                    }
                    else
                    {
                        treeAction(item);
                        if (item.Value.HaveChildren())
                        {
                            await SearchFileListChildren(item.Value.Children, treeAction);
                        }
                    }
                });
            }
            this._SearchResultTrees.AddRange(result);
            this.ShowSearchResulTrees = true;
            this.DoNotify(nameof(Trees));

            return Task.FromResult(result.Count);
        }

        private Task SearchFileListChildren(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> trees, Action<KeyValuePair<string, PvfTreeFileBase>> treeAction)
        {
            Parallel.ForEach(trees, async (item) =>
            {
                if (item.Value.IsFile)
                {
                    treeAction(item);
                }
                else
                {
                    treeAction(item);
                    if (item.Value.HaveChildren())
                    {
                        await SearchFileListChildren(item.Value.Children, treeAction);
                    }
                }
            });
            return Task.CompletedTask;
        }
    }
}