using DevExpress.Mvvm;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using System;

namespace PvfCode.Views
{
    public class ViewScriptEditorViewModel : ViewModelBase, IDisposable
    {
        public ViewScriptEditorViewModel(string title, string text)
        {
            this.Title = title;
            this.Document = new TextDocument();
            if (text == null)
            {
                text = string.Empty;
            }
            this.Document.Text = text;
            SetThHighlightingDefinition();
            ThemeSwitcher.Instance.PvfCodeThemeChangedEvent += Instance_PvfCodeThemeChangedEvent;
        }

        private void SetThHighlightingDefinition()
        {
            Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
        }

        private void Instance_PvfCodeThemeChangedEvent()
        {
            SetThHighlightingDefinition();
        }

        public void Dispose()
        {
            ThemeSwitcher.Instance.PvfCodeThemeChangedEvent -= Instance_PvfCodeThemeChangedEvent;
        }

        /// <summary>
        /// 禁止编辑
        /// </summary>
        public bool IsReadOnly
        {
            get { return GetProperty(() => IsReadOnly); }
            set { SetProperty(() => IsReadOnly, value); }
        }

        public string Title

        {
            get { return GetProperty(() => Title); }
            set { SetProperty(() => Title, value); }
        }

        public int Width
        {
            get { return GetProperty(() => Width); }
            set { SetProperty(() => Width, value); }
        }

        public int Height
        {
            get { return GetProperty(() => Height); }
            set { SetProperty(() => Height, value); }
        }

        public TextDocument Document
        {
            get { return GetProperty(() => Document); }
            set { SetProperty(() => Document, value); }
        }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        /// <summary>
        /// 获取高亮管理器
        /// </summary>
        private IHighlighter GetDocumentHighlighter
        {
            get
            {
                return new DocumentHighlighter(this.Document, this.Highlighting);
            }
        }
    }
}