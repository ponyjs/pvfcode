using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Generic;

namespace PvfCode.ViewModels.DocumentFolder.ErrorMarker.lst
{
    /// <summary>
    /// lst 错误标记服务
    /// </summary>
    public class LstErrorMarker : VisualLineElementGenerator, IDisposable
    {
        private readonly DocumentHighlighter Hig;
        private readonly TextEditorBase Editor;
        private const string NumberFlag = "Digits";
        private const string StringFlag = "String";
        internal HashSet<string> ItemCodes = new HashSet<string>();

        public override VisualLineElement ConstructElement(int offset)
        {
            throw new NotImplementedException();
        }

        public override int GetFirstInterestedOffset(int startOffset)
        {
            var line = this.CurrentContext.Document.GetLineByOffset(startOffset);
            if (line.Length > 0)
            {
                //空白行不标记
                if (line.Length == 0)
                {
                    return -1;
                }
                var higline = this.Hig.HighlightLine(line.LineNumber);

                if (higline != null && higline.Sections != null && higline.Sections.Count > 0)
                {
                    var sections = higline.Sections;
                    if (sections.Count != 2)
                    {
                        //错误行
                        return startOffset;
                    }
                    if (sections[0].Color.Name != NumberFlag || sections[1].Color.Name != StringFlag)
                    {
                        //错误行
                        return startOffset;
                    }

                    foreach (var section in sections)
                    {
                        if (section.Color.Name == NumberFlag)
                        {
                        }
                        else
                        {
                        }
                    }
                }
            }
            return -1;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}