using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.CommentHoverTooltip;
using PvfCode.ViewModels.DocumentFolder.LinkFolder;
using System;
using System.Collections.Generic;

using System.Text.RegularExpressions;
using System.Windows.Documents;
using System.Windows.Input;

namespace PvfCode.ViewModels.DocumentFolder.VisualLineElementGenerators
{
    /// <summary>
    /// 脚本文件翻译 线条构造器
    /// </summary>
    public class ScriptCommentLineGenerator : VisualLineElementGenerator, IDisposable
    {
        private readonly DocumentHighlighter Hig;
        private readonly TextEditorBase Editor;
        private const string SectionEndFlag = "SectionEnd";
        private const string SectionFlag = "Section";
        private const string StringFlag = "String";
        private readonly PvfFile File;
        private readonly PvfFileType FileType;
        private readonly bool IsRegularLstFile;

        private readonly FilePathLinkGoToDocumentPathDelegate FilePathGoToDocument;

        // 缓存高亮结果，避免重复调用
        private int _cachedLineNumber = -1;
        // 当前行中需要生成注释或路径元素的高亮区间，按起点排序。
        private List<HighlightedSection> _cachedCommentSections;
        private readonly Dictionary<int, LstPathSegmentCacheEntry> _lstPathSegmentCache = new();

        public ScriptCommentLineGenerator(TextEditorBase editorBase, DocumentHighlighter highlighter, PvfFile file)
        {
            this.File = file;
            this.FileType = file.FileType;
            IsRegularLstFile = file.FileType == PvfFileType.lst && !AppSetting.Instance.PvfConfig.LstFileUseScriptFile.Contains(file.FileName);
            this.Hig = highlighter;
            this.Editor = editorBase;
            FilePathGoToDocument = new FilePathLinkGoToDocumentPathDelegate(FilePathLinkGoToFilePath);

            // 监听文档变化以清除高亮缓存
            if (editorBase.Document != null)
            {
                editorBase.Document.Changed += Document_Changed;
            }
        }

        private void Document_Changed(object sender, DocumentChangeEventArgs e)
        {
            // 文档变化时清除高亮缓存
            _cachedLineNumber = -1;
            _cachedCommentSections = null;
            _lstPathSegmentCache.Clear();
        }

        /// <summary>
        /// 根据行号取得注释使用的高亮区间，并缓存当前行的筛选结果。
        /// </summary>
        /// <param name="line">要绘制的文档行。</param>
        /// <returns>按起点排序的标签、结束标签和字符串区间。</returns>
        private List<HighlightedSection> GetCommentSections(DocumentLine line)
        {
            if (_cachedLineNumber == line.LineNumber && _cachedCommentSections != null)
            {
                return _cachedCommentSections;
            }

            // 保留高亮器返回的顺序，包含在同一起点的区间仍按原顺序处理。
            var sections = new List<HighlightedSection>();
            foreach (var section in Hig.HighlightLine(line.LineNumber).Sections)
            {
                if (section.Color.Name is SectionFlag or SectionEndFlag or StringFlag)
                {
                    sections.Add(section);
                }
            }

            _cachedLineNumber = line.LineNumber;
            _cachedCommentSections = sections;
            if (line.Length >= 2000)
            {
                System.Diagnostics.Debug.WriteLine($"脚本第 {line.LineNumber} 行共 {line.Length} 字符，缓存 {sections.Count} 个注释区间。");
            }
            return sections;
        }

