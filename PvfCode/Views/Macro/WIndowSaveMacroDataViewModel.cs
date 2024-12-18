using DevExpress.Mvvm;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Dot.Desktop;

namespace PvfCode.Views.Macro
{
    public class WIndowSaveMacroDataViewModel : ViewModelBase
    {
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }

            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get; set;
        }

        private TextDocument _DetailedInstructions;

        /// <summary>
        /// 详细说明
        /// </summary>
        public TextDocument DetailedInstructionsDocument
        {
            get { return _DetailedInstructions; }
            set { _DetailedInstructions = value; this.RaisePropertyChanged(nameof(DetailedInstructionsDocument)); }
        }

        public MacroDataRes MacroDataDto { get; set; }

        public bool IsLogin
        {
            get
            {
                return ServiceCloud.Instance.IsLogin;
            }
        }

        public bool IsShare
        {
            get
            {
                return GetProperty(() => IsShare);
            }
            set
            {
                SetProperty(() => IsShare, value);
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public WIndowSaveMacroDataViewModel()
        {
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
            DetailedInstructionsDocument = new()
            {
                Text = AppSetting.Instance.GetIlogger().GetStr("WindowSaveMacroData_Label_DetailDescription2")
            };
            this.MacroDataDto = new MacroDataRes
            {
            };
        }
    }
}