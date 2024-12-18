using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace ViewModels.DocumentFolder.BackgroundRenderers
{
    /// <summary>
    /// 行参考线
    /// </summary>
    public class LineGuideLines : IBackgroundRenderer
    {
        public List<TextSegment> TextSegments { get; set; }

        public LineGuideLines()
        {
            TextSegments = new List<TextSegment>();
        }

        public void Update(TextDocument document)
        {
            var lines = document.Lines;
            if (lines.Count == 0)
            {
                return;
            }
            int olLeve = 0;
            foreach (var line in lines)
            {
                if (line.Length > 0)
                {
                    string text = document.GetText(line);
                    int level = GetLayer(text);
                    //if (level <=)
                    //{
                    //}
                }
            }
        }

        /// <summary>
        ///     获取层
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private int GetLayer(string text)
        {
            if (text.Length <= 1 || text[0] != '\t') return 0;
            if (text.Length <= 2 || text[1] != '\t') return 1;
            if (text.Length <= 3 || text[2] != '\t') return 2;
            if (text.Length <= 4 || text[3] != '\t') return 3;
            if (text.Length <= 5 || text[4] != '\t') return 4;
            if (text.Length <= 6 || text[5] != '\t') return 5;
            if (text.Length <= 7 || text[6] != '\t') return 6;
            return 0;
        }

        public KnownLayer Layer
        {
            get
            {
                // draw behind selection
                return KnownLayer.Selection;
            }
        }

        public void Draw(TextView textView, DrawingContext drawingContext)
        {
            throw new NotImplementedException();
        }
    }
}