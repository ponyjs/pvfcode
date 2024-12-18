using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode;
using PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels;
using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace ViewModels.DocumentFolder.EditorHoverTooltip
{
    public class ToolTipViewModel_ItemCodeHoverTooltip : ToolTipViewModelBase
    {
        public TextDocument Document { get; set; }
        public IHighlightingDefinition Highlighting { get; set; }
        private string? FilePath { get; set; }
        public ItemCodeHoverInfoBase Data { get; set; }

        public ImageSource ImageSource
        {
            get
            {
                return GetProperty(() => ImageSource);
            }
            set
            {
                SetProperty(() => ImageSource, value);
            }
        }

        public Visibility ShowImage
        {
            get
            {
                return GetProperty(() => ShowImage);
            }
            set
            {
                SetProperty(() => ShowImage, value);
            }
        }

        /// <summary>
        /// 显示转到按钮
        /// </summary>
        public bool ShowGoToButton { get; set; }

        public ToolTipViewModel_ItemCodeHoverTooltip(string? filePath, int itemCode, ItemCodeHoverInfoBase info, EditorTooltipDataTemplateSelector editorTooltipDataTemplateSelector) : base(editorTooltipDataTemplateSelector)
        {
            try
            {
                ShowGoToButton = true;
                Data = info;
                Document = new TextDocument();
                if (filePath == null)
                {
                    Document.Text = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("ToolTipViewModel_ItemCodeHoverTooltip_NotFoundItemCode"), itemCode);
                }
                else
                {
                    var pvf = AppCore.ViewModelBase.PVF;

                    if (pvf.FileList.TryGetValue(filePath, out var file2))
                    {
                        string itemName = pvf.GetItemName(file2);
                        if (!string.IsNullOrEmpty(itemName))
                        {
                            itemName = itemName.Replace("\r\n", "");
                        }
                        Document.Text = $"`{itemName}`\t{itemCode}";
                    }
                }
                Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
                FilePath = filePath;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "IemCodeToItemNamePopupViewModel.IemCodeToItemNamePopupViewModel");
            }
        }

        public ToolTipViewModel_ItemCodeHoverTooltip(string msg, ItemCodeHoverInfoBase info, EditorTooltipDataTemplateSelector editorTooltipDataTemplateSelector) : base(editorTooltipDataTemplateSelector)
        {
            Data = info;
            Document = new TextDocument();
            Document.Text = msg;
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
            ShowGoToButton = false;
        }

        public override async void Loaded()
        {
            ShowImage = Visibility.Collapsed;
            var bit = await Task.Run(() => AppCore.ViewModelBase.PVF.GetScriptIconSource(FilePath));
            if (bit.Data != null)
            {
                ImageSource = bit.Data;
            }
            else
            {
                //this.ImageSource = null;
            }
            ShowImage = ImageSource == null ? Visibility.Collapsed : Visibility.Visible;
        }

        [Command]
        public void GoToFile()
        {
            if (FilePath == null)
            {
                return;
            }
            AppCore.ViewModelBase.RootDocument.AddDocument(FilePath, true);
        }
    }
}