using PvfCode.NPK.Utils.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.NPK.Studio.ViewModels.NpkTreeVms
{
    public class TreeColumnTemplateSelector : DataTemplateSelector
    {
        public DataTemplate NpkFile { get; set; }

        public DataTemplate ImagePack { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var row = item as DevExpress.Xpf.Grid.EditGridCellData;
            if (row.Row == null) { return null; }

            if (row.Row is KeyValuePair<string, NpkFile>)
            {
                return NpkFile;
            }
            else if (row.Row is ImagePack)
            {
                return ImagePack;
            }
            return null;
        }
    }
}