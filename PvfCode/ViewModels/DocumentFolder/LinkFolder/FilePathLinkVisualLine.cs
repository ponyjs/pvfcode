using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

using ViewModels.DocumentFolder.OffsetColorizers;
using WinCopies.Collections;

namespace PvfCode.ViewModels.DocumentFolder.LinkFolder
{
    public class FilePathLinkVisualLine : VisualLineText
    {
        private readonly FilePathLinkGoToDocumentPathDelegate FilePathLinkGoToDocument;
        private readonly PvfFile File;
        private readonly PvfFileType FileType;
        private readonly string PathHeader;
        private readonly string PvfFileFilePath;

        /// <summary>
        /// 创建具有指定长度的可视行文本元素.
        /// It uses the <see cref="ITextRunConstructionContext.VisualLine"/> and its
        /// <see cref="VisualLineElement.RelativeTextOffset"/> to find the actual text string.
        /// </summary>
        public FilePathLinkVisualLine(PvfFile file, FilePathLinkGoToDocumentPathDelegate selectTextDelegate, VisualLine parentVisualLine, int length) : base(parentVisualLine, length)
        {
            this.PathHeader = file.FilePathHeader;
            this.File = file;
            PvfFileFilePath = file.FileName;
            this.FileType = file.FileType;
            this.FilePathLinkGoToDocument = selectTextDelegate;
        }

        public override TextRun CreateTextRun(int startVisualColumn, ITextRunConstructionContext context)
        {
            //try
            //{
            //this.TextRunProperties.SetForegroundBrush(AppSetting.Instance.EditConfig.NowEditorHighlightingColorOption.FilePath);
            //if (context.TextView.LinkTextUnderline)
            //    this.TextRunProperties.SetTextDecorations(TextDecorations.Underline);
            CreateErrorMarker();

            return base.CreateTextRun(startVisualColumn, context);
            //}
            //catch (Exception ex)
            //{
            //    AppCore.Logger.ErrorUploadDialog(ex, "VisualLineReferenceText2.CreateTextRun");
            //    return null;
            //}
        }

        /// <summary>
        /// 创建下划线
        /// </summary>
        private void CreateUnderline()
        {
            this.TextRunProperties.SetTextDecorations(TextDecorations.Underline);
        }

        /// <summary>
        /// 创建错误标记 若文件不存在
        /// </summary>
        private void CreateErrorMarker()
        {
            if (ValidationFilePath(out var filePath))
            {
                return;
            }
            //若文件不存在则创建错误标记
            var geometry = new StreamGeometry();
            using (var context2 = geometry.Open())
            {
                context2.BeginFigure(new Point(0.0, 1), false, false);
                context2.PolyLineTo(new[] {
                    new Point(1.5, 0),
                    new Point(3, 3),
                    new Point(4.5, 1.5),
                    new Point(6, 0),
                    new Point(7.5, 3),
                    new Point(9, 1.5)
                }, true, true);
            }
            var brushPattern = new GeometryDrawing
            {
                Pen = new System.Windows.Media.Pen(System.Windows.Media.Brushes.Red, 1),
                Geometry = geometry
            };
            var brush = new DrawingBrush(brushPattern)
            {
                TileMode = TileMode.Tile,
                Viewport = new Rect(0, 0, 9, 4),
                ViewportUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, 9, 4),
                ViewboxUnits = BrushMappingMode.Absolute,
                Stretch = Stretch.Fill
            };
            var pen = new Pen(brush, 3.0);
            TextDecorationCollection tdc = new TextDecorationCollection();
            TextDecoration td = new TextDecoration()
            {
                Pen = pen
            };
            tdc.Add(td);
            this.TextRunProperties.SetTextDecorations(tdc);
        }

