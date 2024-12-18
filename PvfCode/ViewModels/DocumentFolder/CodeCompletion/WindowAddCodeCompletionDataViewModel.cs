using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Models.CodeCompletionModels;
using System;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    public class WindowAddCodeCompletionDataViewModel : ViewModelBase
    {
        private bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        private readonly Action Close;
        public CodeCompletionData Data { get; set; }
        public TextDocument Document { get; set; }

        public TextDocument TextDocumentDescription { get; set; }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        public string Title { get; set; }
        private readonly bool IsAdd;

        public WindowAddCodeCompletionDataViewModel(Action close, CodeCompletionData? data = null, bool isAdd = true)
        {
            try
            {
                this.IsAdd = isAdd;
                Title = isAdd ? AppSetting.Instance.GetIlogger().GetStr("WindowAddCodeCompletionData_WindowAddDataTitle") :AppSetting.Instance.GetIlogger().GetStr("WindowAddCodeCompletionData_WindowEditDataTitle");
                //Title = isAdd ? "添加自动完成数据" : "编辑自动完成数据";
                Data = data;
                TextDocumentDescription = new TextDocument();
                Document = new TextDocument();
                if (data.CodeCompletScriptType == Dot.Desktop.Enums.CodeCompletScriptType.Nut)
                {
                    Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.nut);
                }
                else
                {
                    Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
                }
                this.Close = close;

                if (this.Data == null)
                {
                    this.Data = new CodeCompletionData()
                    {
                        IsShare = true
                    };
                }
                else
                {
                    if (data.Description == null)
                    {
                        TextDocumentDescription.Text = AppSetting.Instance.GetIlogger()?.GetStr("WindowAddCodeCompletionData_TextDocumentDescriptionDefaultValue");
                    }
                    else
                    {
                        TextDocumentDescription.Text = data.Description;
                    }
                    if (data.CompleteText == null)
                    {
                        Document.Text = AppSetting.Instance.GetIlogger()?.GetStr("WindowAddCodeCompletionData_CompleteTextDefaultValue");
                    }
                    else
                    {
                        Document.Text = data.CompleteText;
                    }
                }
                if (this.IsAdd)
                {
                    Document.Text = AppSetting.Instance.GetIlogger()?.GetStr("WindowAddCodeCompletionData_CompleteTextDefaultValue2");
                    TextDocumentDescription.Text = AppSetting.Instance.GetIlogger()?.GetStr("WindowAddCodeCompletionData_TextDocumentDescriptionDefaultValue");
                }
                if (this.Data != null)
                {
                    data.NickNames = AppCore.NickNameTemp;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowAddCodeCompletionDataViewModel.WindowAddCodeCompletionDataViewModel");
            }
        }

        public void EditValueChanged(object sender)
        {
            try
            {
                switch (Data.CodeCompletScriptType)
                {
                    case Dot.Desktop.Enums.CodeCompletScriptType.Script:
                        Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
                        break;

                    case Dot.Desktop.Enums.CodeCompletScriptType.Nut:
                        Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.nut);

                        break;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowAddCodeCompletionDataViewModel.EditValueChanged");
            }
        }

        [Command]
        public async void OnSave()
        {
            try
            {
                if (string.IsNullOrEmpty(this.Data.Text))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputTitle")); return;
                }
                if (string.IsNullOrEmpty(this.Document.Text))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseInputCompleteText")); return;
                }
                IsLoading = true;
                this.Data.CompleteText = Document.Text;
                this.Data.Description = TextDocumentDescription.Text;
                await ServiceCloud.Instance.AddCodeCompletionData(this.Data, this.Data.IsShare);
                if (!string.IsNullOrEmpty(this.Data.NickNames))
                {
                    AppCore.NickNameTemp = this.Data.NickNames;
                }
                this.Close();
                IsLoading = false;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "WindowAddCodeCompletionDataViewModel.OnSave");
            }
        }
    }
}