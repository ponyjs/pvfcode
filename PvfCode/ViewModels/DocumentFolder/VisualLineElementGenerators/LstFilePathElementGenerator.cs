using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Concurrent;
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

        private int _redrawRequested;
        private bool _disposed;

        public LstFilePathElementGenerator(TextEditorBase textEditorBase, IHighlighter highlighter, PvfFile file)
        {
            Editor = textEditorBase;
            this.CurrenHighlighter = highlighter;
            Header = file.DirectoryName;
            this.File = file;
            LstFilePath = file.FileName;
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
                var lineText = document.GetText(line);
                if (!string.IsNullOrEmpty(lineText))
                {
                    if (lineText.IndexOf('`') != -1)
                    {
                        var lstRightPath = Utools.StrHelper.GetMiddleStr(lineText, "`", "`");

                        if (!string.IsNullOrEmpty(lstRightPath))
                        {
                            if (this.LstFilePath != "n_string.lst")
                            {
                                lstRightPath = lstRightPath.ToLower();
                            }
                            else
                            {
                                lstRightPath = lstRightPath.ToLower();
                            }
                        }
                        Action<ICSharpCode.AvalonEdit.Document.TextSegment> act = SelectedPath;

                        ICSharpCode.AvalonEdit.Document.TextSegment TextSeg = new TextSegment
                        {
                            StartOffset = line.Offset,
                            EndOffset = line.EndOffset,
                            Length = line.Length
                        };

                        var cacheEntry = GetCommentEntry(lstRightPath);
                        if (!cacheEntry.TryGetCompletedData(out var commentData))
                        {
                            return null;
                        }

                        return new LstSectionCommentLineElement(CreateCommentText(commentData), commentData.FilePath, commentData.FileExists, act, TextSeg);
                    }
                }
            }
            return null;
        }

        private LstSectionCommentCacheEntry GetCommentEntry(string lstRightPath)
        {
            lstRightPath ??= string.Empty;
            return _commentCache.GetOrAdd(lstRightPath, key =>
            {
                var entry = new LstSectionCommentCacheEntry(Task.Run(() => ResolveCommentData(key)));
                entry.DataTask.ContinueWith(_ => RequestRedraw(), CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
                return entry;
            });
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
                return new LstSectionCommentData
                {
                    FilePath = null,
                    FileExists = false,
                    ItemName = null
                };
            }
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
            _commentCache.Clear();
        }
    }

    internal sealed class LstSectionCommentCacheEntry
    {
        public LstSectionCommentCacheEntry(Task<LstSectionCommentData> dataTask)
        {
            DataTask = dataTask;
        }

        public Task<LstSectionCommentData> DataTask { get; }

        public bool TryGetCompletedData(out LstSectionCommentData data)
        {
            if (DataTask.Status == TaskStatus.RanToCompletion)
            {
                data = DataTask.Result;
                return true;
            }

            data = null;
            return false;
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
    }
}
