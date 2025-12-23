using DevExpress.Mvvm;
using System;
using System.CodeDom;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static DevExpress.XtraPrinting.Native.ExportOptionsPropertiesNames;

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
        private readonly PvfFile _lstFile;
        private readonly string _lstRightPath;

        public LstSectionCommentView(PvfFile lstFile, string lstRightPath, Action<ICSharpCode.AvalonEdit.Document.TextSegment> act, ICSharpCode.AvalonEdit.Document.TextSegment textSeg)
        {
            this.SelectAct = act;
            this._lstFile = lstFile;
            this._lstRightPath = lstRightPath;
            this.TextSeg = textSeg;

            InitializeComponent();

            // 设置默认显示文本，避免空白
            TestBlock.Content = "...";

            // 延迟加载内容
            this.Loaded += LstSectionCommentView_Loaded;
        }

        private async void LstSectionCommentView_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= LstSectionCommentView_Loaded;

            try
            {
                // 在后台线程执行耗时操作
                var result = await Task.Run(() =>
                {
                    var pvf = AppCore.ViewModelBase.PVF;
                    pvf.GetLstFullPath(_lstFile, _lstRightPath, out var filePath);

                    bool fileExists = pvf.FileAny(filePath);
                    string itemName = null;

                    if (fileExists)
                    {
                        itemName = pvf.GetItemName(filePath);
                    }

                    return (filePath, fileExists, itemName);
                });

                this.FilePath = result.filePath;

                if (result.fileExists)
                {
                    string itemName = result.itemName;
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
                    this.TestBlock.Foreground = new SolidColorBrush(Colors.Red);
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