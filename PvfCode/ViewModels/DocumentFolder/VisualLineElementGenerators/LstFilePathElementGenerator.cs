using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using System.Windows.Threading;

namespace PvfCode.ViewModels.DocumentFolder.VisualLineElementGenerators
{
    internal class LstFilePathElementGenerator : VisualLineElementGenerator, IDisposable
    {
        private PvfFile File;
        private readonly string LstFilePath;

        /// <summary>
        /// 高亮管理器
        /// </summary>
        private readonly IHighlighter CurrenHighlighter;

        private TextEditorBase Editor;

        /// <summary>
        /// 工作中
        /// </summary>
        public bool WorkLoading { get; set; }

        private string Header { get; set; }

        private readonly ConcurrentDictionary<string, LstSectionCommentCacheEntry> _commentCache =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<int, LstLinePathCacheEntry> _linePathCache = new();
        private readonly Dictionary<string, int> _pendingResolveOffsets = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _pendingResolveLock = new();
        private readonly DispatcherTimer _resolveVisibleTimer;
        private readonly Action<TextSegment> _selectedPathAction;

        private int _redrawRequested;
        private int _timerRestartRequested;
        private bool _disposed;

        public LstFilePathElementGenerator(TextEditorBase textEditorBase, IHighlighter highlighter, PvfFile file)
        {
            Editor = textEditorBase;
            this.CurrenHighlighter = highlighter;
            Header = file.DirectoryName;
            this.File = file;
            LstFilePath = file.FileName;
            _selectedPathAction = SelectedPath;

            _resolveVisibleTimer = new DispatcherTimer(DispatcherPriority.Background, textEditorBase.Dispatcher)
            {
                Interval = TimeSpan.FromMilliseconds(180)
            };
            _resolveVisibleTimer.Tick += ResolveVisibleTimer_Tick;
            Editor.ScrollIdle += Editor_ScrollIdle;
            if (Editor.Document != null)
            {
                Editor.Document.Changed += Document_Changed;
            }
        }

        private void Document_Changed(object sender, DocumentChangeEventArgs e)
        {
            _linePathCache.Clear();
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            //return new InlineObjectElement(0, new LstSectionCommentView(""));
            //return null;
            TextDocument document = CurrentContext.Document;

            var line = document.GetLineByOffset(offset);
            if (CurrentContext.TextView.GetLineIsCollapsed(line.LineNumber)) return null;//如果该行已经折叠 则不要绘制

            if (line != null)
            {
                var linePath = GetLinePathCache(document, line);
                if (linePath.HasPath)
                {
                    var lstRightPath = linePath.LstRightPath;
                    ICSharpCode.AvalonEdit.Document.TextSegment TextSeg = new TextSegment
                    {
                        StartOffset = line.Offset,
                        EndOffset = line.EndOffset,
                        Length = line.Length
                    };

                    if (!_commentCache.TryGetValue(lstRightPath, out var cacheEntry) || !cacheEntry.TryGetCompletedData(out var commentData))
                    {
                        if (Editor?.IsScrolling != true)
                        {
                            QueueResolve(lstRightPath, line.Offset);
                        }
                        return null;
                    }

                    return new LstSectionCommentLineElement(GetCommentText(commentData), commentData.FilePath, commentData.FileExists, _selectedPathAction, TextSeg);
                }
            }
            return null;
        }

        private LstLinePathCacheEntry GetLinePathCache(TextDocument document, DocumentLine line)
        {
            if (_linePathCache.TryGetValue(line.Offset, out var cache) && cache.LineLength == line.Length)
            {
                return cache;
            }

            cache = CreateLinePathCache(document, line);
            _linePathCache[line.Offset] = cache;
            return cache;
        }

        private static LstLinePathCacheEntry CreateLinePathCache(TextDocument document, DocumentLine line)
        {
            var lineText = document.GetText(line);
            if (string.IsNullOrEmpty(lineText))
            {
                return LstLinePathCacheEntry.Empty(line.Length);
            }

            var startIndex = lineText.IndexOf('`');
            if (startIndex < 0)
            {
                return LstLinePathCacheEntry.Empty(line.Length);
            }

            var endIndex = lineText.IndexOf('`', startIndex + 1);
            if (endIndex <= startIndex + 1)
            {
                return LstLinePathCacheEntry.Empty(line.Length);
            }

            var lstRightPath = lineText.Substring(startIndex + 1, endIndex - startIndex - 1).ToLowerInvariant();
            return new LstLinePathCacheEntry(line.Length, lstRightPath);
        }

