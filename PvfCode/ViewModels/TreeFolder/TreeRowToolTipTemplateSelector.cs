using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// 文件资源管理器 行 ToolTip内容选择器
    /// </summary>
    public class TreeRowToolTipTemplateSelector : DataTemplateSelector
    {
        public DataTemplate PvfFileItemPreivewDataTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DocumentBase row = (DocumentBase)item;

            return base.SelectTemplate(item, container);
        }
    }
}