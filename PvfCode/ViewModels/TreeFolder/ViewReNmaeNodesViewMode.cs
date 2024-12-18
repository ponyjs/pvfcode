using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.Xpf;
using DevExpress.Xpf.Bars;

using DevExpress.Xpf.Core.Native;
using DevExpress.Xpf.Editors.Helpers;
using DevExpress.Xpf.Grid;
using PvfCode.Dot;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using Utools;
using WinCopies.Util;

namespace PvfCode.ViewModels.TreeFolder
{
    public class ViewReNmaeNodesViewMode : ViewModelBase
    {
        public bool IsLoaded
        {
            get { return GetProperty(() => IsLoaded); }
            set { SetProperty(() => IsLoaded, value); }
        }

        public PVfTreeChildrenSelector ChildNodesSelector
        {
            get; set;
        }

        public ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> Trees
        {
            get
            {
                return GetProperty(() => Trees);
            }
            set { SetProperty(() => Trees, value);}
        }

        public KeyValuePair<string, PvfTreeFileBase>? CurrentItem
        {
            get { return GetProperty(() => CurrentItem); }
            set { SetProperty(() => CurrentItem, value); }
        }

        public KeyValuePair<string, PvfTreeFileBase>? FocusedRow
        {
            get { return GetProperty(() => FocusedRow); }
            set { SetProperty(() => FocusedRow, value); }
        }
        /// <summary>
        /// 重命名应用于lst文件
        /// </summary>
        public bool ReNameApplyTolstFile
        {
            get { return GetProperty(() => ReNameApplyTolstFile); }
            set { SetProperty(() => ReNameApplyTolstFile, value); }
        }
        public ObservableCollection<KeyValuePair<string, PvfTreeFileBase>> SelectedItems { get; set; }
        private PooledList<string> OlFileList = new PooledList<string>();
        private readonly char[] SplitStr = new[] { '\\', '/' };

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        public ViewReNmaeNodesViewMode(PooledList<string> fileList)
        {
            SelectedItems = new ObservableCollection<KeyValuePair<string, PvfTreeFileBase>>();

         
            OlFileList = fileList;
            ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItems);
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

        [Command]
        public async void Loaded(TreeListControl tree)
        {
            Trees = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();
            //return;
            IsLoaded = true;
            await Task.Run(CreateTreeTaskAsync);
            Trees.NotifyObserversOfChange();
            IsLoaded = false;
            this.OlFileList.Dispose();
            tree.Dispatcher.BeginInvoke(() =>
            {

                tree.View.ExpandAllNodes();
            });
        }

        [Command]
        public void NodeDoubleClick(NodeClickArgs nodeClickArgs)
        {
            //try
            //{
            var row = (KeyValuePair<string, PvfTreeFileBase>)nodeClickArgs.Item;
            var treeFile = (row).Value;

            if (treeFile.IsFile)
            {
                return;
                AppCore.ViewModelBase.RootDocument.AddDocument(row.Value.FullPath, true);
            }
            //else
            //{
            //    var node = ContentToNode(nodeClickArgs.Item);
            //    if (node != null)
            //    {
            //        node.IsExpanded = !node.IsExpanded;
            //    }
            //}
        }

        [Command]
        public void OnDeleteSelectedNodes(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> items)
        {
            if (items == null)
            {
                return;
            }
            var r = this.SelectedItems;
            DeleteTreeNodes(items);
        }

        //保存
        [Command]
        public async void OnSave(Window win)
        {
            this.IsLoaded = true;
            var result = await Task.Run(SaveTask);
            if (result.IsError)
            {
                this.IsLoaded = false;
                AppCore.ShowMsg(result.Msg, true);
                return;
            }
            else
            {
                if (result.Data != null && result.Data.Any())
                {
                    await AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(result.Data));
                    var path = this.CurrentItem != null && ((PvfTreeFileRename)this.CurrentItem.Value.Value).Changed ? ((PvfTreeFileRename)this.CurrentItem.Value.Value).GetNewFullPath() : result.Data.FirstOrDefault();
                    AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(path);
                }
                this.IsLoaded = false;
            }
            win.Close();
        }

