using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels.VsCodeEditorViewModels.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip
{
    public abstract class ToolTipViewModelBase : ViewModelBase
    {
        public EditorTooltipDataTemplateSelector ContentTemplateSelector
        {
            get { return GetProperty(() => ContentTemplateSelector); }
            set { SetProperty(() => ContentTemplateSelector, value); }
        }

        public EditorTooltipType TooltipType
        {
            get { return GetProperty(() => TooltipType); }
            set { SetProperty(() => TooltipType, value); }
        }

        public readonly TextSegment TextSeg;
        public readonly PvfFile File;
        public readonly TextEditorBase Editor;

        public virtual string Text
        {
            get
            {
                return this.GetSegText();
            }
        }

        public void RaiseText()
        {
            this.RaisePropertyChanged(nameof(Text));
        }

        public ToolTipViewModelBase(TextSegment seg, PvfFile file, TextEditorBase editor, EditorTooltipDataTemplateSelector editorTooltipDataTemplateSelector)
        {
            this.TextSeg = seg;
            this.File = file;
            this.Editor = editor;
            ContentTemplateSelector = editorTooltipDataTemplateSelector;
        }

        public ToolTipViewModelBase(EditorTooltipDataTemplateSelector editorTooltipDataTemplateSelector)
        {
            ContentTemplateSelector = editorTooltipDataTemplateSelector;
        }

        public virtual string GetSegText()
        {
            return this.Editor?.Document?.GetText(this.TextSeg);
        }

        public virtual void Loaded()
        {
        }
    }
}