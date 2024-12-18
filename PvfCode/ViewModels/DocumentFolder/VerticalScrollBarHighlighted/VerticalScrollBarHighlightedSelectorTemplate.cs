using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.DocumentFolder.VerticalScrollBarHighlighted
{
    public class VerticalScrollBarHighlightedSelectorTemplate : DataTemplateSelector
    {
        public DataTemplate SelectedTemplate { get; set; }
        public DataTemplate FindResultTemplate { get; set; }

        /// <summary>
        /// 同音词标记
        /// </summary>
        public DataTemplate MarkSameWordTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var row = (VerticalScrollBarHighlightedData)item;
            switch (row.Type)
            {
                case VerticalScrollBarHighlightedType.当前选中行:

                    return SelectedTemplate;

                case VerticalScrollBarHighlightedType.同音词:
                    return MarkSameWordTemplate;

                case VerticalScrollBarHighlightedType.查找结果:
                    return FindResultTemplate;

                default:
                    break;
            }

            return null;
        }
    }
}