using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.Views.Documents
{
    public class DocumentIndexContentTemplateSelector : DataTemplateSelector
    {
        public DataTemplate View2 { get; set; }

        public DataTemplate WebBrowser { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is DocumentIndexViewModel document)
            {
                if (document.InsertView2)
                {
                    return View2;
                }
                else
                {
                    return WebBrowser;
                }
            }
            return null;
        }
    }
}