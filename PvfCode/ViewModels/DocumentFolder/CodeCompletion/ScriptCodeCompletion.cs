using PvfCode.Controls.TextEditorFolder;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.CodeCompletionModels;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// 脚本文件自动完成
    /// </summary>
    internal class ScriptCodeCompletion : ScriptCodeCompletionBase
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="editor"></param>
        /// <param name="fileType"></param>
        public ScriptCodeCompletion(TextEditorBase editor, PvfFileType? fileType) : base(editor, fileType)
        {
            BanClosedTheChars.Add(' ');
            BanClosedTheChars.Add('`');
            BanClosedTheChars.Add('[');
            BanClosedTheChars.Add(']');
            BanClosedTheChars.Add('/');
        }

        internal override void ShowCompletionCodeWindow(TextCompositionEventArgs e)
        {
            try
            {
                //return;
                int offset = this.Editor.TextArea.Caret.Offset;

                var sections = this.Editor.GetHigSections(offset);

                HighlightingType? higType = null;
                //优化确认是否为高亮字符串的效率！
                if (offset > 0)
                {
                    var leftOffset = offset -= 1;
                    if (this.Editor.OffSetIsHiglig(HighlightingType.FilePath, sections, leftOffset))
                    {
                        TryCloseCompletionWindow();
                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.Curlybraces, sections, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.Digits, sections, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.Comment, sections, leftOffset))
                    {
                        TryCloseCompletionWindow();

                        return;
                    }
                }
                // Open code completion after the user has pressed dot:
                bool winIsNull = completionWindow == null || (PresentationSource.FromVisual(this.completionWindow) == null);

                if (winIsNull)
                {
                    //if (offset > 0)
                    //{
                    //    //在左侧有内容时不进行智能提示！！！
                    //    var line = Document.GetLineByOffset(offset);
                    //    if (offset-1 != )
                    //    {
                    //    }
                    //    string text = Editor.Document.GetText(offset - 1, 1);
                    //    if (text != "[" || text!= "/")
                    //    {
                    //        return;
                    //    }

                    //}
                    if (this.Editor.OffSetIsHiglig(HighlightingType.Section, sections, offset))
                    {
                        higType = HighlightingType.Section;
                        if (offset > 0)
                        {
                            string text = Editor.Document.GetText(offset - 1, 1);
                            if (text != "[")
                            {
                                return;
                            }
                        }
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.SectionEnd, sections, offset))
                    {
                        higType = HighlightingType.SectionEnd;
                        if (offset > 0)
                        {
                            string text = Editor.Document.GetText(offset - 1, 1);
                            if (text != "[" || text != "/")
                            {
                                return;
                            }
                        }
                    }
                    else if (this.Editor.OffSetIsHiglig(HighlightingType.String, sections, offset))
                    {
                        higType = HighlightingType.String;
                        if (offset > 0)
                        {
                            string text = Editor.Document.GetText(offset - 1, 1);
                            if (text != "`")
                            {
                                return;
                            }
                        }
                    }

                    int startOffSet = 0;
                    int endOffSet = 0;
                    if (e.Text == " " && completionWindow == null)
                    {
                        return;
                    }

                    if (completionWindow == null && !AppSetting.Instance.EditConfig.CompletionDatas.Any(it => it.Text.Contains(e.Text)))
                    {
                        return;
                    }
                    //
                    var datas = AppSetting.Instance.EditConfig.CompletionDatas.FindAll(it => it.CodeCompletScriptType == CodeCompletScriptType.Script);
                    datas.Sort((a, b) => a.Text.CompareTo(b.Text));
                    //return;

                    if (higType == null)
                    {
                        startOffSet = endOffSet = this.TextArea.Caret.Offset;
                        startOffSet -= 1;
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
                    };
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "ScriptCodeCompletion.ShowCompletionCodeWindow");
            }
        }

        internal override void CompletionCode(string text)
        {
            try
            {
                int offset = this.Editor.TextArea.Caret.Offset;

                //if (this.Editor.OffSetIsHiglig(HighlightingType.Section, offset) || this.Editor.OffSetIsHiglig(HighlightingType.SectionEnd, offset))
                //{
                //    //是节高亮
                //}
                //else if (this.Editor.OffSetIsHiglig(HighlightingType.String, offset))
                //{
                //    //是字符串
                //}
                //else
                //{
                //}
                //不是指定高亮
                if (text == "`")
                {
                    this.Editor.Document.Insert(offset, "`");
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
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "ScriptCodeCompletion.CompletionCode");
            }
        }
    }
}