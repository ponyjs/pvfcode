using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;

using Nito.AsyncEx;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels.DocumentFolder.BackgroundRenderers;
using PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys;

using System;
using System.Collections.Generic;
using System.Linq;

using System.Threading.Tasks;
using System.Windows;

namespace PvfCode.ViewModels.DocumentFolder.Foldings
{
    /// <summary>
    /// 折叠策略 基础类
    /// </summary>
    public class FoldingStrategyBase : IDisposable
    {
        public FoldingManager Manager { get; set; }
        public readonly TextEditorBase TextEditor;
        private readonly PvfFileType? FileType;

        /// <summary>
        /// 内部包含 行号 标签名 用于代码转换名称提示工具调用 倒序存放
        /// </summary>
        public Dictionary<int, string> lineNumberSectionDic { get; set; }

        /// <summary>
        /// 高亮数据存放 Dictionary<行号,Dictionary<高亮类型,文本>>
        /// </summary>
        public Dictionary<int, KeyValuePair<string, string>> HigSectionDic { get; set; }

        public FoldingStrategyBase(TextEditorBase textEditorBase, PvfFileType? pvfFileType)
        {
            HigSectionDic = new();
            lineNumberSectionDic = new Dictionary<int, string>();
            this.OpeningBrace = '{';
            this.ClosingBrace = '}';
            this.FileType = pvfFileType;
            this.TextEditor = textEditorBase;
            Init();
        }

        private async void Init()
        {
            try
            {
                if (TextEditor == null || TextEditor.Document == null)
                {
                    await Task.Run(() => ServiceCloud.Instance.DesktopErrorMessage($"初始化折叠错误：TextEditor.Document是Null FileType:{this.FileType}", Application.ResourceAssembly.GetName().Version.ToString()));
                    return;
                }
                Manager = new FoldingManager(this.TextEditor.Document);
                TextEditor.TextArea.IndentationStrategy = new ICSharpCode.AvalonEdit.Indentation.DefaultIndentationStrategy();
                Manager = FoldingManager.Install(this.TextEditor.TextArea);
                if (AppSetting.Instance.EditConfig.UseFoldingGuideLines)//启用折叠引导线
                {
                    TextEditor.TextArea.TextView.BackgroundRenderers.Add(new FoldingGuideLines(Manager, this.TextEditor.GetVisibleOffset));
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "初始化折叠管理器异常");
            }
        }

        private readonly AsyncLock _mutex2 = new AsyncLock();

        /// <summary>
        /// 更新折叠
        /// </summary>
        /// <returns></returns>
        public async Task UpdateFoldings()
        {
            try
            {
                List<NewFolding> foldings = null;

                // 在锁内完成折叠计算，但不调用 UI 操作
                using (await _mutex2.LockAsync())
                {
                    if (this.FileType == null) return;
                    if (this.FileType.Value == PvfFileType.lst && !AppSetting.Instance.PvfConfig.LstFileUseScriptFile.Contains(this.TextEditor.PvfFile.FileName))
                    {
                        return;
                    }
                    switch (this.FileType.Value)
                    {
                        case PvfFileType.txt:
                        case PvfFileType.str:
                        case PvfFileType.bin:
                        case PvfFileType.lst:

                            return;

                        case PvfFileType.nut:
                            foldings = await BraceCreateFoldingList();
                            break;

                        case PvfFileType.ani:
                            foldings = await AniCreateFoldingList();
                            break;

                        default:

                            foldings = await ScriptCreateFoldingList();
                            break;
                    }
                }

                // 释放锁后再调用 UI 操作，避免死锁
                if (foldings != null && this.Manager != null)
                {
                    await App.Current.Dispatcher.InvokeAsync(() =>
                    {
                        this.Manager?.UpdateFoldings(foldings, -1);
                    });
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "更新折叠异常.UpdateFoldings");
            }
        }

