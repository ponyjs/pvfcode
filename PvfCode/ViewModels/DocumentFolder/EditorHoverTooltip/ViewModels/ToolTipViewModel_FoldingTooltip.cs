using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.ViewModels
{
    /// <summary>
    /// 折叠预览
    /// </summary>
    public class ToolTipViewModel_FoldingTooltip : ToolTipViewModelBase
    {
        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        public TextDocument Document { get; set; }

        public ToolTipViewModel_FoldingTooltip(PvfFile file, TextSegment seg, TextEditorBase editor, EditorTooltipDataTemplateSelector selector) : base(seg, file, editor, selector)
        {
            Document = new TextDocument()
            {
                Text = this.GetSegText()
            };
        }

        public override void Loaded()
        {
            //设置高亮语法
            //await Task.Delay(500);
            this.Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(this.File.FileType);
        }
    }
}