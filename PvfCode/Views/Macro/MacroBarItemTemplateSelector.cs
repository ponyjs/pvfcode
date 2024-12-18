using PvfCode.Models.Macro;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.Views.Macro
{
    /// <summary>
    /// 宏 树形结构的 BarSubItem选择器
    /// </summary>
    public class MacroBarItemTemplateSelector : DataTemplateSelector
    {
        public string ButtonItemTemplateKey { get; set; }
        public string SubItemTemplateKey { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            KeyValuePair<string, MacroData> row = (KeyValuePair<string, MacroData>)item;
            if (row.Value.IsFile)
            {
                return GetTemplate(container, ButtonItemTemplateKey);
            }
            else
            {
                return GetTemplate(container, SubItemTemplateKey);
            }

            return base.SelectTemplate(item, container);
        }

        private DataTemplate GetTemplate(DependencyObject container, object key)
        {
            if (container is FrameworkContentElement)
                return ((FrameworkContentElement)container).TryFindResource(key) as DataTemplate;
            if (container is FrameworkElement)
                return ((FrameworkElement)container).TryFindResource(key) as DataTemplate;
            return null;
        }
    }
}