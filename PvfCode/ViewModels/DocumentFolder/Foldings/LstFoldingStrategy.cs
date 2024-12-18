using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys;
using System.Collections.Generic;

namespace PvfCode.ViewModels.DocumentFolder.Foldings
{
    /// <summary>
    /// Lst 折叠策略
    /// </summary>
    internal class LstFoldingStrategy
    {
        private PvfFile File;

        public void UpdateFoldings(FoldingManager manager, TextDocument document, IHighlighter highlighter, PvfFile file)
        {
            this.File = file;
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
            string header = this.File.DirectoryName;
            string startName = "String";
            var pvf = AppCore.ViewModelBase.PVF;

            foreach (var line in document.Lines)
            {
                var higLine = highlighter.HighlightLine(line.LineNumber);
                foreach (var section in higLine.Sections)
                {
                    //var colorName = section.Color.Name;

                    if (section.Color.Name == startName)
                    {
                        var sectionText = document.GetText(section);
                        if (sectionText != null)
                        {
                            //获取物品名称
                            string fileName = header + "/" + sectionText.Replace("`", null);
                            var itemName = pvf.GetItemName(fileName);
                            if (!string.IsNullOrEmpty(itemName))
                            {
                                newFoldings.Add(new NewFolding
                                {
                                    StartOffset = line.EndOffset - 1,
                                    EndOffset = line.EndOffset,
                                    DefaultClosed = true,
                                    Name = itemName,
                                });
                            }
                        }
                    }
                }
            }
            newFoldings.Sort((a, b) => a.StartOffset.CompareTo(b.StartOffset));
            return newFoldings;
        }
    }
}