        /// <summary>
        /// 创建脚本文件折叠点
        /// </summary>
        /// <returns></returns>
        private async Task<List<NewFolding>> ScriptCreateFoldingList()
        {
            List<NewFolding> newFoldings = new List<NewFolding>();

            try
            {
                if (this.TextEditor == null) return newFoldings;
                if (this.TextEditor.Document == null) return newFoldings;
                if (this.TextEditor.Document.Text == null) return newFoldings;

                lineNumberSectionDic = new Dictionary<int, string>();
                HigSectionDic = new Dictionary<int, KeyValuePair<string, string>>();
                Dictionary<string, ScriptSectionTemp> log = new();
                string startName = "Section";
                string endName = "SectionEnd";

                var hig = TextEditor.SyntaxHighlighting;
                var text = this.TextEditor.Document.Text;
                if (hig == null || string.IsNullOrEmpty(text)) return newFoldings;

                await Task.Run(() =>
                {
                    int errId = 0;
                    try
                    {
                        errId = 1;
                        TextDocument document = new TextDocument();
                        document.Text = text;
                        errId = 2;

                        var highlighter = new ICSharpCode.AvalonEdit.Highlighting.DocumentHighlighter(document, hig);
                        errId = 3;

                        if (highlighter == null) return;
                        string? currentSectionName = null;
                        foreach (var line in document.Lines)
                        {
                            if (line.Length == 0) continue;

                            var higLine = highlighter.HighlightLine(line.LineNumber);
                            if (higLine == null || higLine.Sections == null) continue;

                            var sections = higLine.Sections;
                            if (sections.Count == 0) continue;
                            var section0 = sections[0];
                            foreach (var section in sections)
                            {
                                errId = 4;

                                var colorName = section.Color.Name;
                                errId = 5;

                                if (colorName == startName)
                                {
                                    //取得节字符串
                                    var sectionText = document.GetText(section);
                                    errId = 6;

                                    if (string.IsNullOrEmpty(sectionText)) continue;
                                    if (log.TryGetValue(sectionText, out var val))
                                    {
                                        if (val.ValueCount > 2)
                                        {
                                            //没有结束标签的 值行大于2则折叠
                                            var folding = new NewFolding
                                            {
                                                StartOffset = val.HigLine.Offset + val.HigLine.Length,

                                                EndOffset = val.EndDocumentLine.Offset + val.EndDocumentLine.Length,

                                                DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding,
                                            };
                                            //folding.GuideLine = new GuideLine(textView, folding);
                                            newFoldings.Add(folding);
                                        }
                                        log.Remove(sectionText);
                                    }
                                    errId = 7;

                                    log.Add(sectionText, new(section, 0));
                                    if (!lineNumberSectionDic.ContainsKey(line.LineNumber))
                                    {
                                        
                                        lineNumberSectionDic.Add(line.LineNumber, sectionText);
                                    }
                                    errId = 8;

                                    currentSectionName = sectionText;
                                }
                                else if (colorName == endName)
                                {
                                    errId = 9;

                                    var sectionText = document.GetText(section);
                                    errId = 10;

                                    if (string.IsNullOrEmpty(sectionText)) continue;

                                    var key = sectionText.Remove(1, 1);
                                    errId = 11;

                                    if (log.TryGetValue(key,out var startSection))
                                    {
                                        if (startSection != null)
                                        {
                                            errId = 12;
                                            var folding = new NewFolding
                                            {
                                                StartOffset = startSection.HigLine.Offset + startSection.HigLine.Length,

                                                EndOffset = section.Offset + section.Length,

                                                DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding,
                                            };
                                            newFoldings.Add(folding);
                                        }
                                        log.Remove(key);
                                    }
                                    currentSectionName = null;
                                }
                            }
                            errId = 13;

                            if (section0.Color.Name != SectionFlag && section0.Color.Name != endName)
                            {

                                if (currentSectionName != null)
                                {
                                    errId = 14;

                                    if (log.TryGetValue(currentSectionName, out var val))
                                    {
                                        errId = 15;
                                        val.ValueCount++;
                                        val.EndDocumentLine = line;
                                        errId = 16;


                                    }
                                }
                            }
                            errId = 17;

                            if (sections != null && sections.Count > 0)
                            {
                                errId = 18;



                                if (!this.HigSectionDic.ContainsKey(line.LineNumber))
                                {
                                    var sect = sections[0];
                                    errId = 19;
                                    var name = sect.Color.Name;
                                    if (name == "Section" || name == "String")
                                    {
                                        errId = 20;

                                        var text = document.GetText(sect);
                                        if (!string.IsNullOrEmpty(text))
                                        {
                                            this.HigSectionDic.Add(line.LineNumber, new KeyValuePair<string, string>(name, text));
                                        }
                                    }
                                    errId = 20;

                                }
                            }
                        }
                        errId = 21;
                        foreach (var item in log.Where(it => it.Value.ValueCount > 2).Select(it => it.Value))
                        {
                            //没有结束标签的 值行大于2则折叠
                            var folding = new NewFolding
                            {
                                StartOffset = item.HigLine.Offset + item.HigLine.Length,

                                EndOffset = item.EndDocumentLine.Offset + item.EndDocumentLine.Length,

                                DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding,
                            };
                            //folding.GuideLine = new GuideLine(textView, folding);
                            newFoldings.Add(folding);
                        }
                        errId = 22;

                        newFoldings.Sort((a, b) => a.StartOffset.CompareTo(b.StartOffset));
                        errId = 23;

                        //降序存放 方便调用
                        if (lineNumberSectionDic != null && lineNumberSectionDic.Count > 0)
                        {
                            lineNumberSectionDic = lineNumberSectionDic.OrderByDescending(p => p.Key).ToDictionary(p => p.Key, o => o.Value);
                        }
                        if (HigSectionDic != null && HigSectionDic.Count > 0)
                        {
                            HigSectionDic = HigSectionDic.OrderByDescending(p => p.Key).ToDictionary(p => p.Key, o => o.Value);
                        }
                        errId = 24;


                    }
                    catch (Exception ex)
                    {
                        AppCore.Logger.ErrorUploadDialog(ex, "更新折叠内部任务发生错误 ErrId:"+errId);
                    }
                });
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "更新折叠时发生错误");

                return new List<NewFolding>();
            }

