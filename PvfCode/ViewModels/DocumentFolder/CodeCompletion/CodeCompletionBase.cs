using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// 语言自动完成基类
    /// </summary>
    public abstract class ScriptCodeCompletionBase : IDisposable
    {
        internal TextEditorBase Editor;
        internal PvfFileType? FileType;
        protected WindowCompletion completionWindow;

        /// <summary>
        /// 当输入此集合内的字符时 不会插入
        /// </summary>
        internal HashSet<char> BanClosedTheChars { get; set; } = new();

        internal TextDocument Document
        {
            get { return Editor.Document; }
        }

        internal TextArea TextArea
        {
            get { return Editor.TextArea; }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="editor"></param>
        /// <param name="fileType"></param>
        public ScriptCodeCompletionBase(TextEditorBase editor, PvfFileType? fileType)
        {
            this.FileType = fileType;
            this.Editor = editor;
            CompletionInit();
        }

        /// <summary>
        /// 智能提示初始化
        /// </summary>
        private void CompletionInit()
        {
            try
            {
                this.Editor.TextArea.TextEntering += TextEditor_TextArea_TextEntering;
                this.Editor.TextArea.TextEntered += TextEditor_TextArea_TextEntered;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "ScriptCodeCompletionBase.CompletionInit");
            }
        }

        private void TextEditor_TextArea_TextEntered(object sender, TextCompositionEventArgs e)
        {
            try
            {
                if (e.Text == "\n" || e.Text == "\r\n")
                {
                    return;
                }
                if (this.FileType != null && this.FileType == PvfFileType.nut && e.Text == ".")
                {
                    ShowCompletionCodeWindow(e);
                }
                else
                {
                    int offset = this.Editor.TextArea.Caret.Offset;
                    if (offset - 2 >= 0)
                    {
                        var ch = this.Document.GetText(offset - 2, 1);

                        if (!string.IsNullOrWhiteSpace(ch) && this.completionWindow == null)
                        {
                            TryCloseCompletionWindow();
                            //AppCore.Logger.Error(ch);
                            return;
                        }
                    }

                    ShowCompletionCodeWindow(e);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "ScriptCodeCompletionBase.CompletionInit");
            }
        }

        private void TextEditor_TextArea_TextEntering(object sender, TextCompositionEventArgs e)
        {
            try
            {
                string text = e.Text;
                if (e.Text.Length > 0)
                {
                    CompletionCode(text);
                }

                if (e.Text.Length > 0 && completionWindow != null)
                {
                    if (!char.IsLetterOrDigit(e.Text[0]))
                    {
                        var c = e.Text[0];
                        //判断特定字符是否存在 若不存在则直接插入

                        if (!BanClosedTheChars.Contains(c))
                        {
                            //completionWindow.CompletionList.RequestInsertion(e);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "ScriptCodeCompletionBase.TextEditor_TextArea_TextEntering");
            }
        }

        /// <summary>
        /// 载入智能提示数据并显示
        /// </summary>
        /// <param name="e"></param>
        internal abstract void ShowCompletionCodeWindow(TextCompositionEventArgs e);

        /// <summary>
        /// 智能补全
        /// </summary>
        internal abstract void CompletionCode(string text);

        public void CloseWindow()
        {
            if (completionWindow != null)
            {
                try
                {
                    completionWindow.Close();
                }
                catch (Exception)
                {
                }
                completionWindow = null;
            }
        }

        internal void TryCloseCompletionWindow()
        {
            if (completionWindow != null)
            {
                completionWindow.Close();
                completionWindow = null;
            }
        }

        public void Dispose()
        {
            if (this.Editor != null)
            {
                this.Editor.TextArea.TextEntering -= TextEditor_TextArea_TextEntering;
                this.Editor.TextArea.TextEntered -= TextEditor_TextArea_TextEntered;
            }
        }
    }
}