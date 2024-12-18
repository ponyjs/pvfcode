using ICSharpCode.AvalonEdit.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.Foldings
{
    public class FoldingScriptSectionBase
    {
        public int Offset { get; set; }
        public int Length { get; set; }
    }

    public class FoldingScriptSection : FoldingScriptSectionBase
    {
        public FoldingScriptSection()
        {
            Child = new();
        }

        public string SectionName { get; set; }

        public bool HasEndSection { get; set; }
        public List<TextSegment> Child { get; set; }
    }
}