            return newFoldings;
        }

        private class ScriptSectionTemp
        {
            public ScriptSectionTemp(HighlightedSection section, int ValueAndCount)
            {
                this.HigLine = section;
                this.ValueCount = ValueAndCount;
            }

            public HighlightedSection HigLine { get; set; }
            public int ValueCount { get; set; }
            public DocumentLine? EndDocumentLine { get; set; }
        }

        private async Task<List<NewFolding>> AniCreateFoldingList()
        {
            try
            {
                List<NewFolding> newFoldings = new List<NewFolding>();
                Dictionary<string, HighlightedSection> log = new();
                var hig = TextEditor.SyntaxHighlighting;
                string aniKey = "FRAME";
                string startName = "Section";
                string text = this.TextEditor.Text;
                await Task.Run(() =>
                {
                    try
                    {
                        HighlightedSection startSection = null;
                        TextDocument document = new TextDocument();
                        document.Text = text;

                        var highlighter = new ICSharpCode.AvalonEdit.Highlighting.DocumentHighlighter(document, hig);

                        foreach (var line in document.Lines)
                        {
                            var higLine = highlighter.HighlightLine(line.LineNumber);
                            if (higLine != null && higLine.Sections != null && higLine.Sections != null)
                            {
                                foreach (var section in higLine.Sections)
                                {
                                    if (section.Color.Name == startName)
                                    {
                                        var sectionText = document.GetText(section);
                                        if (sectionText.Contains(aniKey) && sectionText.Length > 7 && !sectionText.Contains(" "))
                                        {
                                            if (startSection != null)
                                            {
                                                newFoldings.Add(new NewFolding
                                                {
                                                    StartOffset = startSection.Offset + startSection.Length,
                                                    EndOffset = line.PreviousLine.EndOffset,
                                                    DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding
                                                });
                                            }
                                            startSection = section;
                                        }
                                    }
                                }
                            }
                            if (startSection != null)
                            {
                                if (line.LineNumber == document.Lines.Count)//最后一行了
                                {
                                    if (startSection != null)
                                    {
                                        newFoldings.Add(new NewFolding
                                        {
                                            StartOffset = startSection.Offset + startSection.Length,
                                            EndOffset = line.EndOffset,
                                            DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding
                                        });
                                    }
                                }
                            }
                        }
                        newFoldings.Sort((a, b) => a.StartOffset.CompareTo(b.StartOffset));
                    }
                    catch (Exception ex)
                    {
                        AppCore.Logger.ErrorUploadDialog(ex, "创建ani折叠内部异常");
                    }
                });

                return newFoldings;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "创建ani折叠");

                return new List<NewFolding>();
            }
        }

        /// <summary>
        /// Gets/Sets the opening brace. The default value is '{'.
        /// </summary>
        public char OpeningBrace { get; set; }

        /// <summary>
        /// Gets/Sets the closing brace. The default value is '}'.
        /// </summary>
        public char ClosingBrace { get; set; }

        private async Task<List<NewFolding>> BraceCreateFoldingList()
        {
            try
            {
                List<NewFolding> newFoldings = new List<NewFolding>();
                var text = this.TextEditor.Document.Text;
                await Task.Run(() =>
                {
                    try
                    {
                        TextDocument document = new TextDocument();
                        document.Text = text;

                        Stack<int> startOffsets = new Stack<int>();
                        int lastNewLineOffset = 0;
                        char openingBrace = this.OpeningBrace;
                        char closingBrace = this.ClosingBrace;
                        for (int i = 0; i < document.TextLength; i++)
                        {
                            char c = document.GetCharAt(i);
                            if (c == openingBrace)
                            {
                                startOffsets.Push(i);
                            }
                            else if (c == closingBrace && startOffsets.Count > 0)
                            {
                                int startOffset = startOffsets.Pop();
                                // don't fold if opening and closing brace are on the same line
                                if (startOffset < lastNewLineOffset)
                                {
                                    newFoldings.Add(new NewFolding(startOffset, i + 1)
                                    {
                                        DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding
                                    });
                                }
                            }
                            else if (c == '\n' || c == '\r')
                            {
                                lastNewLineOffset = i + 1;
                            }
                        }
                        newFoldings.Sort((a, b) => a.StartOffset.CompareTo(b.StartOffset));
                    }
                    catch (Exception ex)
                    {
                        AppCore.Logger.ErrorUploadDialog(ex, "创建花括号折叠内部异常");
                    }
                });

                return newFoldings;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "创建花括号折叠");

                return new List<NewFolding>();
            }
        }

        private async Task<List<NewFolding>> CreateLstFolding()
        {
            List<NewFolding> newFoldings = new List<NewFolding>();
            var text = this.TextEditor.Document.Text;
            await Task.Run(() =>
            {
                try
                {
                    TextDocument document = new TextDocument();
                    document.Text = text;

                    Stack<int> startOffsets = new Stack<int>();
                    int lastNewLineOffset = 0;
                    char openingBrace = this.OpeningBrace;
                    char closingBrace = this.ClosingBrace;
                    for (int i = 0; i < document.TextLength; i++)
                    {
                        char c = document.GetCharAt(i);
                        if (c == openingBrace)
                        {
                            startOffsets.Push(i);
                        }
                        else if (c == closingBrace && startOffsets.Count > 0)
                        {
                            int startOffset = startOffsets.Pop();
                            // don't fold if opening and closing brace are on the same line
                            if (startOffset < lastNewLineOffset)
                            {
                                newFoldings.Add(new NewFolding(startOffset, i + 1)
                                {
                                    DefaultClosed = AppSetting.Instance.EditConfig.UseAutoCodeFolding
                                });
                            }
                        }
                        else if (c == '\n' || c == '\r')
                        {
                            lastNewLineOffset = i + 1;
                        }
                    }
                    newFoldings.Sort((a, b) => a.StartOffset.CompareTo(b.StartOffset));
                }
                catch (Exception ex)
                {
                    AppCore.Logger.ErrorUploadDialog(ex, "创建花括号折叠内部异常");
                }
            });

            return newFoldings;
        }

        private const string SectionFlag = "Section";

        private void GetSectionList(TextDocument document, DocumentHighlighter highlighter)
        {
            FoldingScriptSection section = null;
            foreach (var line in document.Lines)
            {
                if (line.Length == 0) continue;
                var higLine = highlighter.HighlightLine(line.LineNumber);
                if (higLine == null || higLine.Sections == null) continue;
                var sections = higLine.Sections;
                if (sections[0].Color.Name == SectionFlag)
                {
                }
                else if (section != null)
                {
                    section.Child.Add(new TextSegment() { StartOffset = line.Offset, Length = line.Length });
                }
            }
        }

        private bool FindEndSection(TextDocument document, IList<DocumentLine> lines, DocumentHighlighter highlighter, int startLine, string sectionName, out int lineNumber)
        {
            lineNumber = -1;
            string endSectionName = sectionName.Insert(1, "/");
            for (int i = startLine + 1; i < lines.Count; i++)
            {
                var higLine = highlighter.HighlightLine(i);
                if (higLine == null || higLine.Sections == null) continue;
                var sections = higLine.Sections;
                if (sections == null || sections.Count == 0) return false;
                var section = sections[0];
                if (section.Color.Name == SectionFlag)
                {
                    string sectionText = document.GetText(section);
                    if (sectionText == sectionName)
                    {
                        return false;
                    }
                    else if (sectionText == endSectionName)
                    {
                        lineNumber = i;
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 清空折叠
        /// </summary>
        public void Clear()
        {
            try
            {
                HigSectionDic?.Clear();
                lineNumberSectionDic?.Clear();
                Manager?.Clear();
                if (Manager != null)
                {
                    FoldingManager.Uninstall(this.Manager);
                    if (TextEditor != null)
                    {
                        foreach (var item in TextEditor.TextArea.TextView.BackgroundRenderers.ToArray())
                        {
                            if (item is FoldingGuideLines)
                            {
                                TextEditor.TextArea.TextView.BackgroundRenderers.Remove(item);
                            }
                        }
                    }
                    Manager = null;
                    Init();
                }
            }
            catch (Exception)
            {
                //AppCore.Logger.ErrorUploadDialog(ex, "FoldingStrategyBase.Clear");
            }
        }

        public void Dispose()
        {
            HigSectionDic = null;
            lineNumberSectionDic = null;
            Manager?.Clear();
            if (Manager != null)
            {
                FoldingManager.Uninstall(this.Manager);
                try
                {
                    if (this.TextEditor != null)
                    {
                        foreach (var item in TextEditor.TextArea.TextView.BackgroundRenderers.ToArray())
                        {
                            if (item is FoldingGuideLines)
                            {
                                TextEditor.TextArea.TextView.BackgroundRenderers.Remove(item);
                            }
                        }
                    }
                }
                catch (Exception)
                {
                }

                Manager = null;
            }
        }
    }
}