        private void Editor_ScrollIdle(object sender, EventArgs e)
        {
            if (_disposed)
            {
                return;
            }

            RequestResolveTimerRestart();
            RequestRedraw();
        }

        private void QueueResolve(string lstRightPath, int lineOffset)
        {
            if (_disposed || string.IsNullOrEmpty(lstRightPath))
            {
                return;
            }

            lock (_pendingResolveLock)
            {
                if (_pendingResolveOffsets.Count > 200)
                {
                    _pendingResolveOffsets.Clear();
                }
                _pendingResolveOffsets[lstRightPath] = lineOffset;
            }

            RequestResolveTimerRestart();
        }

        private void RequestResolveTimerRestart()
        {
            if (_disposed || Interlocked.Exchange(ref _timerRestartRequested, 1) == 1)
            {
                return;
            }

            Editor?.Dispatcher?.BeginInvoke(new Action(() =>
            {
                Interlocked.Exchange(ref _timerRestartRequested, 0);
                if (_disposed)
                {
                    return;
                }

                _resolveVisibleTimer.Stop();
                _resolveVisibleTimer.Start();
            }), DispatcherPriority.Background);
        }

        private void ResolveVisibleTimer_Tick(object sender, EventArgs e)
        {
            _resolveVisibleTimer.Stop();
            if (_disposed)
            {
                return;
            }

            List<KeyValuePair<string, int>> requests;
            lock (_pendingResolveLock)
            {
                requests = new List<KeyValuePair<string, int>>(_pendingResolveOffsets);
                _pendingResolveOffsets.Clear();
            }

            var visibleOffset = Editor?.GetVisibleOffset();
            var visibleRequests = new List<KeyValuePair<string, int>>();
            foreach (var request in requests)
            {
                if (_disposed)
                {
                    return;
                }

                if (visibleOffset != null && (request.Value < visibleOffset.StartOffset || request.Value > visibleOffset.EndOffset))
                {
                    continue;
                }

                visibleRequests.Add(request);
            }

            if (visibleRequests.Count == 0)
            {
                return;
            }

            Task.Run(() =>
            {
                var needRedraw = false;
                foreach (var request in visibleRequests)
                {
                    if (_disposed)
                    {
                        return needRedraw;
                    }

                    var entry = _commentCache.GetOrAdd(request.Key, _ => new LstSectionCommentCacheEntry());
                    if (!entry.TryBeginResolve())
                    {
                        continue;
                    }

                    entry.SetData(ResolveCommentData(request.Key));
                    needRedraw = true;
                }

                return needRedraw;
            }).ContinueWith(task =>
            {
                if (task.Status == TaskStatus.RanToCompletion && task.Result)
                {
                    RequestRedraw();
                }
            }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }

        private void RequestRedraw()
        {
            if (_disposed || Interlocked.Exchange(ref _redrawRequested, 1) == 1)
            {
                return;
            }

            try
            {
                Editor?.Dispatcher?.BeginInvoke(new Action(() =>
                {
                    Interlocked.Exchange(ref _redrawRequested, 0);
                    if (_disposed)
                    {
                        return;
                    }

                    Editor?.TextArea?.TextView?.Redraw();
                }), DispatcherPriority.Background);
            }
            catch (Exception)
            {
                Interlocked.Exchange(ref _redrawRequested, 0);
            }
        }

        private LstSectionCommentData ResolveCommentData(string lstRightPath)
        {
            try
            {
                var pvf = AppCore.ViewModelBase.PVF;
                pvf.GetLstFullPath(this.File, lstRightPath, out var filePath);

                var fileExists = !string.IsNullOrEmpty(filePath) && pvf.FileAny(filePath);
                string itemName = null;
                if (fileExists)
                {
                    itemName = pvf.GetItemName(filePath);
                }

                return new LstSectionCommentData
                {
                    FilePath = filePath,
                    FileExists = fileExists,
                    ItemName = itemName
                };
            }
            catch (Exception)
            {
                return CreateMissingCommentData();
            }
        }

        private static LstSectionCommentData CreateMissingCommentData()
        {
            return new LstSectionCommentData
            {
                FilePath = null,
                FileExists = false,
                ItemName = null
            };
        }

        private static string GetCommentText(LstSectionCommentData data)
        {
            if (data.CommentText == null)
            {
                data.CommentText = CreateCommentText(data);
            }

            return data.CommentText;
        }

        private static string CreateCommentText(LstSectionCommentData data)
        {
            string text;
            if (data.FileExists)
            {
                text = string.IsNullOrEmpty(data.ItemName)
                    ? AppSetting.Instance.GetIlogger().GetStr("LstFileRightItemNameBtn_CannotFindItemName")
                    : data.ItemName;
            }
            else
            {
                text = AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExistTitle") + "...";
            }

            return "     " + (text ?? string.Empty).Replace("\r\n", string.Empty).Replace("\n", string.Empty).Replace("\r", string.Empty);
        }

        private void SelectedPath(ICSharpCode.AvalonEdit.Document.TextSegment TextSeg)
        {
            try
            {
                this.Editor.Select(TextSeg.StartOffset, TextSeg.Length);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 获取要绘制的起始位置
        /// </summary>
        /// <param name="startOffset"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override int GetFirstInterestedOffset(int startOffset)
        {
            DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;
            if (CurrentContext.TextView.GetLineIsCollapsed(endLine.LineNumber)) return -1;//如果该行已经折叠 则不要绘制

            if (endLine.Length > 0)
            {
                return endLine.Offset + endLine.Length;
            }
            return -1;
        }

        public void Dispose()
        {
            _disposed = true;
            Interlocked.Exchange(ref _timerRestartRequested, 0);
            if (Editor != null)
            {
                Editor.ScrollIdle -= Editor_ScrollIdle;
                if (Editor.Document != null)
                {
                    Editor.Document.Changed -= Document_Changed;
                }
            }
            _resolveVisibleTimer.Stop();
            _resolveVisibleTimer.Tick -= ResolveVisibleTimer_Tick;
            lock (_pendingResolveLock)
            {
                _pendingResolveOffsets.Clear();
            }
            _linePathCache.Clear();
            _commentCache.Clear();
        }
    }

    internal sealed class LstLinePathCacheEntry
    {
        public LstLinePathCacheEntry(int lineLength, string lstRightPath)
        {
            LineLength = lineLength;
            LstRightPath = lstRightPath;
            HasPath = !string.IsNullOrEmpty(lstRightPath);
        }

        public int LineLength { get; }

        public string LstRightPath { get; }

        public bool HasPath { get; }

        public static LstLinePathCacheEntry Empty(int lineLength)
        {
            return new LstLinePathCacheEntry(lineLength, null);
        }
    }

    internal sealed class LstSectionCommentCacheEntry
    {
        private LstSectionCommentData _data;
        private int _isResolving;

        public bool TryGetCompletedData(out LstSectionCommentData data)
        {
            data = _data;
            return data != null;
        }

        public bool TryBeginResolve()
        {
            if (_data != null)
            {
                return false;
            }

            return Interlocked.CompareExchange(ref _isResolving, 1, 0) == 0;
        }

        public void SetData(LstSectionCommentData data)
        {
            _data = data;
            Interlocked.Exchange(ref _isResolving, 0);
        }
    }

    internal sealed class LstSectionCommentLineElement : FormattedTextElement
    {
        private readonly string _filePath;
        private readonly bool _fileExists;
        private readonly Action<TextSegment> _selectAct;
        private readonly TextSegment _textSeg;

        public LstSectionCommentLineElement(string text, string filePath, bool fileExists, Action<TextSegment> selectAct, TextSegment textSeg) : base(text, 0)
        {
            _filePath = filePath;
            _fileExists = fileExists;
            _selectAct = selectAct;
            _textSeg = textSeg;
        }

        public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context)
        {
            TextRunProperties.SetForegroundBrush(_fileExists
                ? AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.LstItemNameForeBrush
                : Brushes.Red);
            return base.CreateTextRun(startVisualColumn, context);
        }

        public override void OnQueryCursor(QueryCursorEventArgs e)
        {
            e.Cursor = _fileExists ? Cursors.Hand : Cursors.IBeam;
            e.Handled = true;
        }

        public override void OnMouseUp(MouseButtonEventArgs e)
        {
            TryOpenFile(e);
        }

        public override void OnPreviewUp(MouseButtonEventArgs e)
        {
            TryOpenFile(e);
        }

        private void TryOpenFile(MouseButtonEventArgs e)
        {
            _selectAct?.Invoke(_textSeg);
            if (!_fileExists || string.IsNullOrEmpty(_filePath))
            {
                return;
            }

            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (!AppSetting.Instance.EditConfig.LstDocumentNameGoFileNeedCtrl || isCtrl)
            {
                AppCore.ViewModelBase.RootDocument.AddDocument(_filePath, true);
                e.Handled = true;
            }
        }
    }

    public class LstSectionData
    {
        public int EndOffSet { get; set; }

        public string FilePath { get; set; }
    }

    public class LstSectionCommentData
    {
        public string FilePath { get; set; }

        public bool FileExists { get; set; }

        public string ItemName { get; set; }

        public string CommentText { get; set; }
    }
}
