using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace PvfCode
{
    /// <summary>
    /// 文档导航服务
    /// </summary>
    public class DocumentNavigationService : ViewModelBase
    {
        private static DocumentNavigationService _Instance;

        public static DocumentNavigationService Instance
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
        /// 是否正在跳转 如果是 则不新增
        /// </summary>
        public bool IsGoTo { get; set; }

        private int SelectedIndex { get; set; } = 0;

        /// <summary>
        /// 后退按钮是否可用
        /// </summary>
        public bool BackIsEnable
        {
            get
            {
                return GetProperty(() => BackIsEnable);
            }
            set
            {
                SetProperty(() => BackIsEnable, value);
            }
        }

        /// <summary>
        /// 前进按钮是否可用
        /// </summary>
        public bool ForwardsIsEnable
        {
            get
            {
                return GetProperty(() => ForwardsIsEnable);
            }
            set
            {
                SetProperty(() => ForwardsIsEnable, value);
            }
        }

        /// <summary>
        /// 刷新前端状态
        /// </summary>
        public void RefreshViewState()
        {
            try
            {
                //后退按钮是否可用
                BackIsEnable = this.Items != null && this.Items.Count > 0;
                var index = this.Items.ToList().FindIndex(it => it.IsChecked);
                if (BackIsEnable)
                {
                    if (index > 0)
                    {
                        BackIsEnable = !(index == Items.Count - 1);
                    }
                }
                //前进按钮是否可用
                ForwardsIsEnable = !(index <= 0);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "DocumentNavigationService.RefreshViewState");
            }
        }

        public DocumentNavigationService()
        {
            Items = new();
            RefreshViewState();
        }

        /// <summary>
        /// 导航储存最大数
        /// </summary>
        private const int MaxNum = 20;

        /// <summary>
        /// 导航数据
        /// </summary>
        public ObservableCollection<NavigationData> Items { get; set; }

        public void Add(NavigationData navigationData)
        {
            try
            {
                if (IsGoTo)
                {
                    IsGoTo = false;
                    return;
                }
                var olData = Items.ToList().Find(it => it.FilePath == navigationData.FilePath && it.DocumentOffset == navigationData.DocumentOffset);
                if (olData != null)
                {
                    this.Items.Remove(olData);
                }

                if (Items.Count >= MaxNum)
                {
                    Items.RemoveAt(Items.Count - 1);
                }

                navigationData.IsChecked = true;
                navigationData.Action = this.Click;
                SelectedIndex = 0;
                RefreshViewState();
                Items.Insert(0, navigationData);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "DocumentNavigationService.Add");
            }
        }

        public void Remove(string filePath)
        {
            try
            {
                foreach (var item in Items.ToArray())
                {
                    if (item.FilePath == filePath)
                    {
                        Items.Remove(item);
                    }
                }
                RefreshViewState();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "DocumentNavigationService.Remove");
            }
        }

        public void Clear()
        {
            this.Items?.Clear();
            RefreshViewState();
        }

        /// <summary>
        /// Item点击
        /// </summary>
        /// <param name="navigationData"></param>
        private void Click(NavigationData navigationData)
        {
            Navigation(navigationData);
            RefreshViewState();
        }

        /// <summary>
        /// 后退
        /// </summary>
        [Command]
        public void Back()
        {
            try
            {
                int index = this.Items.ToList().FindIndex(it => it.IsChecked);
                if (index == -1)
                {
                    index = 0;
                }
                index += 1;

                if (index > this.Items.Count - 1)
                {
                    this.RefreshViewState();
                    return;
                }
                var data = this.Items[index];

                data.IsChecked = true;
                Navigation(data);
                this.RefreshViewState();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "DocumentNavigationService.Back");
            }
        }

        /// <summary>
        /// 前进
        /// </summary>
        [Command]
        public void Forwards()
        {
            try
            {
                int index = this.Items.ToList().FindIndex(it => it.IsChecked);
                if (index <= 0)
                {
                    this.RefreshViewState();

                    return;
                }
                index -= 1;
                var data = this.Items[index];
                data.IsChecked = true;
                Navigation(data);
                RefreshViewState();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "DocumentNavigationService.Back");
            }
        }

        /// <summary>
        /// 导航
        /// </summary>
        /// <param name="nav"></param>
        private void Navigation(NavigationData nav)
        {
            try
            {
                var doc = AppCore.ViewModelBase.RootDocument.GetDocument(nav.FilePath);
                if (doc != null && doc is PvfFileDocument document)
                {
                    IsGoTo = true;

                    document.IsActive = true;

                    IsGoTo = true;
                    var editor = document.GetEditor();

                    if (nav.DocumentOffset <= editor.Document.TextLength)
                    {
                        editor.TextArea.Caret.Offset = nav.DocumentOffset;

                        editor.ScrollTo(nav.Line, nav.Column);

                        IsGoTo = true;
                    }
                    else
                    {
                        this.Items.Remove(nav);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "DocumentNavigationService.Navigation");
            }
        }
    }

    public class NavigationData : ViewModelBase
    {
        /// <summary>
        /// 文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// 文档光标位置
        /// </summary>
        public int DocumentOffset { get; set; }

        private int _line;

        public int Line
        {
            get
            {
                if (_line <= 0)
                {
                    _line = 1;
                }
                return _line;
            }
            set
            {
                _line = value;
            }
        }

        private int _Column;

        public int Column
        {
            get
            {
                if (_Column <= 0)
                {
                    _Column = 1;
                }
                return _Column;
            }
            set { _Column = value; }
        }

        private bool _IsChecked;

        public bool IsChecked
        {
            get
            {
                return _IsChecked;
            }
            set
            {
                _IsChecked = value;
                this.RaisePropertyChanged(nameof(IsChecked));
            }
        }

        internal Action<NavigationData> Action;

        public string Text
        {
            get; set;
        }

        public bool TextVisibility
        {
            get
            {
                return !string.IsNullOrEmpty(this.Text);
            }
        }

        [Command]
        public void OnClick()
        {
            Action?.Invoke(this);
        }
    }
}