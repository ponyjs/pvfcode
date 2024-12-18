using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.DocumentFolder.KorElementGenerator
{
    internal class KorFileQuoteTreeColumnCellTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Root { get; set; }
        public DataTemplate Children { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var data = (DevExpress.Xpf.Grid.EditGridCellData)item;

            if (data.Row is StringQuoteRoot)
            {
                return Root;
            }
            return Children;
        }
    }
}