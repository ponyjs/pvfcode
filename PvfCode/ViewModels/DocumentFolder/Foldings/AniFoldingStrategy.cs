using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys;
using System.Collections.Generic;

namespace PvfCode.ViewModels.DocumentFolder.Foldings
{
    /// <summary>
    /// ani折叠策略
    /// </summary>
    internal class AniFoldingStrategy
    {
        public void UpdateFoldings(FoldingManager manager, TextDocument document, IHighlighter highlighter)
        {
            int firstErrorOffset;
            IEnumerable<NewFolding> newFoldings = CreateNewFoldings(document, out firstErrorOffset, highlighter);
            manager.UpdateFoldings(newFoldings, firstErrorOffset);
        }

        /// <summary>
        /// Create <see cref="NewFolding"/>s for the specified document.
        /// </summary>
        public IEnumerable<NewFolding> CreateNewFoldings(TextDocument document, out int firstErrorOffset, IHighlighter highlighter)
        {
            firstErrorOffset = -1;
            return CreateNewFoldings(document, highlighter);
        }

        /// <summary>
        /// Create <see cref="NewFolding"/>s for the specified document.
        /// </summary>
        public IEnumerable<NewFolding> CreateNewFoldings(TextDocument document, IHighlighter highlighter)
        {
            List<NewFolding> newFoldings = new List<NewFolding>();
            Dictionary<string, HighlightedSection> log = new();
            string aniKey = "FRAME";
            string startName = "Section";
            HighlightedSection startSection = null;
            int num = 0;

            foreach (var line in document.Lines)
            {
                var higLine = highlighter.HighlightLine(line.LineNumber);
                foreach (var section in higLine.Sections)
                {
                    var colorName = section.Color.Name;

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
            newFoldings.Sort((a, b) => a.StartOffset.CompareTo(b.StartOffset));
            return newFoldings;
        }
    }
}