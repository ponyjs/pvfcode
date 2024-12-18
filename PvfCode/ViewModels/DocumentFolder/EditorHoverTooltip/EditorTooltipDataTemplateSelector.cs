using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip
{
    /// <summary>
    /// 文本编辑器ToolTip提示内容选择器
    /// </summary>
    public class EditorTooltipDataTemplateSelector : DataTemplateSelector
    {
        public DataTemplate FoldingTooltip { get; set; }
        public DataTemplate CommentTooltip { get; set; }
        public DataTemplate FilePath { get; set; }
        public DataTemplate ItemCode { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            ToolTipViewModelBase toolTipViewModelBase = (ToolTipViewModelBase)item;
            if (toolTipViewModelBase == null)
            {
                //AppCore.Logger.Error("null");
                return null;
            }
            //AppCore.Logger.Error(toolTipViewModelBase.TooltipType.ToString());
            switch (toolTipViewModelBase.TooltipType)
            {
                case EditorTooltipType.Folding:
                    return FoldingTooltip;

                case EditorTooltipType.FilePath:

                    return FilePath;

                case EditorTooltipType.Comment:
                    return CommentTooltip;

                case EditorTooltipType.ItemCode:
                    return ItemCode;
            }
            return base.SelectTemplate(item, container);
        }
    }
}