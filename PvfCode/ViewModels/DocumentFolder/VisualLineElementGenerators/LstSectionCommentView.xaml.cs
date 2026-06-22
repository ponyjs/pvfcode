using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PvfCode.ViewModels.DocumentFolder.VisualLineElementGenerators
{
    /// <summary>
    /// LstSectionCommentView.xaml 的交互逻辑
    /// </summary>
    public partial class LstSectionCommentView : Button
    {
        private string FilePath;
        private Action<ICSharpCode.AvalonEdit.Document.TextSegment> SelectAct;

        private ICSharpCode.AvalonEdit.Document.TextSegment TextSeg;

        // 保存参数用于延迟加载
        private readonly string _lstRightPath;
        private readonly Func<string, Task<LstSectionCommentData>> _loadDataAsync;
        private bool _isUnloaded;

        public LstSectionCommentView(string lstRightPath, Action<ICSharpCode.AvalonEdit.Document.TextSegment> act, ICSharpCode.AvalonEdit.Document.TextSegment textSeg, Func<string, Task<LstSectionCommentData>> loadDataAsync)
        {
            this.SelectAct = act;
            this._lstRightPath = lstRightPath;
            this.TextSeg = textSeg;
            this._loadDataAsync = loadDataAsync;

            InitializeComponent();

            // 设置默认显示文本，避免空白
            TestBlock.Content = "...";

            // 延迟加载内容
            this.Loaded += LstSectionCommentView_Loaded;
            this.Unloaded += LstSectionCommentView_Unloaded;
        }

        private void LstSectionCommentView_Unloaded(object sender, RoutedEventArgs e)
        {
            _isUnloaded = true;
        }

        private async void LstSectionCommentView_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= LstSectionCommentView_Loaded;

            try
            {
                var result = await _loadDataAsync(_lstRightPath);
                if (_isUnloaded)
                    return;

                this.FilePath = result.FilePath;

                if (result.FileExists)
                {
                    string itemName = result.ItemName;
                    if (string.IsNullOrEmpty(itemName))
                    {
                        itemName = AppSetting.Instance.GetIlogger().GetStr("LstFileRightItemNameBtn_CannotFindItemName");
                    }
                    TestBlock.Content = itemName.Replace("\r\n", string.Empty);
                    if (AppSetting.Instance.EditConfig.LstDocumentNameGoFileNeedCtrl)
                    {
                        this.TestBlock.ToolTip = AppSetting.Instance.GetIlogger()?.GetStr("LstFileRightItemNameBtnTooltipInCtrl");
                    }
                    else
                    {
                        this.TestBlock.ToolTip = AppSetting.Instance.GetIlogger()?.GetStr("LstFileRightItemNameBtnTooltip");
                    }
                }
                else
                {
                    TestBlock.Content = AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExistTitle") + "...";
                    this.TestBlock.Foreground = System.Windows.Media.Brushes.Red;
                }
            }
            catch (Exception)
            {
                // 忽略加载错误
            }
        }

        protected override void OnClick()
        {
            SelectAct.Invoke(this.TextSeg);
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (AppSetting.Instance.EditConfig.LstDocumentNameGoFileNeedCtrl && isCtrl)
            {
                //跳转到文件
                GoToFile();
            }
            else if (!AppSetting.Instance.EditConfig.LstDocumentNameGoFileNeedCtrl)
            {
                GoToFile();
            }
        }

        private void OpenFile()
        {
            SelectAct.Invoke(this.TextSeg);
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (isCtrl)
            {
                //跳转到文件
                GoToFile();
            }
        }

        private void GoToFile()
        {
            if (!string.IsNullOrEmpty(this.FilePath))
            {
                AppCore.ViewModelBase.RootDocument.AddDocument(this.FilePath, true);
            }
        }
    }
}