        private Task<ResultData<IEnumerable<string>>> SaveTask()
        {
            ResultData<IEnumerable<string>> re = new();
            //首先挑选出被修改过的文件集合
            var dic = GetChangedNodes();
            if (dic.Count == 0) return Task.FromResult(re);
            //检查被修改过的文件是否重复
            foreach (var item in dic)
            {
                if (Pvf.FileAny(item.Value.GetNewFullPath()))
                {
                    re.Msg =string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNameDuplicate"),item.Key) ;

                    return Task.FromResult(re);
                }
            }
            //通过检查 进行重命名
            //重命名前从文件资源管理器删除这些节点
            var treeView = AppCore.ViewModelBase.PvfFileTreeViewModel;
            treeView.TreeGroupData.DeleteTreeNode(dic.Keys);

            //进行重命名
            foreach (var item in dic)
            {
                Pvf.RenameFile(item.Value.FullPath, item.Value.GetNewFullPath());
                //if (ReNameApplyTolstFile)
                //{



                //}
            }

            //为重命名后的文件创建新的节点
            re.Data = dic.Values.Select(it => it.GetNewFullPath());
            return Task.FromResult(re);
        }

        /// <summary>
        /// 获取更改过的文件
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, PvfTreeFileRename> GetChangedNodes()
        {
            Dictionary<string, PvfTreeFileRename> result = new();
            foreach (var item in this.Trees)
            {
                if (item.Value.IsFile)
                {
                    var tree = (PvfTreeFileRename)item.Value;
                    if (tree.Changed)
                    {
                        if (!result.ContainsKey(tree.FullPath))
                        {
                            result.Add(tree.FullPath, tree);
                        }
                    }
                }
                else
                {
                    var list = GetChildrenChangedFiles(item.Value.Children);
                    if (list.Count > 0)
                    {
                        foreach (var row in list)
                        {
                            if (!result.ContainsKey(row.Key))
                            {
                                result.Add(row.Key, row.Value);
                            }
                        }
                    }
                }
            }
            return result;
        }

        private Dictionary<string, PvfTreeFileRename> GetChildrenChangedFiles(IEnumerable<KeyValuePair<string, PvfTreeFileBase>> trees)
        {
            Dictionary<string, PvfTreeFileRename> result = new();
            foreach (var item in trees)
            {
                if (item.Value.IsFile)
                {
                    var tree = (PvfTreeFileRename)item.Value;
                    if (tree.Changed)
                    {
                        if (!result.ContainsKey(tree.FullPath))
                        {
                            result.Add(tree.FullPath, tree);
                        }
                    }
                }
                else
                {
                    var list = GetChildrenChangedFiles(item.Value.Children);
                    if (list.Count > 0)
                    {
                        foreach (var row in list)
                        {
                            if (!result.ContainsKey(row.Key))
                            {
                                result.Add(row.Key, row.Value);
                            }
                        }
                    }
                }
            }
            return result;
        }

