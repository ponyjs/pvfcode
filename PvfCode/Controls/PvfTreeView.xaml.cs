using DevExpress.Xpf.Grid;
using PvfCode.ViewModels;
using System;
using System.Windows;
using static PvfCode.ViewModels.PvfTreeViewModel;
using System.Linq;
using System.Windows.Input;
using System.Collections.Generic;
using System.Windows.Controls;
using DevExpress.Xpf.Docking.Platform;

namespace PvfCode.Controls
{
    /// <summary>
    /// Interaction logic for PvfTreeView.xaml
    /// </summary>
    public partial class PvfTreeView : TreeListControl
    {
        public PvfTreeView()
        {
            InitializeComponent();
        }

        private void PvfTreeView_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
        }

        private void TreeListControl_Drop(object sender, DragEventArgs e)
        {
            try
            {
                //var arr = ((string[])e.Data.GetData(DataFormats.FileDrop));
                //PvfTreeViewModel vm = (PvfTreeViewModel)this.DataContext;
                //vm.OnEventDropFile(arr);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ShowMsg(ex.Message, true, null, true);
            }
        }

        #region 字母导航 待完善

        private void treeListView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            bool isCtrl = ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control);
            if (!isCtrl)
            {
                var focuNode = this.View.FocusedNode;
            }
        }

        /// <summary>
        /// 字母导航
        /// </summary>
        /// <param name="key">关键字</param>
        /// <param name="focusedNode">开始节点</param>
        private void LettersNavigation(string key, TreeListNode focusedNode)
        {
            //在未实现之前禁用
            return;
            var trees = GetTrees();
            if (trees == null)
            {
                return;
            }
            var focusedContent = (KeyValuePair<string, PvfTreeFileBase>)focusedNode.Content;
            //this.View.FocusedNode
            bool findStart = false;//是否找到开始
            bool findSuccess = false;//是否搜索到
            var vm = this.GetVm();
            //获取当前节点所在集合
            if (focusedContent.Value.IsFile)
            {
                //如果是文件 且没有父节点则直接搜索根目录
                if (focusedNode.ParentNode == null)
                {
                    foreach (var item in this.View.Nodes)
                    {
                        if (findStart)
                        {
                            var content = ToRow(item.Content);
                            if (content.Key[0].ToString() == key)
                            {
                                vm.GoToNode(content.Value.FullPath);
                                //var node = item;
                                //this.UnselectAll();
                                //this.View.FocusedNode = node;
                                //node.IsChecked = true;
                                //this.SelectedItem = content;
                                findSuccess = true;
                                break;
                            }
                        }

                        if (item == focusedNode)
                        {
                            findStart = true;
                        }
                    }
                    if (!findSuccess)
                    {
                        //如果没有查找到则再查找一次
                        foreach (var item in this.View.Nodes)
                        {
                            var content = ToRow(item.Content);
                            if (content.Key[0].ToString() == key)
                            {
                                vm.GoToNode(content.Value.FullPath);

                                break;
                            }
                        }
                    }
                }
                else
                {
                    //获取父节点的子路径集合

                    var nodes = focusedNode.ParentNode.Nodes;
                    var parNode = focusedNode.ParentNode;
                    var startNode = focusedNode;
                    bool end = false;
                    TreeListNode tempParNode = null;

                    bool rootFind = false;
                    bool stop = false;
                    while (!end)
                    {
                        end = FindNode(key, startNode, nodes);
                        if (parNode != null)
                        {
                            parNode = parNode.ParentNode;
                        }

                        if (parNode != null)
                        {
                            startNode = parNode.Nodes[0];
                            nodes = parNode.Nodes;
                            tempParNode = parNode;
                        }
                        else
                        {
                            if (rootFind)
                            {
                                if (stop)
                                {
                                    //不找了 退出
                                    break;
                                }
                                else
                                {
                                    nodes = this.View.Nodes;
                                    startNode = nodes[0];
                                    //再找不到就强制退出
                                    stop = true;
                                }
                            }
                            else
                            {
                                nodes = this.View.Nodes;
                                startNode = tempParNode;
                                //下一次搜索则要强制退出了
                                rootFind = true;
                            }
                        }
                    }
                }
            }
            else
            {
                //是文件夹 判断当前文件夹是否展开 如果展开了就从当前内部子节点的第一个开始搜索 如果没有搜索到则从当前节点的下一个开始

                if (focusedNode.IsExpanded)
                {
                }
                else
                {
                    //如果没有展开 从当前节点的父目录开始搜索
                }
            }
        }

        private bool FindNode(string key, TreeListNode focusedNode, IEnumerable<TreeListNode> nodes)
        {
            var vm = this.GetVm();
            bool findStart = false;
            bool findSuccess = false;
            foreach (var item in nodes)
            {
                if (findStart)
                {
                    var content = ToRow(item.Content);
                    if (content.Key[0].ToString() == key)
                    {
                        vm.GoToNode(content.Value.FullPath);
                        //var node = item;
                        //this.UnselectAll();
                        //this.View.FocusedNode = node;
                        //node.IsChecked = true;
                        //this.SelectedItem = content;
                        findSuccess = true;
                        break;
                    }
                }

                if (item == focusedNode)
                {
                    findStart = true;
                }
            }
            //if (!findSuccess)
            //{
            //    //如果没有查找到则再查找一次
            //    foreach (var item in nodes)
            //    {
            //        var content = ToRow(item.Content);
            //        if (content.Key[0].ToString() == key)
            //        {
            //            vm.GoToNode(content.Value.FullPath);

            //            break;
            //        }
            //    }
            //}
            return findSuccess;
        }

        #endregion 字母导航 待完善

        private IDictionary<string, PvfTreeFileBase> GetTrees()
        {
            var vm = (PvfTreeViewModel)this.DataContext;
            return vm.TreeGroupData.Trees;
        }

        private PvfTreeViewModel GetVm()
        {
            return (PvfTreeViewModel)this.DataContext;
        }

        /// <summary>
        /// 自定义排序
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void View_CustomColumnSort(object sender, DevExpress.Xpf.Grid.TreeList.TreeListCustomColumnSortEventArgs e)
        {
            var tree1 = (KeyValuePair<string, PvfTreeFileBase>)e.Node1.Content;
            var tree2 = (KeyValuePair<string, PvfTreeFileBase>)e.Node2.Content;
            //var fileName1 = tree1.Value.FileName;
            //var fileName2 = tree2.Value.FileName;
            //排序要求优先让文件夹在最前面 IsFile=true 文件 IsFile=false 代表文件夹
            //然后如果是文件则安文件名来排序 请帮我实现 非常感谢！
            if (tree1.Value.IsFile != tree2.Value.IsFile)
            {
                e.Result = tree1.Value.IsFile ? 1 : -1;
                e.Handled = true;
            }
        }

        private void treeListView_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            bool isCtrl = ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control);
            if (!isCtrl)
            {
                var focuNode = this.View.FocusedNode;
                LettersNavigation(e.Text, focuNode);
            }
        }

        private KeyValuePair<string, PvfTreeFileBase> ToRow(object obj)
        {
            return (KeyValuePair<string, PvfTreeFileBase>)obj;
        }
    }
}