using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using DevExpress.Xpf.Reports.UserDesigner.Native;
using PvfCode.ViewModels.independent_drop;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinCopies.Linq;

namespace PvfCode.ViewModels.SearchPvf.SearchName
{
    public class SearchNameViewModelBase<TItem> : ViewModelBase where TItem : ItemNameSearchResultBase, new()
    {
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); } }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 指定的搜索源 例如我要搜索怪物
        /// </summary>
        public IEnumerable<string> SourceFileList;

        public List<TItem> SelectedItems
        {
            get; set;
        }

        public TItem SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set { SetProperty(() => SelectedItem, value); }
        }

        public TItem SelectedItem2
        {
            get { return GetProperty(() => SelectedItem2); }
            set { SetProperty(() => SelectedItem2, value); }
        }

        public ConcurrentObservableCollection<TItem> Items
        {
            get { return GetProperty(() => Items); }
            set { SetProperty(() => Items, value); }
        }

        public int Count
        { get { return Items.Count; } }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string SearchKeyword
        {
            get { return GetProperty(() => SearchKeyword); }
            set { SetProperty(() => SearchKeyword, value); }
        }

        /// <summary>
        /// 全词匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get { return GetProperty(() => WholeWordMatch); }
            set { SetProperty(() => WholeWordMatch, value); }
        }

        public SearchNameViewModelBase()
        {
            SelectedItems = new();
            Items = new();
        }

        #region Command

        [Command]
        public async void OnSearch()
        {
            await Task.Run(SearchStart);
            UpdateCount();
        }

        //删除选中
        [Command]
        public void OnDeleteSelected()
        {
            if (this.SelectedItems != null && this.SelectedItems.Count > 0)
            {
                this.Items.RemoveRange(this.SelectedItems.ToArray());
                UpdateCount();
            }
        }

        //行被双击 打开文件
        [Command]
        public void RowDoubleClick(RowClickArgs e)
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
        public void OnCopySelectedItemName()
        {
            if (this.SelectedItems.Count > 0)
            {
                StringBuilder bui = new StringBuilder();
                foreach (var item in SelectedItems.ToArray())
                {
                    bui.AppendLine(item.ItemName);
                }
                AppCore.CopyString(bui.ToString());
            }
        }

        [Command]
        public void OnCopySelectedItemCode()
        {
            if (this.SelectedItems.Count > 0)
            {
                StringBuilder bui = new StringBuilder();
                foreach (var item in SelectedItems.ToArray())
                {
                    if (item.ItemCode != null)
                    {
                        bui.AppendLine($"{item.ItemCode}\t");
                    }
                }
                AppCore.CopyString(bui.ToString());
            }
        }

        #endregion Command

        #region 开始搜索

        public async Task SearchStart()
        {
            Items.Clear();

            if (string.IsNullOrEmpty(this.SearchKeyword))
            {
                return;
            }
            var publicSearchConfig = new Services.SearchModel.SearchConfig
            {
                Keyword = this.SearchKeyword,
                NormalUsing = WholeWordMatch ? Services.SearchModel.SearchNormalUsing.None : Services.SearchModel.SearchNormalUsing.Like,
                WholeWordMatch = this.WholeWordMatch,
                Type = Services.SearchModel.SearchType.Name,
                SearchResult = SourceFileList != null ? SourceFileList.ToHashSet() : new HashSet<string>(),
                SourceType = SourceFileList != null ? Services.SearchModel.SearchSourceType.InSearchResultFind : Services.SearchModel.SearchSourceType.AllFiles
            };
            var service = new Services.SearchModel.SearchService(publicSearchConfig, AppCore.ViewModelBase.PVF);
            var fileList = await service.Search();
            if (fileList != null)
            {
                List<TItem> items = new List<TItem>();
                foreach (var item in fileList.Data)
                {
                    items.Add(new TItem() { FilePath = item });
                }
                this.Items.AddRange(items);
            }
        }

        #endregion 开始搜索

        /// <summary>
        /// 初始化lstName 中的代码
        /// </summary>
        /// <param name="initItems">是否填充搜索结果</param>
        public void InitLstName(IEnumerable<string> lstNames, bool initItems)
        {
            this.SourceFileList = AppCore.ViewModelBase.PVF.ListFileTable.GetLstFileList(lstNames);
            List<TItem> list = new List<TItem>();
            if (initItems)
            {
                foreach (var item in SourceFileList)
                {
                    list.Add(new TItem() { FilePath = item });
                }
                this.Items.AddRange(list);
            }
        }

        public void UpdateCount()
        {
            this.RaisePropertyChanged(nameof(Count));
        }
    }
}