        //向下递增
        [Command]
        public void OnIncreasingDownward(KeyValuePair<string, PvfTreeFileBase>? row)
        {
            if (row == null)
            {
                return;
            }
            var tree = (PvfTreeFileRename)row.Value.Value;
            string newFileName = System.IO.Path.GetFileNameWithoutExtension(tree.NewFileName);
            long nameLong;
            string nextNodeName = "";
            if (!long.TryParse(newFileName, out nameLong))
            {
                StringBuilder str = new StringBuilder();
                foreach (var item in newFileName)
                {
                    if (int.TryParse(item.ToString(), out var val))
                    {
                        str.Append(val.ToString());
                    }
                    else
                    {
                        str.Clear();
                    }
                }
                if (str.Length > 0)
                {
                    if (!long.TryParse(str.ToString(), out nameLong))
                    {
                        nameLong = 1;
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ValueTooBig"));
                        return;
                    }
                    else
                    {
                        nextNodeName = $"{newFileName.Substring(0, newFileName.Length - str.Length)}{nameLong += 1}";
                    }
                }
            }
            else
            {
                nextNodeName = (nameLong += 1).ToString();
            }
            var nextNode = GetNextNode(tree.FullPath);

            if (nextNode == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_End"), true);
                return;
            }
            else
            {
                if (!nextNode.Value.Value.IsFile)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NotSupportFolder"), true);
                    return;
                }
                ((PvfTreeFileRename)nextNode.Value.Value).NewFileName = nextNodeName + System.IO.Path.GetExtension(nextNode.Value.Value.FileName);
                CurrentItem = nextNode;
                FocusedRow = nextNode;
            }
        }

        //向上递增
        [Command]
        public void OnIncreasingUpward(KeyValuePair<string, PvfTreeFileBase>? row)
        {
            if (row == null)
            {
                return;
            }
            var tree = (PvfTreeFileRename)row.Value.Value;
            string newFileName = System.IO.Path.GetFileNameWithoutExtension(tree.NewFileName);
            long nameLong;
            string nextNodeName = "";
            if (!long.TryParse(newFileName, out nameLong))
            {
                StringBuilder str = new StringBuilder();
                foreach (var item in newFileName)
                {
                    if (int.TryParse(item.ToString(), out var val))
                    {
                        str.Append(val.ToString());
                    }
                    else
                    {
                        str.Clear();
                    }
                }
                if (str.Length > 0)
                {
                    if (!long.TryParse(str.ToString(), out nameLong))
                    {
                        nameLong = 1;
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ValueTooBig"));
                        return;
                    }
                    else
                    {
                        nextNodeName = $"{newFileName.Substring(0, newFileName.Length - str.Length)}{nameLong -= 1}";
                    }
                }
            }
            else
            {
                nextNodeName = (nameLong -= 1).ToString();
            }
            var nextNode = GetPreviousNode(tree.FullPath);

            if (nextNode == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_End"), true);
                return;
            }
            else
            {
                if (!nextNode.Value.Value.IsFile)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NotSupportFolder"), true);
                    return;
                }
                ((PvfTreeFileRename)nextNode.Value.Value).NewFileName = nextNodeName + System.IO.Path.GetExtension(nextNode.Value.Value.FileName);
                CurrentItem = nextNode;
                FocusedRow = nextNode;
            }
        }

        //
        //取消保存
        [Command]
        public void OnCancel(Window win)
        {
            Clear();
            win.Close();
        }

        private void Clear()
        {
            Trees.Dispose();
            Trees = null;
        }

        private Task CreateTreeTaskAsync()
        {
            if (!OlFileList.Any())
            {
                return Task.CompletedTask;
            }
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 1,
            };
            if (OlFileList.Count() >= 100)
            {
                options.MaxDegreeOfParallelism = 100;
            }
            else
            {
                options.MaxDegreeOfParallelism = 1;
            }
            var chrArray = SplitStr;

            Parallel.ForEach(OlFileList, options, (fullPath, ct) =>
            {
                var list0 = Trees;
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
                            var treeFile = new PvfTreeFileRename(this.Pvf, nowFileName.ToString(), fileName, level == nowCount, level);

                            list0.AddTry(fileName, treeFile);
                            list0 = treeFile.Children;
                        }
                    }
                    level++;
                }
            });

            return Task.CompletedTask;
        }

        /// <summary>
        /// 获取下一个节点
        /// </summary>
        /// <param name="fullPath"></param>
        /// <returns></returns>
        private KeyValuePair<string, PvfTreeFileBase>? GetNextNode(string fullPath)
        {
            var list0 = Trees;
            var strArr = fullPath.Split(this.SplitStr);
            for (int i = 0; i < strArr.Length - 1; i++)
            {
                if (list0.TryGetValue(strArr[i], out var val))
                {
                    list0 = val.Children;
                }
            }
            string currentName = strArr[strArr.Length - 1];
            var items = list0.OrderBy(it => it.Key).OrderBy(it => it.Value.IsFile).ToList();
            var index = items.IndexOf(it => it.Key == currentName);
            if (index == -1)
            {
                return null;
            }
            if (index < items.Count - 1)
            {
                return items[index + 1];
            }
            return null;
        }

        /// <summary>
        /// 获取上一个节点
        /// </summary>
        /// <param name="fullPath"></param>
        /// <returns></returns>
        private KeyValuePair<string, PvfTreeFileBase>? GetPreviousNode(string fullPath)
        {
            var list0 = Trees;
            var strArr = fullPath.Split(this.SplitStr);
            for (int i = 0; i < strArr.Length - 1; i++)
            {
                if (list0.TryGetValue(strArr[i], out var val))
                {
                    list0 = val.Children;
                }
            }
            string currentName = strArr[strArr.Length - 1];
            var items = list0.OrderBy(it => it.Key).OrderBy(it => it.Value.IsFile).ToList();
            var index = items.IndexOf(it => it.Key == currentName);
            if (index == -1)
            {
                return null;
            }
            if (index - 1 < 0 || index > items.Count - 1)
            {
                return null;
            }
            return items[index - 1];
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
            if (this.Trees != null && this.Trees.Any())
            {
                act.Invoke(Trees);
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

            act.Invoke(this.Trees);

            this.Trees.NotifyObserversOfChange();
        }
    }

    public class TreeListReNmaeCellTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Folder { get; set; }
        public DataTemplate File { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var data = (DevExpress.Xpf.Grid.EditGridCellData)item;
            KeyValuePair<string, PvfTreeFileBase> row = (KeyValuePair<string, PvfTreeFileBase>)data.Row;
            return row.Value.IsFile ? File : Folder;
        }
    }
}