using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using DevExpress.Xpf.Grid;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;

using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.interfaces;
using PvfCode.MVVMServices;
using PvfCode.ViewModels.TreeFolder;
using PvfCode.Views.BookMark;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Utools;

namespace PvfCode.ViewModels.BookMarkEdit
{
    public class BookMarkEditViewViewModel : ViewModelBase
    {
        public ITreeListService Service
        {
            get { return GetService<ITreeListService>(); }
        }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get; set;
        }

        /// <summary>
        /// 书签详细说明文档
        /// </summary>
        public TextDocument DetailedInstructionsDocument { get; set; }

        /// <summary>
        /// 是不是TreeList在调用
        /// </summary>
        public bool IsTreeList { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// 是否为预览模式
        /// </summary>
        public bool IsPreview { get; set; }

        private bool _IsUpdate;

        public bool IsUpdate
        {
            get
            {
                return _IsUpdate;
            }
            set
            {
                _IsUpdate = value;
                this.Group.UpdateTime = DateTime.Now;
            }
        }

        private Action CloseAction { get; set; }

        /// <summary>
        /// 此处禁止修改 即使是语言包也不可以
        /// </summary>
        private const string DefaultName = "我的书签";

        public BookMarkGroupDto Group
        {
            get { return GetProperty(() => Group); }
            set { SetProperty(() => Group, value); }
        }

        public ObservableConcurrentDictionaryEx<string, BookMarkDto> _Trees;

        public ObservableConcurrentDictionaryEx<string, BookMarkDto> Trees
        {
            get { return Group.Trees; }
            set { Group.Trees = value; }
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
            KeyValuePair<string, BookMarkDto> item = (KeyValuePair<string, BookMarkDto>)obj;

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
            KeyValuePair<string, BookMarkDto> item = (KeyValuePair<string, BookMarkDto>)obj;

            if (item.Value.IsFile || !item.Value.HaveChildren()) return null;

            return GetFolderTreeFile(item.Value.Children);
        }

        private Dictionary<string, BookMarkDto> GetFolderTreeFile(IDictionary<string, BookMarkDto> trees)
        {
            Dictionary<string, BookMarkDto> dic = new();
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

        public KeyValuePair<string, BookMarkDto>? SelectedNodeBindgBase
        {
            get { return GetProperty(() => SelectedNodeBindgBase); }
            set { SetProperty(() => SelectedNodeBindgBase, value); }
        }

        public BookMarkDto FocuRow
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

        public ObservableCollection<KeyValuePair<string, BookMarkDto>> SelectedNodesBindBase
        {
            get { return GetProperty(() => SelectedNodesBindBase); }
            set { SetProperty(() => SelectedNodesBindBase, value); }
        }

        #endregion 选中数据

        /// <summary>
        /// 构造函数
        /// </summary>
        public BookMarkEditViewViewModel(Action close, bool isTreeList, bool isPreview = false, BookMarkGroupDto previewSource = null)
        {
            DetailedInstructionsDocument = new();
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
            this.IsTreeList = isTreeList;
            this.IsPreview = isPreview;
            if (isPreview)
            {
                this.Group = previewSource;
                this.Title = AppSetting.Instance.GetIlogger()?.GetStr("BookMarkWindow_PreviewTitle");
            }
            else
            {
                if (isTreeList)
                {
                    this.Group = AppSetting.Instance.BookMarkGroup;
                    this.Title = AppSetting.Instance.GetIlogger()?.GetStr("BookMarkWindow_SelectSaveDirectoryTitle");
                }
                else
                {
                    var json = Utools.ObjectConversion.ToJson(AppSetting.Instance.BookMarkGroup);
                    this.Group = Utools.ObjectConversion.JsonToObject<BookMarkGroupDto>(json);
                    this.Title = AppSetting.Instance.GetIlogger()?.GetStr("BookMarkWindow_Title");
                }
            }

            this.CloseAction = close;
            DetailedInstructionsDocument.Text = this.Group.DetailedInstructions;

            this.SelectedNodesBindBase = new ObservableCollection<KeyValuePair<string, BookMarkDto>>();
            if (this.IsTreeList)
            {
                ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItemsInFolder);
            }
            else
            {
                ChildNodesSelector = new PVfTreeChildrenSelector(GetChildItems);
            }
        }

        public void Loaded()
        {
            var root = this.Trees.ToList().Find(it => it.Key == DefaultName);
            if (root.Value.HaveChildren())
            {
                GoToNode(root.Value.Children.ToList()[0]);
            }
        }

        /// <summary>
        /// 节点被鼠标双击
        /// </summary>
        /// <param name="nodeClickArgs"></param>
        [Command]
        public void NodeDoubleClick(NodeClickArgs nodeClickArgs)
        {
            var treeFile = ((KeyValuePair<string, BookMarkDto>)nodeClickArgs.Item).Value;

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

        /// <summary>
        /// 删除选中节点
        /// </summary>
        [Command]
        public void OnDeleteSelectedNodes()
        {
            if (!this.IsSelectedNodes)
            {
                return;
            }
            var row1 = SelectedNodesBindBase.FirstOrDefault();
            var row2 = this.Trees.FirstOrDefault();
            if (SelectedNodesBindBase.Count == 1 && row1.Value == row2.Value)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotDeleteRootDir"));
                return;
            }

            if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeleteBookmarkConfirm")) == MessageResult.Yes)
            {
                RemoveSelectedNodes();
            }
        }

        /// <summary>
        ///
        /// </summary>
        private void RemoveSelectedNodes()
        {
            foreach (var item in SelectedNodesBindBase.ToArray())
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
                        }
                    }
                }
            }
          (this.Trees as ObservableConcurrentDictionaryEx<string, BookMarkDto>).NotifyObserversOfChange();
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
                (this.Trees as ObservableConcurrentDictionaryEx<string, BookMarkDto>).NotifyObserversOfChange();
                IsUpdate = true;
            }
        }

        private int GetSortNum(IEnumerable<BookMarkDto> list)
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
                (this.Trees as ObservableConcurrentDictionaryEx<string, BookMarkDto>).NotifyObserversOfChange();
                IsUpdate = true;
            }
        }

        [Command]
        public void OnAddBookMark(bool isFile)
        {
            if (FocuRow == null)
            {
                return;
            }
            TreeListNode root = Service.ContentToNode(this.SelectedNodeBindgBase.Value);

            IDictionary<string, BookMarkDto>? sourceNode = FocuRow.Children;
            if (this.FocuRow.IsFile)
            {
                var node = (KeyValuePair<string, BookMarkDto>?)root.ParentNode.Content;
                sourceNode = node.Value.Value.Children;
            }

            string title = this.Group.CheckTitle(sourceNode, isFile ? AppSetting.Instance.GetIlogger()?.GetStr("NewBookMarkFileName") : AppSetting.Instance.GetIlogger()?.GetStr("NewBookMarkFolderName"));
            var newRow = new KeyValuePair<string, BookMarkDto>(title, new() { IsFile = isFile });
            var editView = new EditBookmarkView(newRow, true)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen
            };

            if (editView.ShowDialog().Value)
            {
                newRow = editView.Row;
                var sort = GetSortNum(sourceNode.Values);
                newRow.Value.Sort = sort;
                this.AddNode(newRow.Key, newRow.Value, sourceNode);
                IsUpdate = true;
            }
        }

        /// <summary>
        /// 编辑书签
        /// </summary>
        [Command]
        public void OnEditBookMark()
        {
            if (FocuRow == null)
            {
                return;
            }
            TreeListNode root = Service.ContentToNode(this.SelectedNodeBindgBase.Value);
            if (root.ParentNode == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotEditRootDir")); return;
            }

            IDictionary<string, BookMarkDto>? sourceNode = FocuRow.Children;
            var node = (KeyValuePair<string, BookMarkDto>?)root.ParentNode.Content;
            sourceNode = node.Value.Value.Children;

            var editView = new EditBookmarkView(SelectedNodeBindgBase.Value, false)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen
            };

            if (editView.ShowDialog().Value)
            {
                sourceNode.Remove(SelectedNodeBindgBase.Value.Key);
                (this.Trees as ObservableConcurrentDictionaryEx<string, BookMarkDto>).NotifyObserversOfChange();
                var newRow = editView.Row;
                this.AddNode(newRow.Key, newRow.Value, sourceNode);
                IsUpdate = true;
            }
        }

        /// <summary>
        /// 树列表添加书签时获取的目标源
        /// </summary>
        public IDictionary<string, BookMarkDto> TreeGetSource { get; set; }

        [Command]
        public async void OnSaveCommand()
        {
            if (this.IsTreeList)
            {
                if (FocuRow == null)
                {
                    return;
                }
                TreeListNode root = Service.ContentToNode(this.SelectedNodeBindgBase.Value);

                IDictionary<string, BookMarkDto>? sourceNode = FocuRow.Children;
                if (this.FocuRow.IsFile)
                {
                    var node = (KeyValuePair<string, BookMarkDto>?)root.ParentNode.Content;
                    sourceNode = node.Value.Value.Children;
                }
                this.TreeGetSource = sourceNode;
                this.CloseAction();
                await AppSetting.Instance.SaveSetting();
            }
            else
            {
                this.Group.DetailedInstructions = DetailedInstructionsDocument.Text;
                AppSetting.Instance.BookMarkGroup = this.Group;
                await AppSetting.Instance.SaveSetting();
                if (this.Group.IsShare && ServiceCloud.Instance.IsLogin)
                {
                    var win = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Sharing"), App.Current.MainWindow);
                    win.Show();
                    var res = new StoreListRes
                    {
                        Data = Group.Trees,
                        Description = this.Group.Instructions,
                        DetailedInstructions = Group.DetailedInstructions,
                        Title = Group.Title,
                        Type = Dot.Desktop.Enums.StoreType.书签
                    };
                    var re = await ServiceCloud.Instance.AddStoreData(res);
                    //var data = Utools.ObjectConversion.JsonToObject<BookMarkGroupDto>(Utools.ObjectConversion.ToJson(this.Group));
                    //var json = Utools.ObjectConversion.ToJson(data);
                    //var re = await ServiceCloud.Instance.AddBookMarkGroup(data);

                    if (re.IsError)
                    {
                        win.Close();
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ShareFailed") + re.Msg);
                    }
                    else
                    {
                        win.Close();
                    }
                }
                IsUpdate = false;
                this.CloseAction();
            }
        }

        #region 剪切 粘贴

        /// <summary>
        /// 粘贴按钮是否可用
        /// </summary>
        public bool PasteIsEnabled
        {
            get { return GetProperty(() => PasteIsEnabled); }
            set { SetProperty(() => PasteIsEnabled, value); }
        }

        /// <summary>
        /// 剪切
        /// </summary>
        [Command]
        public void OnCut()
        {
            PasteIsEnabled = false;
            if (!this.IsSelectedNodes)
            {
                return;
            }
            var row1 = SelectedNodesBindBase.FirstOrDefault();
            var row2 = this.Trees.FirstOrDefault();
            if (SelectedNodesBindBase.Count == 1 && row1.Value == row2.Value)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotCutRootDir"));
                return;
            }

            //先清除所有节点的剪切状态
            SetPasteStatus(this.Trees, null);
            //设定剪切效果
            foreach (var item in SelectedNodesBindBase)
            {
                item.Value.CutStatus = true;
                if (!item.Value.IsFile)
                {
                    //文件夹下所有节点都需要设定剪切效果
                    if (item.Value.HaveChildren())
                    {
                        SetPasteStatus(item.Value.Children, true); ;
                    }
                }
            }
            PasteIsEnabled = true;
        }

        private void SetPasteStatus(IDictionary<string, BookMarkDto> trees, bool? val)
        {
            foreach (var item in trees)
            {
                if (item.Value.CutStatus != val)
                {
                    item.Value.CutStatus = val;
                }
                if (!item.Value.IsFile && item.Value.HaveChildren())
                {
                    SetPasteStatus(item.Value.Children, val); ;
                }
            }
        }

        /// <summary>
        /// 粘贴
        /// </summary>
        [Command]
        public void OnPaste()
        {
            //获取待剪切的项目
            List<KeyValuePair<string, BookMarkDto>> cutItems = new List<KeyValuePair<string, BookMarkDto>>();
            GetAllCutNodes(this.Trees, cutItems);
            if (!cutItems.Any())
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoPasteNode"));
                this.PasteIsEnabled = false;
                SetPasteStatus(this.Trees, null);
                return;
            }
            //获取目标目录
            var targetNode = this.SelectedNodeBindgBase.Value;
            if (targetNode.Value.IsFile)//是书签 转到它的父目录
            {
                targetNode = this.ToRow(Service.ContentToNode(targetNode).ParentNode.Content);
            }

            foreach (var item in cutItems)
            {
                if (targetNode.Value.Children.ContainsKey(item.Key))
                {
                    SetPasteStatus(this.Trees, null);
                    //剪切失败存在重复名称
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CutFailed") + item.Key, true);
                    this.PasteIsEnabled = false;
                    return;
                }
            }
            //删除待剪切节点
            DeleteCutNodes(this.Trees);
            int sortNum = this.GetSortNum(targetNode.Value.Children.Values);
            //粘贴
            foreach (var item in cutItems)
            {
                //粘贴时要设置排序编号
                item.Value.Sort = sortNum;
                targetNode.Value.Children.Add(item);
                sortNum++;
            }

            (this.Trees as ObservableConcurrentDictionaryEx<string, BookMarkDto>).NotifyObserversOfChange();
            this.PasteIsEnabled = false;
            SetPasteStatus(this.Trees, null);
            this.GoToNode(cutItems[0]);
        }

        private void DeleteCutNodes(IDictionary<string, BookMarkDto> dic)
        {
            foreach (var item in dic.ToArray())
            {
                if (item.Value.CutStatus != null)
                {
                    dic.Remove(item.Key);
                }
                else if (!item.Value.IsFile)
                {
                    DeleteCutNodes(item.Value.Children);
                }
            }
        }

        /// <summary>
        /// 获取所有待剪切的节点
        /// </summary>
        /// <returns></returns>
        private void GetAllCutNodes(IDictionary<string, BookMarkDto> trees, List<KeyValuePair<string, BookMarkDto>> result)
        {
            foreach (var item in trees)
            {
                if (item.Value.CutStatus != null)
                {
                    result.Add(item);
                }
                else if (!item.Value.IsFile)
                {
                    //查找文件夹下是否有待剪切的
                    if (item.Value.HaveChildren())
                    {
                        GetAllCutNodes(item.Value.Children, result);
                    }
                }
            }
        }

        #endregion 剪切 粘贴

        /// <summary>
        /// 导入旧版书签
        /// </summary>
        [Command]
        public void OnImportBookMarkXml()
        {
            var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
            {
                Title = "打开书签文件",
                IsFolderPicker = false,
                Multiselect = false,
                AllowPropertyEditing = true,
                EnsurePathExists = true,
                EnsureValidNames = true,
            };

            dialog.Filters.Add(new CommonFileDialogFilter("书签文件", "*.xml"));
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                ImportBookMarkXml(dialog.FileName);
            }
        }

        private void ImportBookMarkXml(string filePath)
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(filePath);
            if (xmlDocument.DocumentElement == null) return;
            var t = xmlDocument.DocumentElement.SelectSingleNode("/root")?.ChildNodes;
            var dic = CreateBookmarkTree(t);
            this.Group.Trees = null;
            this.Group.Trees.ToList()[0].Value.Children.AddRange(dic);
            this.RaisePropertyChanged(nameof(Trees));
            var root = this.Trees.ToList().Find(it => it.Key == DefaultName);
            if (root.Value.HaveChildren())
            {
                GoToNode(root.Value.Children.ToList()[0]);
            }
        }

        private IDictionary<string, BookMarkDto> CreateBookmarkTree(IEnumerable list)
        {
            if (list == null)
            {
                return new Dictionary<string, BookMarkDto>();
            }
            Dictionary<string, BookMarkDto> dic = new Dictionary<string, BookMarkDto>();
            int sort = 0;
            foreach (XmlNode x in list)
            {
                var xe = (XmlElement)x;

                var title = xe.GetAttribute("Title");
                if (title != "-")
                {
                    if (!dic.ContainsKey(title))
                    {
                        sort++;
                        BookMarkDto book = new()
                        {
                            Sort = sort,
                        };

                        dic.Add(xe.GetAttribute("Title"), book);
                        var filePath = xe.GetAttribute("FileName");

                        if (filePath == "")//是文件夹
                        {
                            book.IsFile = false;
                            if (xe.ChildNodes != null && xe.ChildNodes.Count > 0)
                            {
                                CreateBookmarkTree(xe.ChildNodes, book.Children);
                            }
                        }
                        else
                        {
                            book.IsFile = true;
                            book.FilePath = filePath;
                        }
                    }
                }
            }
            return dic;
        }

        private void CreateBookmarkTree(IEnumerable list, IDictionary<string, BookMarkDto> dic)
        {
            int sort = 0;
            foreach (XmlNode x in list)
            {
                var xe = (XmlElement)x;

                var title = xe.GetAttribute("Title");
                if (title != "-")
                {
                    if (!dic.ContainsKey(title))
                    {
                        sort++;
                        BookMarkDto book = new()
                        {
                            Sort = sort
                        };

                        dic.Add(xe.GetAttribute("Title"), book);
                        var filePath = xe.GetAttribute("FileName");

                        if (filePath == "")//是文件夹
                        {
                            book.IsFile = false;
                            if (xe.ChildNodes != null && xe.ChildNodes.Count > 0)
                            {
                                CreateBookmarkTree(xe.ChildNodes, book.Children);
                            }
                        }
                        else
                        {
                            book.IsFile = true;
                            book.FilePath = filePath;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 添加：书签/目录
        /// </summary>
        /// <param name="title">名称</param>
        /// <param name="source">要添加的节点</param>
        public void AddNode(string title, BookMarkDto bookMarkData, IDictionary<string, BookMarkDto>? source)
        {
            //title = this.Group.CheckTitle(source, title);
            //source.AddTry(title, bookMarkData);
            //var newNode = source.First(it => it.Key == title);

            var newNode = this.Group.AddNode(title, bookMarkData, source);
            RefNewNode(newNode);
        }

        /// <summary>
        /// 刷新新的节点
        /// </summary>
        private async void RefNewNode(KeyValuePair<string, BookMarkDto> newNode)
        {
            (this.Trees as ObservableConcurrentDictionaryEx<string, BookMarkDto>).NotifyObserversOfChange();

            await Task.Delay(10);

            GoToNode(newNode);
        }

        /// <summary>
        /// 定位指定节点
        /// </summary>
        /// <param name="row"></param>
        public void GoToNode(KeyValuePair<string, BookMarkDto>? row)
        {
            if (row == null) return;
            var node = Service.ContentToNode(row);
            if (node == null) return;
            App.Current.Dispatcher.BeginInvoke(new Action(async () =>
            {
                if (node == null)
                {
                    ExpandedNode(row.Value);
                }
                //注 所没有展开子节点则无法给予焦点 所以需要先展开
                Service.UnselectAll();
                this.SelectedNodeBindgBase = row;
                this.SelectedNodesBindBase?.Clear();
                this.SelectedNodesBindBase.Add(row.Value);
            }));
        }

        /// <summary>
        /// 展开指定节点
        /// </summary>
        /// <param name="filePath"></param>
        private void ExpandedNode(KeyValuePair<string, BookMarkDto> bookmarkNode)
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

        private KeyValuePair<string, BookMarkDto> ToRow(object obj)
        {
            return (KeyValuePair<string, BookMarkDto>)obj;
        }
    }
}