        /// <summary>
        /// 查找起点不小于指定偏移的第一个区间，查不到时返回区间数。
        /// </summary>
        private static int FindFirstSection(List<HighlightedSection> sections, int offset)
        {
            // 搜索区间的起点和排除在外的终点。
            int start = 0;
            int end = sections.Count;
            while (start < end)
            {
                // 中点对应待比较的区间。
                int middle = start + (end - start) / 2;
                if (sections[middle].Offset < offset)
                {
                    start = middle + 1;
                }
                else
                {
                    end = middle;
                }
            }
            System.Diagnostics.Debug.Assert(start == sections.Count || sections[start].Offset >= offset);
            return start;
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            var line = this.CurrentContext.Document.GetLineByOffset(offset);
            if (CurrentContext.TextView.GetLineIsCollapsed(line.LineNumber)) return null;

            if (IsRegularLstFile)
            {
                return ConstructLstFilePathElement(line, offset);
            }

            // 只查看从该偏移开始的候选区间。
            var sections = GetCommentSections(line);
            for (int index = FindFirstSection(sections, offset); index < sections.Count; index++)
            {
                // 同一起点可以存在多个嵌套区间。
                var item = sections[index];
                if (item.Offset != offset) break;

                // 确保长度不超出当前行边界
                int maxLength = line.EndOffset - offset;
                if (item.Length > maxLength || item.Length <= 0)
                {
                    continue; // 跳过无效的section
                }

                switch (item.Color.Name)
                {
                    case StringFlag:
                        string text = this.CurrentContext.Document.GetText(item);
                        if (string.IsNullOrEmpty(System.IO.Path.GetExtension(text.Replace("`", string.Empty))))
                        {
                            return new ScriptCommentVisualLine(CurrentContext.VisualLine, item.Length);
                        }
                        else
                        {
                            //这些文件是脚本文件不是lst弃用文件地址创建 这个写法并不适用于所有类型 但目前是没问题
                            if (AppSetting.Instance.PvfConfig.LstFileUseScriptFile.Contains(this.File.FileName))
                            {
                                return null;
                            }
                            int linkLength = Math.Min(item.Length - 1, maxLength);
                            if (linkLength <= 0) return null;
                            return new FilePathLinkVisualLine(this.File, FilePathGoToDocument, CurrentContext.VisualLine, linkLength);
                        }

                    case SectionEndFlag:
                    case SectionFlag:
                        var linkText = new ScriptCommentVisualLine(CurrentContext.VisualLine, item.Length);
                        return linkText;
                }
            }
            return null;
        }

        public override int GetFirstInterestedOffset(int startOffset)
        {
            //return -1;
            var line = this.CurrentContext.Document.GetLineByOffset(startOffset);
            if (CurrentContext.TextView.GetLineIsCollapsed(line.LineNumber)) return -1;//如果该行已经折叠 则不要绘制

            if (IsRegularLstFile)
            {
                var segment = GetLstPathSegment(line);
                return segment.HasPath && segment.PathOffset >= startOffset ? segment.PathOffset : -1;
            }

            if (line.Length == 0) return -1;

            // 直接定位下一个注释或路径区间。
            var sections = GetCommentSections(line);
            int index = FindFirstSection(sections, startOffset);
            return index < sections.Count ? sections[index].Offset : -1;
        }

        private VisualLineElement ConstructLstFilePathElement(DocumentLine line, int offset)
        {
            var segment = GetLstPathSegment(line);
            if (!segment.HasPath || segment.PathOffset != offset || segment.PathLength <= 0)
            {
                return null;
            }

            return new FilePathLinkVisualLine(this.File, FilePathGoToDocument, CurrentContext.VisualLine, segment.PathLength);
        }

        private LstPathSegmentCacheEntry GetLstPathSegment(DocumentLine line)
        {
            if (_lstPathSegmentCache.TryGetValue(line.Offset, out var cache) && cache.LineLength == line.Length)
            {
                return cache;
            }

            cache = CreateLstPathSegment(line);
            _lstPathSegmentCache[line.Offset] = cache;
            return cache;
        }

