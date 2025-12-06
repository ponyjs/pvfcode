using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;

using SqlSugar;
using System;

using WinCopies.Collections;
using System.Linq;

namespace PvfCode.ViewModels.DocumentFolder.KorElementGenerator
{
    public class KorFileElementGenerator : VisualLineElementGenerator, IDisposable
    {
        private readonly DocumentHighlighter Hig;
        private readonly PvfFile File;
        private int Index = -1;

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }
        //    public KorFileElementGenerator(DocumentHighlighter hig, PvfFile file)
        //    {
        //        this.Index = this.Pvf.Strview.Get_pvfstrlist()
        //.ToList()
        //.FindIndex(it =>
        //    it != null &&
        //    it.StrFileName != null &&
        //    it.StrFileName.Equals(file.FileName, StringComparison.OrdinalIgnoreCase)
        //);

        //    }
        public KorFileElementGenerator(DocumentHighlighter hig, PvfFile file)
        {
            this.File = file;
            Hig = hig;
            this.Index = this.Pvf.Strview.Get_pvfstrlist().ToList().FindIndex(it => it.StrFileName.ToLower() == file.FileName);
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            var document = this.CurrentContext.Document;
            DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;
            if (endLine.Length > 0)
            {
                var higLine = this.Hig.HighlightLine(endLine.LineNumber);
                if (higLine == null || higLine.Sections == null || higLine.Sections.Count == 0)
                {
                    return null;
                }
                if (higLine.Sections[0].Color.Name == "KorStrIndex")
                {
                    //var p = new VisualLineElementTextRunProperties(CurrentContext.GlobalTextRunProperties);
                    //var textBrush = AppSetting.Instance.ToColor("Gray");
                    //p.SetForegroundBrush(textBrush);

                    //string title = "1 个引用";
                    //var textFormatter = TextFormatterFactory.Create(CurrentContext.TextView);
                    //var text = FormattedTextElement.PrepareText(textFormatter, title, p);
                    //return new StringQuoteLineElement(text, (endLine.Offset + endLine.Length) - offset) { textBrush = textBrush };
                    //上面的方法绘制效率更高
                    return new InlineObjectElement(0, new StringQuote(document.GetText(higLine.Sections[0]), this.Index, SourceType.StringView));
                }
            }

            return null;
        }
        public override int GetFirstInterestedOffset(int startOffset)
        {
            if (!AppSetting.Instance.EditConfig.OpenKorStrQuote)
                return -1;

            if (this.Index == -1)
                return -1;

            // ---- 防止 CurrentContext 为 null ----
            if (CurrentContext == null || CurrentContext.VisualLine == null)
                return -1;

            DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;

            if (endLine == null || endLine.Length <= 0)
                return -1;

            // ---- 防止 Hig 为 null ----
            if (Hig == null)
                return -1;

            var higLine = Hig.HighlightLine(endLine.LineNumber);

            if (higLine?.Sections == null || higLine.Sections.Count == 0)
                return -1;

            var firstSection = higLine.Sections[0];

            if (firstSection?.Color?.Name == "KorStrIndex")
                return endLine.Offset + endLine.Length;

            return -1;
        }

        //public override int GetFirstInterestedOffset(int startOffset)
        //{
        //    if (!AppSetting.Instance.EditConfig.OpenKorStrQuote) return -1;

        //    if (this.Index == -1)
        //    {
        //        return -1;
        //    }
        //    DocumentLine endLine = CurrentContext.VisualLine.LastDocumentLine;
        //    if (endLine.Length > 0)
        //    {
        //        var higLine = this.Hig.HighlightLine(endLine.LineNumber);
        //        if (higLine == null || higLine.Sections == null || higLine.Sections.Count == 0)
        //        {
        //            return -1;
        //        }
        //        if (higLine.Sections[0].Color.Name == "KorStrIndex")
        //        {
        //            return endLine.Offset + endLine.Length;
        //        }
        //    }
        //    return -1;
        //}

        public void Dispose()
        {
        }
    }
}