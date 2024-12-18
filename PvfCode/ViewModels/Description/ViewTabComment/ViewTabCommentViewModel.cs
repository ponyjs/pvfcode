using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Editors;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Dot.Desktop;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using WinCopies.Collections;

namespace PvfCode.ViewModels.Description.ViewTabComment
{
    public class ViewTabCommentViewModel : ViewModelBase
    {
        public bool Focusable
        {
            get { return GetProperty(() => Focusable); }
            set { SetProperty(() => Focusable, value); }
        }

        public string Count
        {
            get { return GetProperty(() => Count); }
            set { SetProperty(() => Count, value); }
        }

        private void SetCount()
        {
            if (Items == null)
            {
                //"总数：{0}";
                this.Count = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Total"), 0);
            }
            else
            {
                this.Count = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_Total"), Items.Count);
            }
        }

        public string Keyword
        {
            get
            {
                return GetProperty(() => Keyword);
            }
            set
            {
                SetProperty(() => Keyword, value);
                if (string.IsNullOrEmpty(value))
                {
                    this.RaisePropertyChanged(nameof(Items));
                }
                SetCount();
            }
        }

        private ObservableCollection<PvfCommentDto> _Items;
        /// <summary>
        /// 搜索结果
        /// </summary>

        private ObservableCollection<PvfCommentDto> _SearchResult;

        private ObservableCollection<PvfCommentDto> SearchResult
        {
            get
            {
                if (_SearchResult == null)
                {
                    _SearchResult = new ObservableCollection<PvfCommentDto>();
                }
                return _SearchResult;
            }
            set
            {
                _SearchResult = value;
            }
        }

        public ObservableCollection<PvfCommentDto> Items
        {
            get
            {
                return string.IsNullOrEmpty(Keyword) ? _Items : SearchResult;
            }
            set
            {
                _Items = value;
            }
        }

        public PvfCommentDto SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set { SetProperty(() => SelectedItem, value); }
        }

        public List<PvfCommentDto> SelectedItems { get; set; }

        public PvfCommentDto AddData { get; set; }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition AddDataHighlighting
        {
            get { return GetProperty(() => AddDataHighlighting); }
            set { SetProperty(() => AddDataHighlighting, value); }
        }

        private void ChangedAddDataHighlighting()
        {
            if (this.AddData.FileType == null)
            {
                AddDataHighlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
            }
            else
            {
                AddDataHighlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(this.AddData.FileType.Value);
            }
        }

        private readonly Action Close;

        internal AutoSuggestEdit autoSuggestEdit;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ViewTabCommentViewModel(Action close)
        {
            this.AddData = new PvfCommentDto()
            {
                FileType = PvfFileType.equ,
                Comment = AppSetting.Instance.GetIlogger()?.GetStr("ViewTabCommentViewModel_DefaultSectionComment"),////翻译/注释
            };

            this.AddData.OnFileTypeChanged += AddData_OnFileTypeChanged;
            ChangedAddDataHighlighting();

            SelectedItems = new List<PvfCommentDto>();
            Close = close;
        }

        /// <summary>
        /// 添加数据时  文件类型被改变
        /// </summary>
        /// <param name="fileType"></param>
        private void AddData_OnFileTypeChanged(PvfFileType? fileType)
        {
            ChangedAddDataHighlighting();
        }

        [Command]
        public void OnAdd()
        {
            if (!this.CheckData(this.AddData))
            {
                return;
            }
            var data = AddData.CloneData();

            this._Items.Add(data);
            SetCount();
            App.Current.Dispatcher.BeginInvoke(() =>
            {
                this.SelectedItem = data;
            });
        }

        /// <summary>
        /// 检查数据是否合格
        /// </summary>
        /// <param name="pvfCommentDto"></param>
        /// <returns></returns>
        private bool CheckData(PvfCommentDto pvfCommentDto)
        {
            if (string.IsNullOrEmpty(pvfCommentDto.Section))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputTagName"), true);//请先输入标签名称
                return false;
            }
            if (string.IsNullOrEmpty(pvfCommentDto.Comment))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputComment"), true); //请先输入注释
                return false;
            }
            return true;
        }

        /// <summary>
        /// 卸载
        /// </summary>
        [Command]
        public void Unloaded()
        {
            this.AddData.OnFileTypeChanged -= AddData_OnFileTypeChanged;

            App.Current.MainWindow.Activate();
        }

        [Command]
        public async void Loaded()
        {
            var items = await ServicePvfTabComment.Instance.GetList();
            if (items.IsError)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_GetTranslateListError") + items.Msg);//获取翻译列表时发生错误：
                return;
            }
            if (items.Data == null)
            {
                items.Data = new List<PvfCommentDto>();
            }
            this.Items = new ObservableCollection<PvfCommentDto>(items.Data);
            this.RaisePropertyChanged("Items");
            SetCount();
        }

        [Command]
        public async void OnSave()
        {
            //AppSetting.Instance.PvfConfig.PvfComments = this.Items.ToList();
            //await AppSetting.Instance.SaveSetting();

            var status = await ServicePvfTabComment.Instance.ClearAddRanged(this._Items.ToList());
            if (status.IsError)
            {
                AppCore.ShowMsg(status.Msg, true);
            }
            else
            {
                _ = Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
                this.Close?.Invoke();
            }
        }

        [Command]
        public void OnClose()
        {
            this.Close?.Invoke();
        }

        //删除选中
        [Command]
        public void OnSeleteSelectedItems()
        {
            bool deleteSearchReuslt = !string.IsNullOrEmpty(this.Keyword);
            foreach (var item in SelectedItems.ToArray())
            {
                this._Items.Remove(item);
                if (deleteSearchReuslt)
                {
                    this.SearchResult.Remove(item);
                }
            }
            SetCount();
        }

        [Command]
        public void OnUpdateSelectedData()
        {
            if (this.SelectedItem != null)
            {
                if (!this.CheckData(this.SelectedItem))
                {
                    return;
                }
            }
        }

        /// <summary>
        /// 全词匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get { return GetProperty(() => WholeWordMatch); }
            set { SetProperty(() => WholeWordMatch, value); }
        }

        [Command]
        public void OnSearch()
        {
            //Focusable=false;
            //autoSuggestEdit.IsReadOnly = false;
            //autoSuggestEdit.Dispatcher.BeginInvoke(() =>
            //{
            //    autoSuggestEdit.Focusable = false;
            //    autoSuggestEdit.Focusable = true;
            //    //ButtonEdit be = sender as ButtonEdit;

            //});
            //BindingExpression b = autoSuggestEdit.GetBindingExpression(ButtonEdit.EditValueProperty);
            //b.UpdateSource();
            //b.UpdateTarget();

            //AppCore.Logger.Error(autoSuggestEdit.Text);
            if (string.IsNullOrEmpty(this.Keyword))
            {
                return;
            }
            this.SearchResult.Clear();
            var result = this._Items.WhereIF(WholeWordMatch, it => it.Section.Equals(this.Keyword, StringComparison.OrdinalIgnoreCase))
                .WhereIF(!WholeWordMatch, it => it.Section.Contains(this.Keyword, comparisonType: StringComparison.OrdinalIgnoreCase));
            if (result != null && result.Any())
            {
                SearchResult.AddRange(result);
            }
            this.RaisePropertyChanged(nameof(Items));
            this.SetCount();
            //autoSuggestEdit.IsReadOnly = true;
        }

        /// <summary>
        /// 清除搜索结果
        /// </summary>
        [Command]
        public void OnClearKeyword()
        {
            this.Keyword = string.Empty;
        }
    }
}