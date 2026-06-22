using DevExpress.Mvvm;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using ICSharpCode.AvalonEdit.Utils;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;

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

        private readonly ConcurrentDictionary<string, Lazy<Task<LstSectionCommentData>>> _commentCache =
            new(StringComparer.OrdinalIgnoreCase);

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

                        return new InlineObjectElement(0, new LstSectionCommentView(lstRightPath, act, TextSeg, GetCommentDataAsync));
                    }
                }
            }
            return null;
        }

        private Task<LstSectionCommentData> GetCommentDataAsync(string lstRightPath)
        {
            lstRightPath ??= string.Empty;
            return _commentCache.GetOrAdd(lstRightPath, key => new Lazy<Task<LstSectionCommentData>>(
                () => Task.Run(() => ResolveCommentData(key)),
                LazyThreadSafetyMode.ExecutionAndPublication)).Value;
        }

        private LstSectionCommentData ResolveCommentData(string lstRightPath)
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
