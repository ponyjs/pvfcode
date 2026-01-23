using DevExpress.Mvvm;
using System;
using System.CodeDom;
using System.Drawing;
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
        private readonly string FilePath;
        private Action<ICSharpCode.AvalonEdit.Document.TextSegment> SelectAct;

        private ICSharpCode.AvalonEdit.Document.TextSegment TextSeg;

        public LstSectionCommentView(PvfFile lstFile, string lstRightPath, Action<ICSharpCode.AvalonEdit.Document.TextSegment> act, ICSharpCode.AvalonEdit.Document.TextSegment textSeg)
        {
            this.SelectAct = act;

            InitializeComponent();
            var pvf = AppCore.ViewModelBase.PVF;

            pvf.GetLstFullPath(lstFile, lstRightPath, out var filePath);

            this.FilePath = filePath;
            if (AppCore.ViewModelBase.PVF.FileAny(filePath))
            {
                string itemName = AppCore.ViewModelBase.PVF.GetItemName(filePath);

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
            TextSeg = textSeg;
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
            AppCore.ViewModelBase.RootDocument.AddDocument(this.FilePath, true);
        }
    }
}