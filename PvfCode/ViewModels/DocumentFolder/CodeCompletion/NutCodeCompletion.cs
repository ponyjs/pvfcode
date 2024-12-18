using PvfCode.Controls.TextEditorFolder;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.CodeCompletionModels;
using System.Collections.Generic;
using System.Windows.Input;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    internal class NutCodeCompletion : ScriptCodeCompletionBase
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="editor"></param>
        /// <param name="fileType"></param>
        public NutCodeCompletion(TextEditorBase editor, PvfFileType? fileType) : base(editor, fileType)
        {
            this.BanClosedTheChars.Add('\'');
            this.BanClosedTheChars.Add('[');
            this.BanClosedTheChars.Add(']');
            this.BanClosedTheChars.Add('.');
        }

        private string NewText { get; set; } = "";

        internal override void ShowCompletionCodeWindow(TextCompositionEventArgs e)
        {
            try
            {
                NewText += e.Text;
                int offset = this.Editor.TextArea.Caret.Offset;
                //if (offset - 1 > 0 && this.completionWindow == null)
                //{
                //    var c = this.Document.GetCharAt(offset - 2);
                //    if (c != ' ' && c != '\t' )
                //    {
                //        AppCore.Logger.Error(c.ToString());
                //        return;
                //    }
                //}
                HighlightingType? higType = null;

                if (offset > 0)
                {
                    var leftOffset = offset -= 1;
                    if (this.Editor.OffSetIsHiglig(HighlightingType.FilePath, leftOffset))
                    {
                        TryCloseCompletionWindow();
                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.Curlybraces, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.Digits, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.Comment, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.CommentMarkerSetHackUndone, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.CommentMarkerSetTodo, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.MethodCall, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                }
                if (this.Editor.OffSetIsHiglig(HighlightingType.Keywords, offset))
                {
                    higType = HighlightingType.Keywords;
                }
                else if (this.Editor.OffSetIsHiglig(HighlightingType.Keywords2, offset))
                {
                    higType = HighlightingType.Keywords2;
                }
                else if (this.Editor.OffSetIsHiglig(HighlightingType.String, offset) && !this.Editor.OffSetIsHiglig(HighlightingType.FilePath, offset))
                {
                    higType = HighlightingType.String;
                }
                else if (this.Editor.OffSetIsHiglig(HighlightingType.GGenObject, offset))
                {
                    higType = HighlightingType.GGenObject;
                }
                int startOffSet = 0;
                int endOffSet = 0;
                if (e.Text == " " && completionWindow == null)
                {
                    TryCloseCompletionWindow(); return;
                }

                List<CodeCompletionData> datas = new List<CodeCompletionData>();
                datas = AppSetting.Instance.EditConfig.CompletionDatas.FindAll(it => it.CodeCompletScriptType == CodeCompletScriptType.Nut);
                datas.Sort((a, b) => a.Text.CompareTo(b.Text));
                // Open code completion after the user has pressed dot:
                if (completionWindow == null && datas != null)
                {
                    if (higType == null)
                    {
                        if (e.Text == ".")
                        {
                            startOffSet = endOffSet = this.TextArea.Caret.Offset + 1;
                        }
                        else
                        {
                            startOffSet = endOffSet = this.TextArea.Caret.Offset;
                            startOffSet -= 1;
                        }
                    }
                    else
                    {
                        var section = this.Editor.GetHigSection(higType.Value, offset);
                        startOffSet = section.Offset;
                        endOffSet = section.EndOffset;
                    }

                    completionWindow = new WindowCompletion(this.Editor, this.TextArea, this.FileType, startOffSet, endOffSet);
                    IList<CodeCompletionData> data = completionWindow.CompletionList.CompletionData;

                    data.AddRange(datas.ToArray());
                    this.Editor.CodeCompletionIsOpen = true;
                    completionWindow.Show();
                    completionWindow.Closed += delegate
                    {
                        this.Editor.CodeCompletionIsOpen = false;
                        completionWindow = null;
                        NewText = "";
                    };
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCodeCompletion.ShowCompletionCodeWindow");
            }
        }

        internal override void CompletionCode(string text)
        {
            try
            {
                int offset = this.Editor.TextArea.Caret.Offset;

                if (this.Editor.OffSetIsHiglig(HighlightingType.Section, offset) || this.Editor.OffSetIsHiglig(HighlightingType.SectionEnd, offset))
                {
                    //是节高亮
                }
                else if (this.Editor.OffSetIsHiglig(HighlightingType.String, offset))
                {
                    //是字符串
                }
                else
                {
                    //不是指定高亮
                    if (text == "'")
                    {
                        this.Editor.Document.Insert(offset, "'");
                        this.TextArea.Caret.Offset -= 1;
                    }
                    else if (text == "[")
                    {
                        //判断右侧是不是]
                        if (offset + 1 <= Document.TextLength && Document.GetText(offset, 1) == "]")
                        {
                        }
                        else
                        {
                            this.Document.Insert(offset, "]");
                            this.TextArea.Caret.Offset -= 1;
                        }
                    }
                    else if (text == "{")
                    {
                        this.Document.Insert(offset, "}");
                        this.TextArea.Caret.Offset -= 1;
                    }
                    else if (text == "\"")
                    {
                        this.Document.Insert(offset, "\"");
                        this.TextArea.Caret.Offset -= 1;
                    }
                    else if (text == "(")
                    {
                        this.Document.Insert(offset, ")");
                        this.TextArea.Caret.Offset -= 1;
                    }
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCodeCompletion.CompletionCode");
            }
        }
    }
}