using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using DevExpress.Xpf.Grid;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.Macro;
using PvfCode.MVVMServices;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Utools;

namespace PvfCode.Views.Macro
{
    /// <summary>
    /// 宏管理器 ViewModel
    /// </summary>
    public class WindowMacroToolViewModel : ViewModelBase, System.IDisposable
    {
        public ITreeListService Service
        {
            get
            {
                return GetService<ITreeListService>();
            }
        }

        public string Title { get; set; }

        public bool IsUpdate { get; set; }

        /// <summary>
        /// 是不是TreeList在调用
        /// </summary>
        public bool IsTreeList { get; set; }

        private readonly Action Close;

        public MacroGroup Group { get; set; }

        public ObservableConcurrentDictionaryEx<string, MacroData> Trees
        {
            get { return Group.Trees; }
            set { Group.Trees = value; }
        }

        public Window Win;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="close"></param>
        /// <param name="isTreeList"></param>
        /// <param name="macroType">选择保存路径时的类型</param>
        public WindowMacroToolViewModel(Action close, bool isTreeList, MacroType? macroType = null)
        {
            this.IsTreeList = isTreeList;
            this.Close = close;

            this.SelectedNodesBindBase = new ObservableCollection<KeyValuePair<string, MacroData>>();
            var json = Utools.ObjectConversion.ToJson(AppSetting.Instance.MacroGroup);
            this.Group = Utools.ObjectConversion.JsonToObject<MacroGroup>(json);
            if (this.IsTreeList)
            {
                ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItemsInFolder);
                this.Title = AppSetting.Instance.GetIlogger().GetStr("mess_SelectMacroSavePath");
                foreach (var item in Group.Trees.ToArray())
                {
                    if (item.Key != macroType.ToString())
                    {
                        Group.Trees.Remove(item.Key);
                    }
                }
            }
            else
            {
                ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItems);
                this.Title = AppSetting.Instance.GetIlogger().GetStr("WindowMacroTool_Title");
            }
        }

        #region 子节点获取器

        private PVfTreeChildrenSelector _ChildNodesSelector;

        public PVfTreeChildrenSelector ChildNodesSelector
        {
            get { return _ChildNodesSelector; }
            set { _ChildNodesSelector = value; this.RaisePropertyChanged(nameof(ChildNodesSelector)); }
        }

        private IEnumerable GetChildItems(object obj)
        {
            if (obj == null) return null;
            KeyValuePair<string, MacroData> item = (KeyValuePair<string, MacroData>)obj;

            if (item.Value.IsFile || !item.Value.HaveChildren()) return null;
            //item.Value.Children.Not();

            return item.Value.Children;
        }

        /// <summary>
        /// 获取是文件夹的子节点
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private IEnumerable GetChildItemsInFolder(object obj)
        {
            if (obj == null) return null;
            KeyValuePair<string, MacroData> item = (KeyValuePair<string, MacroData>)obj;

            if (item.Value.IsFile || !item.Value.HaveChildren()) return null;

            return GetFolderTreeFile(item.Value.Children);
        }

        private Dictionary<string, MacroData> GetFolderTreeFile(IDictionary<string, MacroData> trees)
        {
            Dictionary<string, MacroData> dic = new();
            foreach (var item in trees)
            {
                if (!item.Value.IsFile)
                {
                    dic.Add(item.Key, item.Value);
                }
            }
            return dic;
        }

        #endregion 子节点获取器

        #region 选中数据

        public KeyValuePair<string, MacroData>? SelectedNodeBindgBase
        {
            get { return GetProperty(() => SelectedNodeBindgBase); }
            set { SetProperty(() => SelectedNodeBindgBase, value); }
        }

        public MacroData FocuRow
        {
            get
            {
                return SelectedNodeBindgBase == null ? null : SelectedNodeBindgBase.Value.Value;
            }
        }

        /// <summary>
        /// 多选是否有
        /// </summary>
        public bool IsSelectedNodes
        {
            get { return SelectedNodesBindBase != null && SelectedNodesBindBase.Count > 0; }
        }

        public ObservableCollection<KeyValuePair<string, MacroData>> SelectedNodesBindBase
        {
            get { return GetProperty(() => SelectedNodesBindBase); }
            set { SetProperty(() => SelectedNodesBindBase, value); }
        }

        #endregion 选中数据

        /// <summary>
        /// 节点被鼠标双击
        /// </summary>
        /// <param name="nodeClickArgs"></param>
        [Command]
        public void NodeDoubleClick(NodeClickArgs nodeClickArgs)
        {
            var treeFile = ((KeyValuePair<string, MacroData>)nodeClickArgs.Item).Value;

            if (treeFile.IsFile)
            {
            }
            else
            {
                var node = Service.ContentToNode(nodeClickArgs.Item);
                if (node != null)
                {
                    node.IsExpanded = !node.IsExpanded;
                }
            }
        }

        [Command]
        public void OnAdd()
        {
            var row = this.FocuRow;
            if (row == null)
            {
                return;
            }
            TreeListNode root = Service.ContentToNode(this.SelectedNodeBindgBase.Value);

            ObservableConcurrentDictionaryEx<string, MacroData>? sourceNode = FocuRow.Children;
            if (this.FocuRow.IsFile)
            {
                var node = (KeyValuePair<string, MacroData>?)root.ParentNode.Content;
                sourceNode = node.Value.Value.Children;
            }

            string title = this.Group.CheckTitle(sourceNode, AppSetting.Instance.GetIlogger()?.GetStr("WindowMacroTool_DefaultDirectoryName"));
            WindowEditMarcoName win = new WindowEditMarcoName(AppSetting.Instance.GetIlogger()?.GetStr("WindowMacroTool_Button_NewDirectory"), title)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            if (win.ShowDialog().Value)
            {
                var dirName = win.Input.Value;
                var newData = new MacroData() { Sort = GetSortNum(sourceNode.Values), IsFile = false };
                var newNode = this.Group.AddNode(dirName, newData, sourceNode);
                IsUpdate = true;
                RefNewNode(newNode);
            }
        }

        public async Task Add(string title, MacroData newData)
        {
            var row = this.FocuRow;
            if (row == null)
            {
                return;
            }
            TreeListNode root = Service.ContentToNode(this.SelectedNodeBindgBase.Value);

            ObservableConcurrentDictionaryEx<string, MacroData>? sourceNode = FocuRow.Children;
            if (this.FocuRow.IsFile)
            {
                var node = (KeyValuePair<string, MacroData>?)root.ParentNode.Content;
                sourceNode = node.Value.Value.Children;
            }
            newData.Sort = GetSortNum(sourceNode.Values);
            newData.IsFile = true;
            this.Group.AddNode(title, newData, sourceNode);
            var nowKey = this.Trees.ToList()[0].Key;
            foreach (var item in AppSetting.Instance.MacroGroup.Trees.ToArray())
            {
                if (item.Key == nowKey)
                {
                    AppSetting.Instance.MacroGroup.Trees.Remove(nowKey);
                    AppSetting.Instance.MacroGroup.Trees.AddTry(nowKey, this.Trees[nowKey]);
                    await AppSetting.Instance.SaveSetting();
                    break;
                }
            }
        }

        [Command]
        public void OnEdit()
        {
            var row = this.FocuRow;
            if (row == null)
            {
                return;
            }
            if (row.IsRoot)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_RootFolderCannotEdit")); return;
            }
            TreeListNode root = Service.ContentToNode(this.SelectedNodeBindgBase.Value).ParentNode;

            ObservableConcurrentDictionaryEx<string, MacroData>? sourceNode = ((KeyValuePair<string, MacroData>?)root.Content).Value.Value.Children;

            WindowEditMarcoName win = new WindowEditMarcoName(AppSetting.Instance.GetIlogger()?.GetStr("WindowMacroTool_EditName"), SelectedNodeBindgBase.Value.Key)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            if (win.ShowDialog().Value)
            {
                var dirName = win.Input.Value;
                var olRow = row;
                if (sourceNode.ContainsKey(SelectedNodeBindgBase.Value.Key))
                {
                    sourceNode.Remove(SelectedNodeBindgBase.Value.Key);
                }
                var newNode = this.Group.AddNode(dirName, olRow, sourceNode);
                IsUpdate = true;
                RefNewNode(newNode);
            }
        }

        [Command]
        public void OnDelete()
        {
            if (!this.IsSelectedNodes)
            {
                return;
            }
            if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_ConfirmDeleteSelectedNode")) == MessageResult.Yes)
            {
                RemoveSelectedNodes();
            }
        }

        /// <summary>
        ///
        /// </summary>
        private void RemoveSelectedNodes()
        {
            bool containRoot = false;
            foreach (var item in SelectedNodesBindBase.ToArray())
            {
                if (item.Value.IsRoot)
                {
                    containRoot = true;
                }
                else
                {
                    var node = Service.ContentToNode(item);
                    if (node != null)
                    {
                        var pa = node.ParentNode;
                        if (pa != null)
                        {
                            var source = this.ToRow(pa.Content);
                            if (source.Value.Children.ContainsKey(item.Key))
                            {
                                source.Value.Children.Remove(item.Key);
                                IsUpdate = true;
                            }
                        }
                    }
                }
            }
            this.Trees.NotifyObserversOfChange();
            if (containRoot)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_RootFolderCannotDelete"));
            }
        }

        /// <summary>
        /// 向上移动
        /// </summary>

        [Command]
        public void OnUp()
        {
            var row = this.FocuRow;
            if (row != null)
            {
                var nowNode = Service.ContentToNode(SelectedNodeBindgBase.Value);

                var rootTreeNode = nowNode.ParentNode;
                if (rootTreeNode == null)
                {
                    return;
                }
                var index = rootTreeNode.Nodes.IndexOf(nowNode);
                if (index == 0)
                {
                    return;
                }
                var olUp = this.ToRow(rootTreeNode.Nodes[index - 1].Content);
                var olSort = olUp.Value.Sort;
                var nowSort = row.Sort;

                row.Sort = olSort;
                olUp.Value.Sort = nowSort;
                this.Trees.NotifyObserversOfChange();
                IsUpdate = true;
            }
        }

        private int GetSortNum(IEnumerable<MacroData> list)
        {
            if (!list.Any())
            {
                return 0;
            }
            return list.Max(it => it.Sort) + 1;
        }

        /// <summary>
        /// 向下移动
        /// </summary>
        [Command]
        public void OnDown()
        {
            var row = this.FocuRow;
            if (row != null)
            {
                var nowNode = Service.ContentToNode(SelectedNodeBindgBase.Value);

                var rootTreeNode = nowNode.ParentNode;
                if (rootTreeNode == null)
                {
                    return;
                }
                var index = rootTreeNode.Nodes.IndexOf(nowNode);
                if (index == rootTreeNode.Nodes.Count - 1)
                {
                    //已经是最后一个
                    return;
                }

                var olUp = this.ToRow(rootTreeNode.Nodes[index + 1].Content);
                var olSort = olUp.Value.Sort;
                var nowSort = row.Sort;

                row.Sort = olSort;
                olUp.Value.Sort = nowSort;
                this.Trees.NotifyObserversOfChange();
                IsUpdate = true;
            }
        }

        public bool IsSelect { get; set; }

        public bool SaveLoading
        {
            get
            {
                return GetProperty(() => SaveLoading);
            }
            set
            {
                SetProperty(() => SaveLoading, value);
            }
        }

        [Command]
        public async void OnSave()
        {
            IsUpdate = false;
            if (this.IsTreeList)
            {
                if (!this.IsSelectedNodes)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectPath")); return;
                }
                IsSelect = true;
                this.Close();
            }
            else
            {
                SaveLoading = true;
                var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Saving"), this.Win);
                loading.Show();
                AppSetting.Instance.MacroGroup = this.Group;
                await AppSetting.Instance.SaveSetting();
                loading.Close();
                SaveLoading = false;

                this.Close();
            }
        }

        /// <summary>
        /// 共享该宏
        /// </summary>
        /// <param name="val"></param>
        [Command]
        public async void OnUpload(KeyValuePair<string, MacroData> val)
        {
            await AppCore.SaveMacroData(val.Value, val.Key, this.Win, true, true);
        }

        [Command]
        public void OnCancel()
        {
            this.Close();
        }

        /// <summary>
        /// 刷新新的节点
        /// </summary>
        private async void RefNewNode(KeyValuePair<string, MacroData> newNode)
        {
            this.Trees.NotifyObserversOfChange();

            await Task.Delay(20);

            GoToNode(newNode);
        }

        /// <summary>
        /// 定位指定节点
        /// </summary>
        /// <param name="row"></param>
        public void GoToNode(KeyValuePair<string, MacroData>? row)
        {
            if (row == null) return;
            var node = Service.ContentToNode(row);
            if (node == null) return;
            App.Current.Dispatcher.BeginInvoke(new Action(() =>
           {
               if (node == null)
               {
                   ExpandedNode(row.Value);
               }
               Service.UnselectAll();
               //注 所没有展开子节点则无法给予焦点 所以需要先展开
               this.SelectedNodeBindgBase = row;
               this.SelectedNodesBindBase?.Clear();
               this.SelectedNodesBindBase.Add(row.Value);
           }));
        }

        /// <summary>
        /// 展开指定节点
        /// </summary>
        /// <param name="filePath"></param>
        private void ExpandedNode(KeyValuePair<string, MacroData> bookmarkNode)
        {
            var treeListNode = Service.ContentToNode(bookmarkNode);

            List<TreeListNode> nodes = new();
            nodes.Add(treeListNode);
            var pa = treeListNode;
            while (pa.ParentNode != null)
            {
                nodes.Add(pa.ParentNode);
                pa = pa.ParentNode;
            }

            nodes.Reverse();
            foreach (var item in nodes)
            {
                if (item != null)
                {
                    item.IsExpanded = true;
                    //node.IsChecked = true;
                }
            }
        }

        private KeyValuePair<string, MacroData> ToRow(object obj)
        {
            return (KeyValuePair<string, MacroData>)obj;
        }

        public string SelectNodeToPath()
        {
            var row = this.SelectedNodeBindgBase.Value;
            var node = Service.ContentToNode(row);
            var pa = node.ParentNode;

            List<string> paths = new List<string> { row.Key };
            while (pa != null)
            {
                paths.Add(ToRow(pa.Content).Key);
                pa = pa.ParentNode;
            }
            paths.Reverse();

            return string.Join("/", paths);
        }

        public void Dispose()
        {
            this.Win = null;
        }
    }
}