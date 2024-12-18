using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.SearchItemCodeModels;
using Swordfish.NET.Collections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.SearchPvf
{
    public class WindowItemCodeSearchViewModel : ViewModelBase
    {
        /// <summary>
        /// 去除重复
        /// </summary>
        public bool RemoveDuplicate
        {
            get { return GetProperty(() => RemoveDuplicate); }
            set { SetProperty(() => RemoveDuplicate, value, RemoveDuplicateChanged); }
        }

        /// <summary>
        /// 去除重复 被改变
        /// </summary>
        private void RemoveDuplicateChanged()
        {
            Search();
        }

        public SearchItemCodeConfig Config { get; set; }

        public KeyValuePair<string, Dictionary<int, LstItem>>? SelectedItem
        {
            get
            {
                return GetProperty(() => SelectedItem);
            }
            set
            {
                SetProperty(() => SelectedItem, value, Search);
            }
        }

        public bool IsLoading
        {
            get
            {
                return GetProperty(() => IsLoading);
            }
            set
            {
                SetProperty(() => IsLoading, value);
            }
        }

        public TextDocument Document { get; set; }
        public IHighlightingDefinition Highlighting { get; set; }

        public int Count
        {
            get { return GetProperty(() => Count); }

            set { SetProperty(() => Count, value); }
        }

        private ConcurrentObservableCollection<ItemCodeSearchResult> _SearchResult;

        public ConcurrentObservableCollection<ItemCodeSearchResult> SearchResult
        {
            get
            {
                if (_SearchResult == null)
                {
                    _SearchResult = new();
                }
                return _SearchResult;
            }
            set
            {
                _SearchResult = value;
                this.RaisePropertyChanged(nameof(SearchResult));
            }
        }

        public List<ItemCodeSearchResult> SelectedItems { get; set; }

        public WindowItemCodeSearchViewModel()
        {
            SelectedItems = new List<ItemCodeSearchResult>();
            Config = new SearchItemCodeConfig();
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
            Document = new TextDocument()
            {
                Text = ""
            };
            Document.TextChanged += Document_TextChanged;
        }

        private void Document_TextChanged(object? sender, EventArgs e)
        {
            Search();
        }

        [Command]
        public async void Search()
        {
            if (SelectedItem == null)
            {
                return;
            }
            this.SearchResult = null;

            this.SearchResult = new();
            IsLoading = true;
            string keyword = this.Document.Text;
            var result = await Task.Run(() => AppCore.ViewModelBase.PVF.ListFileTable.ItemCodesToFilePathsAsync(keyword, SelectedItem.Value.Key));

            if (result != null)
            {
                if (RemoveDuplicate)
                {
                    result = result.ToHashSet();
                }
                await Task.Run(() =>
                  {
                      ConcurrentBag<ItemCodeSearchResult> datas = new();
                      foreach (var item in result)
                      {
                          datas.Add(new ItemCodeSearchResult(item));
                      }
                      this.SearchResult.AddRange(datas.ToArray());
                      Count = SearchResult == null ? 0 : SearchResult.Count;
                  });
            }

            IsLoading = false;
        }

        [Command]
        public void Clear()
        {
            this.SearchResult = null;
            SearchResult = new();
            Count = SearchResult == null ? 0 : SearchResult.Count;
        }

        /// <summary>
        /// 选中文件添加到搜索结果视图
        /// </summary>
        [Command]
        public void SelectedItemsAddFileListSearchResultPanel()
        {
            if (SelectedItems != null && SelectedItem.Value.Key != null)
            {
                var fileList = SelectedItems.Select(it => it.FullPath);

                if (AppCore.ViewModelBase.SearchResultViewModel.SearchReusltData.ContainsKey(this.SelectedItem.Value.Key))
                {
                    AppCore.ViewModelBase.SearchResultViewModel.SearchReusltData.Remove(this.SelectedItem.Value.Key);
                }

                AppCore.ViewModelBase.SearchResultViewModel.AddSearchResult(fileList.ToPooledList(), this.SelectedItem.Value.Key);
            }
        }

        [Command]
        public async void ExtractSelectedItemsToLst()
        {
            if (this.SelectedItems == null)
            {
                return;
            }
            var filelIst = this.SelectedItems.Select(it => it.FullPath);
            string codes = PvfCode.Services.ServiceItemCodeTable.FilesToLstItemsToString(AppCore.ViewModelBase.PVF, filelIst, out int count);
            if (string.IsNullOrEmpty(codes))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileCanBeExtractedToLst"), true);
                return;
            }
            AppCore.CopyString(codes);
            string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExtractedLstCount"), count);
            AppCore.Logger.Success(msg);
            await AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel<string>(AppSetting.Instance.AppName, msg, Res.Instance.VisualStudioBlendLogo2015Pre_16x, AppSetting.Instance.GetIlogger()?.GetStr("mess_ViewDetails"), new DelegateCommand<string>(it => AppCore.ShowExtractLstWindow(codes))));
        }

        [Command]
        public void RowDoubleClick(RowClickArgs e)
        {
            if (e.Item != null && AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                var row = (ItemCodeSearchResult)e.Item;

                if (row != null)
                {
                    AppCore.ViewModelBase.RootDocument.AddDocument(row.FullPath, true);
                }
            }
        }
    }
}