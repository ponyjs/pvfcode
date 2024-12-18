using Collections.Pooled;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.Xpf;
using PvfCode.Views.SearchPvf.SearchName;
using PvfCodeViewModels.SearchPvf.SearchName;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace PvfCode.ViewModels.SearchPvf.SearchName
{
    /// <summary>
    /// 名称搜索器 ViewModel
    /// </summary>
    public class SearchNameViewModel<TItem> : SearchNameViewModelBase<TItem> where TItem : ItemNameSearchResultBase, new()
    {
        /// <summary>
        /// 显示容器UI
        /// </summary>
        public bool ShowGroupPanel { get; set; }

        /// <summary>
        /// 是否显示选择确认UI
        /// </summary>
        public bool ShowSelectYesOrCancelPanel { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public SearchNameViewModelType Type { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// 右侧容器集合
        /// </summary>
        public ConcurrentObservableCollection<TItem> GroupItems
        {
            get { return GetProperty(() => GroupItems); }
            set { SetProperty(() => GroupItems, value); }
        }

        public TItem GroupSelectedItem
        {
            get { return GetProperty(() => GroupSelectedItem); }
            set { SetProperty(() => GroupSelectedItem, value); }
        }

        public int GroupItemsCount
        {
            get
            {
                return GroupItems.Count;
            }
        }

        public TItem GroupSelectedItem2
        {
            get { return GetProperty(() => GroupSelectedItem2); }
            set { SetProperty(() => GroupSelectedItem2, value); }
        }

        public List<TItem> GroupSelectedItems { get; set; }

        /// <summary>
        /// 添加到容器时检查重复
        /// </summary>
        public bool AddGroupCheckRepeat
        {
            get { return GetProperty(() => AddGroupCheckRepeat); }
            set { SetProperty(() => AddGroupCheckRepeat, value); }
        }

        public SearchNameViewModel()
        {
            ShowGroupPanel = true;
            GroupSelectedItems = new List<TItem>();
            GroupItems = new();

            this.Title = AppSetting.Instance.GetIlogger().GetStr("mainWin_bar_Main_subItem_Search_NameSearcher");
            Type = SearchNameViewModelType.ItemNameSearchTool;
        }

        /// <summary>
        /// 代码选择器 构造函数
        /// </summary>
        /// <param name="type"></param>
        /// <param name="title"></param>
        /// <param name="sourcefileList"></param>
        public SearchNameViewModel(string title, bool showGroupPanel, IEnumerable<string>? pathNames = null, bool initItems = false)
        {
            this.ShowGroupPanel = showGroupPanel;
            ShowSelectYesOrCancelPanel = true;
            Type = SearchNameViewModelType.ItemCodeSelectTool;
            Title = title;
            if (pathNames != null)
            {
                this.InitLstName(pathNames, initItems);
            }
        }

        /// <summary>
        /// 添加到右侧容器
        /// </summary>
        [Command]
        public virtual void OnAddRightGroup()
        {
            if (this.SelectedItems.Count > 0)
            {
                if (this.AddGroupCheckRepeat)
                {
                    List<TItem> items = new();
                    var has = GroupItems.Select(it => it.FilePath).ToHashSet();
                    foreach (var item in SelectedItems)
                    {
                        if (!has.Contains(item.FilePath))
                        {
                            items.Add(item);
                        }
                    }
                    this.GroupItems.AddRange(items);
                }
                else
                {
                    this.GroupItems.AddRange(this.SelectedItems);
                }
                UpdateGroupItemsCount();
            }
        }

        /// <summary>
        ///
        /// </summary>
        [Command]
        public void OnGroupDeleteSelectedItems()
        {
            if (this.GroupSelectedItems.Count > 0)
            {
                this.GroupItems.RemoveRange(this.GroupSelectedItems.ToArray());
                UpdateGroupItemsCount();
            }
        }

        //行被双击 打开文件
        [Command]
        public void RowDoubleClickGroupItem(RowClickArgs e)
        {
            if (e.Item != null && AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                var row = (ItemNameSearchResultBase)e.Item;

                if (row != null)
                {
                    AppCore.ViewModelBase.RootDocument.AddDocument(row.FilePath, true);
                }
            }
        }

        [Command]
        public void SelectedItemsAddFileListSearchResultPanel()
        {
            if (GroupSelectedItems != null)
            {
                var fileList = GroupSelectedItems.Select(it => it.FilePath);
                string key = AppSetting.Instance.GetIlogger()?.GetStr("Title_NewNameSearch");
                if (AppCore.ViewModelBase.SearchResultViewModel.SearchReusltData.ContainsKey(key))

                {
                    AppCore.ViewModelBase.SearchResultViewModel.SearchReusltData.Remove(key);
                }

                AppCore.ViewModelBase.SearchResultViewModel.AddSearchResult(fileList.ToPooledList(), key);
            }
        }

        /// <summary>
        /// 去除重复
        /// </summary>
        [Command]
        public virtual void OnRemoveDuplicate()
        {
            var files = this.GroupItems.Select(it => it.FilePath);
            if (files != null && files.Any())
            {
                List<TItem> items = new();

                foreach (var item in files.ToHashSet())
                {
                    items.Add(new TItem() { FilePath = item });
                }
                this.GroupItems.Clear();
                this.GroupItems.AddRange(items);
                UpdateGroupItemsCount();
            }
        }

        /// <summary>
        /// 去除空代码
        /// </summary>
        [Command]
        public void OnRemoveItemCodeIsNull()
        {
            var list = GroupItems.ToArray();
            this.GroupItems.Clear();
            List<TItem> items = new();
            foreach (var item in list)
            {
                if (item.ItemCode != null)
                {
                    items.Add(item);
                }
            }
            this.GroupItems.AddRange(items);

            UpdateGroupItemsCount();
        }

        [Command]
        public void OnCopyGroupSelectedItemName()
        {
            if (this.GroupSelectedItems.Count > 0)
            {
                StringBuilder bui = new StringBuilder();
                foreach (var item in GroupSelectedItems.ToArray())
                {
                    bui.AppendLine(item.ItemName);
                }
                AppCore.CopyString(bui.ToString());
            }
        }

        [Command]
        public void OnCopyGroupSelectedItemCode()
        {
            if (this.GroupSelectedItems.Count > 0)
            {
                StringBuilder bui = new StringBuilder();
                foreach (var item in GroupSelectedItems.ToArray())
                {
                    if (item.ItemCode != null)
                    {
                        bui.AppendLine($"{item.ItemCode}\t");
                    }
                }
                AppCore.CopyString(bui.ToString());
            }
        }

        [Command]
        public virtual void OnYes(Window win)
        {
            if (this.ShowGroupPanel)
            {
                if (!this.GroupItems.Any() && !this.SelectedItems.Any())
                {
                    AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectCodeOrAddToContainer"));
                    return;
                }
            }
            else
            {
                if (this.SelectedItem == null)
                {
                    AppCore.ShowMsg(MessageBoxService,AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectCode"));
                    return;
                }
            }
            win.DialogResult = true;
        }

        [Command]
        public void OnCancel(Window win)
        {
            win.DialogResult = false;
        }

        public void UpdateGroupItemsCount()
        {
            this.RaisePropertyChanged(nameof(GroupItemsCount));
        }
    }
}