        private LstPathSegmentCacheEntry CreateLstPathSegment(DocumentLine line)
        {
            if (line == null || line.Length <= 0)
            {
                return LstPathSegmentCacheEntry.Empty(line?.Length ?? 0);
            }

            var lineText = this.CurrentContext.Document.GetText(line);
            var startIndex = lineText.IndexOf('`');
            if (startIndex < 0)
            {
                return LstPathSegmentCacheEntry.Empty(line.Length);
            }

            var endIndex = lineText.IndexOf('`', startIndex + 1);
            if (endIndex <= startIndex)
            {
                return LstPathSegmentCacheEntry.Empty(line.Length);
            }

            return new LstPathSegmentCacheEntry(line.Length, line.Offset + startIndex, endIndex - startIndex);
        }

        #region 跳转文件

        private void FilePathLinkGoToFilePath(TextSegment textSegment, string? fullPath = null)
        {
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (!isCtrl)
            {
                return;
            }
            if (fullPath != null)
            {
                if (fullPath.Contains(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist").Replace("{0}", string.Empty)))
                {
                    AppCore.ShowMsg(fullPath, true);
                    return;
                }
                ScriptGoToFile(fullPath);

                SelectText(new TextSegment()
                {
                    StartOffset = textSegment.StartOffset + 1,
                    EndOffset = textSegment.EndOffset - 1,
                });
                return;
            }
            string text = this.Editor.Document.GetText(textSegment).Replace("`", "");
            if (string.IsNullOrEmpty(text)) return;

            var pvf = AppCore.ViewModelBase.PVF;
            if (this.File != null && this.File.FileType == PvfFileType.lst)
            {
                //跳转文件
                if (pvf.FindFilePath(text, out string? newFilePath))
                {
                    AppCore.ViewModelBase.RootDocument.AddDocument(newFilePath, true);
                }
                else
                {
                    AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), text));
                }
            }
            else
            {
                if (this.FileType == PvfFileType.nut)
                {
                    text = text.Replace("\"", "");
                    if (!string.IsNullOrEmpty(System.IO.Path.GetExtension(text)))
                    {
                        //是文件路径
                        text = text.ToLower().Replace("\\", "/").Replace("../", string.Empty);
                        if (pvf.FileAny(text))
                        {
                            AppCore.ViewModelBase.RootDocument.AddDocument(text, true);
                        }
                        else
                        {
                            string temp = $"sqr/{text}";

                            if (pvf.FileAny(temp))
                            {
                                text = temp;
                                AppCore.ViewModelBase.RootDocument.AddDocument(text, true);
                            }
                            else
                            {
                                //查找路径
                                if (pvf.FindFilePath(text, out string? newFilePath))
                                {
                                    AppCore.ViewModelBase.RootDocument.AddDocument(newFilePath, true);
                                }
                                else
                                {
                                    AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), text));
                                }
                            }
                        }
                    }
                    else
                    {
                        //this.Focusable = false;

                        //ToolTip.IsOpen = true;
                        //翻译？
                    }
                }
                else
                {
                    //是文件路径
                    ScriptGoToFile(text);
                }
                //seg.StartOffset
            }
            SelectText(new TextSegment()
            {
                StartOffset = textSegment.StartOffset + 1,
                EndOffset = textSegment.EndOffset - 1,
            });
        }

        /// <summary>
        /// 脚本文件转到文件
        /// </summary>
        /// <param name="filePath"></param>
        private void ScriptGoToFile(string filePath)
        {
            try
            {
                //%s/PokeThrowTry.ani 这种类型的文件如何找寻路径
                if (this.File == null)
                {
                    return;
                }

                filePath = filePath.Replace("\\", "/").ToLower();
                var pvf = AppCore.ViewModelBase.PVF;
                var fileType = System.IO.Path.GetExtension(filePath).ToLower();

                if (fileType != ".img")
                {
                    string? newFilePath = filePath;
                    if (pvf.FileAny(newFilePath))
                    {
                        AppCore.ViewModelBase.RootDocument.AddDocument(newFilePath, true);
                    }
                    else
                    {
                        var header = System.IO.Path.GetDirectoryName(this.File.FileName);
                        newFilePath = System.IO.Path.Combine(header, filePath).ToLower().Replace("\\", "/");
                        if (pvf.FileAny(newFilePath))
                        {
                            AppCore.ViewModelBase.RootDocument.AddDocument(newFilePath, true);
                        }
                        else
                        {
                            if (pvf.FindFilePath(filePath, out newFilePath))
                            {
                                AppCore.ViewModelBase.RootDocument.AddDocument(newFilePath, true);
                            }
                            else
                            {
                                if (filePath.Contains("../"))
                                {
                                    Regex rege = new Regex("\\.\\./", RegexOptions.Compiled);

                                    int count = rege.Matches(filePath).Count;//找到 .//的数量

                                    var leftPath = System.IO.Path.GetDirectoryName(this.File.FileName);

                                    for (int i = 0; i < count; i++)
                                    {
                                        if (string.IsNullOrEmpty(leftPath))
                                        {
                                            AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath));
                                            return;
                                        }
                                        leftPath = System.IO.Path.GetDirectoryName(leftPath);
                                    }
                                    string? fullPath;
                                    var rightPath = filePath.Replace("../", "");

                                    if (string.IsNullOrEmpty(leftPath))
                                    {
                                        fullPath = rightPath;
                                    }
                                    else
                                    {
                                        fullPath = System.IO.Path.Combine(leftPath, rightPath).Replace("\\", "/").ToLower();
                                    }

                                    if (pvf.FileAny(fullPath))
                                    {
                                        AppCore.ViewModelBase.RootDocument.AddDocument(fullPath, true);
                                    }
                                    else
                                    {
                                        AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), fullPath));
                                        return;
                                    }
                                }
                                else
                                {
                                    if (this.FileType == PvfFileType.twn && fileType == ".map")
                                    {
                                        string twnFileName = System.IO.Path.GetFileNameWithoutExtension(filePath);
                                        string nFileName = "map/" + filePath.Replace($"/{twnFileName}", $"/(r){twnFileName}");
                                        if (pvf.FileAny(nFileName))
                                        {
                                            AppCore.ViewModelBase.RootDocument.AddDocument(nFileName, true);
                                        }
                                        else
                                        {
                                            AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath));
                                        }
                                    }
                                    else
                                    {
                                        AppCore.Logger.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath));
                                    }
                                }
                            }
                        }
                    }
                }
                else if (fileType.ToLower() == ".img")
                {
                    GoToNpk(filePath.Replace("`", "").ToLower());
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "HoverHyperLinkGroup.ScriptGoToFile");
            }
        }

        /// <summary>
        /// 跳转NPK
        /// </summary>
        private void GoToNpk(string imgName)
        {
            var status = ImagePack2Service.Instance.ImgGoToNpkFile(imgName.Replace("%04d", "0001")
                  //.Replace("%02d%02", "0001")
                  .Replace("%02d%02d", "0001"));
            if (status.IsError)
            {
                AppCore.ShowMsg(status.Msg, true);
            }
        }

        private void SelectText(TextSegment textSegment)
        {
            this.Editor.Dispatcher.BeginInvoke(() =>
            {
                this.Editor.Select(textSegment.StartOffset, textSegment.Length);
            });
        }

        #endregion 跳转文件

        public void Dispose()
        {
            if (Editor?.Document != null)
            {
                Editor.Document.Changed -= Document_Changed;
            }
            _lstPathSegmentCache.Clear();
        }
    }

    internal sealed class LstPathSegmentCacheEntry
    {
        public LstPathSegmentCacheEntry(int lineLength, int pathOffset, int pathLength)
        {
            LineLength = lineLength;
            PathOffset = pathOffset;
            PathLength = pathLength;
            HasPath = pathOffset >= 0 && pathLength > 0;
        }

        public int LineLength { get; }

        public int PathOffset { get; }

        public int PathLength { get; }

        public bool HasPath { get; }

        public static LstPathSegmentCacheEntry Empty(int lineLength)
        {
            return new LstPathSegmentCacheEntry(lineLength, -1, 0);
        }
    }
}
