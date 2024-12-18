using DevExpress.Mvvm;
using PvfCode.ViewModels.VsCodeEditorViewModels.Enums;

namespace PvfCode.Controls.VisualCodeEditors
{
    /// <summary>
    /// VsCode编辑器 MVVM魔板
    /// </summary>
    public abstract class VsCodeEditorModelBase : ViewModelBase
    {
        public bool IsLoaded { get { return GetProperty(() => IsLoaded); } set { SetProperty(() => IsLoaded, value); } }

        public VsCodeEditor EditorBase { get; set; }
        /// <summary>
        /// 编辑器语法
        /// </summary>
        public LanguageType Language { get { return GetProperty(() => Language); } set { SetProperty(() => Language, value); } }
        public abstract void Loaded(object sender);

    }
}