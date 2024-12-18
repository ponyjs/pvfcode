using PvfCode.ViewModels.DocumentFolder.KorElementGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class DocumentCaptionTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Default { get; set; }
        public DataTemplate PvfFile { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is DocumentBase doc)
            {
                if (doc.DocumentType == Enums.PvfFileDocumentType.PVF文档)
                {
                    return PvfFile;
                }
                return Default;
            }
            return null;
        }
    }
}