        /// <summary>
        /// 验证是不是路径或路径是否存在 下划线由此方法创建！
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private bool ValidationFilePath(out string? filePath)
        {
            if (this.FileType == PvfFileType.nut)
            {
                CreateUnderline();
            }
            string segText = this.GetFilePath().Replace("`", string.Empty).Replace("\"", string.Empty).ToLower();
            if (segText.Contains("%s/"))
            {
                filePath = segText;
                return true;
            }
            bool any = false;
            filePath = null;
            var pvf = AppCore.ViewModelBase.PVF;
            if (this.FileType == PvfFileType.lst)
            {
                CreateUnderline();
                any = pvf.GetLstFullPath(this.File, segText.ToLower(), out filePath);
            }
            else
            {
                //判断当前文件是不是可用路径 避免文字被创建下划线
                string extension = System.IO.Path.GetExtension(segText).ToLower();//当前路径的后缀名
                if (extension == ".img")
                {
                    CreateUnderline();
                    return true;
                }
                if (!AppSetting.Instance.PvfConfig.FileTypes.Contains(extension))
                {
                    //不是路径则不创建下划线也不创建错误标记！
                    return true;
                }
                if (segText == ".ani")
                {
                    return true;
                }

                filePath = segText;
                any = AppCore.ViewModelBase.PVF.FileAny(segText);

                if (!any)
                {
                    string? currentFolder = System.IO.Path.GetDirectoryName(this.PvfFileFilePath);
                    filePath = System.IO.Path.Combine(currentFolder, segText).Replace("\\", "/");
                    any = pvf.FileAny(filePath);
                    if (!any)
                    {
                        try
                        {
                            bool tt = false;
                            while (segText.Length > 3 && segText.Substring(0, 3) == "../")
                            {
                                currentFolder = System.IO.Path.GetDirectoryName(currentFolder);
                                segText = segText.Remove(0, 3);
                                tt = true;
                            }
                            if (tt)
                            {
                                filePath = System.IO.Path.Combine(currentFolder, segText).Replace("\\", "/");
                                return pvf.FileAny(filePath);
                            }
                        }
                        catch (Exception)
                        {
                            return false;
                        }

                        Regex rege = new Regex("\\.\\./", RegexOptions.Compiled);
                        var regStatus = rege.Matches(segText);//找到 .//的数量
                        if (regStatus.Count > 0)
                        {
                            int index = segText.IndexOf("../", 0);
                            try
                            {
                                while (segText.Length > 3 && index != -1)
                                {
                                    segText = segText.Remove(index, 3);
                                    if (segText == null)
                                    {
                                        return false;
                                    }
                                    string leftText = segText.Substring(0, index);
                                    if (leftText == null)
                                    {
                                        return false;
                                    }
                                    string rightText = segText.Substring(index, segText.Length - leftText.Length);
                                    if (rightText == null) return false;
                                    segText = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(leftText)), rightText).Replace("\\", "/");
                                    if (segText == null) return false;

                                    index = segText.IndexOf("../", 0);
                                }
                            }
                            catch (Exception)
                            {
                                return false;
                            }
                            filePath = segText;
                            any = pvf.FileAny(segText);
                        }
                        else if (PvfFileFilePath == "etc/equipmentpartset.etc")//套装文件固定在equipment
                        {
                            filePath = "equipment/" + segText;
                            any = pvf.FileAny(filePath);
                        }
                        else if (FileType == PvfFileType.dgn)
                        {
                            //string? currentFolder = System.IO.Path.GetDirectoryName(this.PvfFileFilePath);
                            filePath = System.IO.Path.Combine(currentFolder, segText).Replace("\\", "/");
                            any = pvf.FileAny(filePath);
                        }
                        else if (FileType == PvfFileType.aic)
                        {
                            //string? currentFolder = System.IO.Path.GetDirectoryName(this.PvfFileFilePath);
                            if (extension == ".ai")
                            {
                                filePath = System.IO.Path.Combine(System.IO.Path.Combine(currentFolder, "ai"), segText).Replace("\\", "/");
                                any = pvf.FileAny(filePath);
                            }
                            else if (extension == ".key")
                            {
                                filePath = System.IO.Path.Combine(System.IO.Path.Combine(currentFolder, "key"), segText).Replace("\\", "/");
                                any = pvf.FileAny(filePath);
                            }
                            else if (extension == ".act")
                            {
                                filePath = System.IO.Path.Combine(currentFolder, segText).Replace("\\", "/");
                                any = pvf.FileAny(filePath);
                            }
                        }
                        else if (FileType == PvfFileType.ora)
                        {
                            filePath = $"aura/equipment{segText}";
                            any = pvf.FileAny(filePath);
                        }
                        else if (FileType == PvfFileType.mob)
                        {
                            if (extension == ".equ")
                            {
                                filePath = $"equipment/{segText}";
                                any = pvf.FileAny(filePath);
                            }
                        }
                        else if (FileType == PvfFileType.chr)
                        {
                            //string? currentFolder = System.IO.Path.GetDirectoryName(this.PvfFileFilePath);
                            filePath = System.IO.Path.Combine(currentFolder, segText).Replace("\\", "/");
                            any = pvf.FileAny(filePath);
                        }
                        else if (FileType == PvfFileType.nut)
                        {
                            return true;
                            if (extension == ".nut")
                            {
                                filePath = System.IO.Path.Combine(this.PathHeader, segText).Replace("\\", "/");
                                any = pvf.FileAny(filePath);
                            }
                        }
                        else if (FileType == PvfFileType.twn)
                        {
                            if (extension == ".map")
                            {
                                filePath = segText;
                                any = pvf.FileAny(filePath);

                                if (!any)
                                {
                                    filePath = $"map/{segText}";
                                    any = pvf.FileAny(filePath);
                                    if (!any)
                                    {
                                        string fileNmae = System.IO.Path.GetFileName(filePath);
                                        filePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(filePath), $"(r){fileNmae}").Replace("\\", "/").ToLower();
                                        any = pvf.FileAny(filePath);
                                    }
                                }
                            }
                        }
                        else if (FileType == PvfFileType.etc)
                        {
                            if (this.PvfFileFilePath == "etc/titleballooninfo.etc")
                            {
                                filePath = System.IO.Path.Combine("equipment/character/common/title/etcanimation", segText).Replace("\\", "/").ToLower();
                                any = pvf.FileAny(filePath);
                            }
                            else if (this.PvfFileFilePath == "etc/equipmenteffectset.etc")
                            {
                                filePath = System.IO.Path.Combine("equipment", segText).Replace("\\", "/").ToLower();
                                any = pvf.FileAny(filePath);
                            }
                            else if (this.PathHeader == "character" && extension == ".equ")
                            {
                                filePath = System.IO.Path.Combine("equipment", segText).ToLower().Replace("\\", "/");
                                any = pvf.FileAny(filePath);
                            }
                            else if (PvfFileFilePath == "etc/skillpreload.etc")
                            {
                                if (!pvf.FileAny(filePath) && filePath.Contains("//"))
                                {
                                    if (filePath.Length > 4 && filePath.Substring(0, 4) == "etc/")
                                    {
                                        filePath = filePath.Replace("//", "/").Substring(4, filePath.Length - 5);
                                        any = pvf.FileAny(filePath);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (any)
            {
                CreateUnderline();
            }
            return any;
        }

        public override void OnQueryCursor(QueryCursorEventArgs e)
        {
            try
            {
                var docu = AppCore.ViewModelBase.RootDocument.GetDocument(this.File.FileName);

                if (docu != null && docu is PvfFileDocument doc)
                {
                    var editor = doc?.GetEditor();
                    if (editor == null) return;
                    var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                    if (isCtrl)
                    {
                        e.Cursor = Cursors.Hand;

                        if (editor != null)
                        {
                            AddStyle(editor);
                        }
                    }
                    else
                    {
                        e.Cursor = Cursors.IBeam;
                        //if (editor != null)
                        //    RemoveStyle(editor);
                    }
            ((TextView)e.Source).Redraw(this.ParentVisualLine, redrawPriority: System.Windows.Threading.DispatcherPriority.Input);
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "VisualLineReferenceText2.OnQueryCursor");
            }
        }

        public override void OnPreviewUp(MouseButtonEventArgs e)
        {
            if (this.FileType == PvfFileType.nut)
            {
                this.FilePathLinkGoToDocument?.Invoke(this.GetSegment());
            }
            else
            {
                if (ValidationFilePath(out string? filePath))
                {
                    this.FilePathLinkGoToDocument?.Invoke(this.GetSegment(), filePath);
                }
                else
                {
                    this.FilePathLinkGoToDocument?.Invoke(this.GetSegment(), string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), this.GetFilePath()));
                }
            }
        }

        public override void OnMouseHoverStopped(MouseEventArgs e)
        {
            var docu = AppCore.ViewModelBase.RootDocument.GetDocument(this.File.FileName);
            if (docu != null && docu is PvfFileDocument doc)
            {
                var editor = doc?.GetEditor();
                if (editor != null)
                {
                    RemoveStyle(editor);
                }
            }
        }

        public string GetFilePath()
        {
            return this.ParentVisualLine.Document.GetText(GetSegment());
        }

        private TextSegment GetSegment()
        {
            int relativeOffset = this.GetRelativeOffset(VisualColumn) - VisualColumn;
            return new TextSegment
            {
                StartOffset = this.ParentVisualLine.FirstDocumentLine.Offset + RelativeTextOffset + relativeOffset,
                Length = DocumentLength - relativeOffset
            };
        }

        private void AddStyle(TextEditLib.TextEdit editor)
        {
            if (editor == null) return;

            var newSeg = GetSegment();
            bool add = true;
            foreach (IVisualLineTransformer item in editor.TextArea.TextView.LineTransformers.ToArray())
            {
                if (item is LinkHoverStyle style)
                {
                    if (style.TextSeg.StartOffset == newSeg.StartOffset && style.TextSeg.Length == newSeg.Length)
                    {
                        add = false;
                    }
                    else
                    {
                        editor.TextArea.TextView.LineTransformers.Remove(item);
                    }
                }
            }
            if (add)
            {
                editor.TextArea.TextView.LineTransformers.Add(new LinkHoverStyle(newSeg));
            }
        }

        private void RemoveStyle(TextEditLib.TextEdit editor)
        {
            foreach (IVisualLineTransformer item in editor.TextArea.TextView.LineTransformers.ToArray())
            {
                if (item is LinkHoverStyle)
                {
                    editor.TextArea.TextView.LineTransformers.Remove(item);
                }
            }
        }
    }

    public delegate void FilePathLinkGoToDocumentPathDelegate(TextSegment textSegment, string? fullPath = null);
}