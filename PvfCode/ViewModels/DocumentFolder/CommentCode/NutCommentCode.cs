using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.Highlighting;
using System.Collections.Generic;
using System.Linq;

namespace PvfCode.ViewModels.DocumentFolder.CommentCode
{
    /// <summary>
    /// NUT注释
    /// </summary>
    internal class NutCommentCode
    {
        private const string CommentHightName = "Comment";
        private readonly IHighlighter Highlighter;
        private readonly TextEditLib.TextEdit Editor;

        private TextDocument Document
        {
            get { return Editor.Document; }
        }

        public NutCommentCode(IHighlighter highlighter, TextEditLib.TextEdit editor)
        {
            this.Highlighter = highlighter;
            this.Editor = editor;
        }

        internal void CommentCode()
        {
            try
            {
                if (this.IsSelected(out var selection))
                {
                    if (selection.IsMultiline)//是否行多选
                    {
                        MultLineCommentCode(selection);
                    }
                    else
                    {
                        var offset1 = Editor.Document.GetOffset(selection.StartPosition.Location);
                        var offset2 = Editor.Document.GetOffset(selection.EndPosition.Location);
                        //确定哪个才是开头
                        int startOffset = offset1 > offset2 ? offset2 : offset1;
                        int endOffset = offset1 > offset2 ? offset1 : offset2;
                        //确定已选中的段落全是注释
                        var sections = this.Editor.GetCarteHighlightedSections();
                        foreach (var section in sections)
                        {
                            //确认选中区域是当前所有注释区域
                            if (section.Color.Name == CommentHightName)
                            {
                                //清除折叠

                                if (section.Offset == startOffset && section.Length == selection.Length)
                                {
                                    string sectionText = Document.GetText(section);

                                    if (sectionText.Substring(0, 2) == "/*")
                                    {
                                        sectionText = sectionText.Substring(2, sectionText.Length - 2);
                                        sectionText = sectionText.Substring(0, sectionText.Length - 1);
                                        this.Document.Replace(section, sectionText);
                                    }
                                    else if (sectionText.Substring(0, 2) == "//")
                                    {
                                        this.Document.Replace(section, sectionText.Substring(2, sectionText.Length - 2));
                                    }
                                    return;
                                }
                            }
                        }

                        this.Editor.Document.Insert(startOffset, "/*");
                        this.Editor.Document.Insert(endOffset + 2, "*/");
                    }
                    //this.Editor.TextArea.ClearSelection();
                }
                else
                {
                    var documentLine = this.Editor.GetCaretDocumentLine();
                    if (documentLine == null)
                    {
                        return;
                    }
                    var sections = this.Editor.GetCarteHighlightedSections();
                    if (sections.Count > 0)
                    {
                        if (LineAllSectionIsInComment(documentLine.LineNumber))//行全部注释 清除
                        {
                            ClearLineCommentCode();
                            return;
                        }
                    }
                    //添加单行注释
                    var text = Document.GetText(documentLine.Offset, documentLine.Length);
                    if (!string.IsNullOrEmpty(text))
                    {
                        this.Editor.Document.Insert(documentLine.Offset, "//");
                    }
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCommentCode.CommentCode");
            }
        }

        /// <summary>
        /// 多行注释
        /// </summary>
        private void MultLineCommentCode(Selection selection)
        {
            try
            {
                //取得
                var seg = selection.Segments.ToList()[0];

                int startOffset = seg.StartOffset;
                int endOffset = seg.EndOffset;
                int startNumber = Document.GetLineByOffset(startOffset).LineNumber;
                int endNumber = Document.GetLineByOffset(endOffset).LineNumber;

                if (CheckMultLineIsInAllComment(startOffset, endOffset, startNumber, endNumber))
                {
                    //如果全是注释 则取消注释
                }
                else
                {
                    //检测有多少行
                    var allNumber = endNumber - startNumber - 1;
                    if (allNumber < 10)
                    {
                    }
                    this.Editor.Document.Insert(startOffset, "/*");
                    this.Editor.Document.Insert(endOffset + 2, "*/");

                    //为每一行添加注释
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCommentCode.MultLineCommentCode");
            }
        }

        /// <summary>
        /// 检查多行是否全是注释
        /// </summary>
        /// <returns></returns>
        private bool CheckMultLineIsInAllComment(int startOffset, int endOffSet, int startNumber, int endNumber)
        {
            try
            {
                var hig = this.Highlighter;
                List<HighlightedSection> sections = new List<HighlightedSection>();
                for (int i = startNumber; i < endNumber + 1; i++)
                {
                    var higLine = hig.HighlightLine(i);

                    //只要存在不是高亮行的都不是全部注释了的

                    if (higLine == null || higLine.Sections.Count == 0)
                    {
                        return false;
                    }
                    sections.AddRange(higLine.Sections);
                }
                if (sections.Count == 0)
                {
                    return false;
                }
                if (sections[0].Offset != startOffset)
                {
                    return false;
                }
                var allComment = sections.Any(it => it.Color.Name == CommentHightName);
                if (allComment) return true;
                return false;
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCommentCode.MultLineCommentCode");
                return false;
            }
        }

        /// <summary>
        /// 行所有高亮段落都注释了
        /// </summary>
        /// <param name="editor"></param>
        /// <param name="documentLineNumber"></param>
        /// <returns></returns>
        public bool LineAllSectionIsInComment(int documentLineNumber)
        {
            try
            {
                IHighlighter highlighter = (IHighlighter)Editor.TextArea.GetService(typeof(IHighlighter));
                var highlightLine = highlighter.HighlightLine(documentLineNumber);
                if (highlighter == null) return false;
                return !highlightLine.Sections.Any(it => it.Color.Name != CommentHightName);
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 清除单行注释
        /// </summary>
        private void ClearLineCommentCode()
        {
            try
            {
                var sections = this.Editor.GetCarteHighlightedSections();
                if (sections.Count > 0)
                {
                    var document = this.Document;
                    foreach (var section in sections)
                    {
                        if (section.Color.Name == "Comment")
                        {
                            var text = document.GetText(section);
                            if (text.Length >= 2)
                            {
                                if (text.Substring(0, 2) == "//")
                                {
                                    this.Editor.Document.Replace(section, text.Substring(2, text.Length - 2));
                                }
                                else if (text.Substring(0, 2) == "/*")
                                {
                                    text = text.Substring(2, text.Length - 2);
                                    text = text.Substring(0, text.Length - 2);
                                    this.Editor.Document.Replace(section, text);
                                }
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCommentCode.ClearLineCommentCode");
            }
        }

        //是否选中文本
        private bool IsSelected(out Selection selection)
        {
            try
            {
                selection = this.Editor.TextArea.Selection;
                return selection.Length > 0;
            }
            catch (System.Exception ex)
            {
                selection = null;
                AppCore.Logger.ErrorUploadDialog(ex, "NutCommentCode.IsSelected");
                return false;
            }
        }

        /// <summary>
        /// 清除注释
        /// </summary>
        public void ClearCommentCode()
        {
            try
            {
                if (this.IsSelected(out var selection))
                {
                    selection.ReplaceSelectionWithText(selection.GetText().Replace("//", null).Replace("/*", null).Replace("*/", null));
                }
                else
                {
                    ClearLineCommentCode();
                }
            }
            catch (System.Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "NutCommentCode.ClearCommentCode");
            }
        }
    }
}