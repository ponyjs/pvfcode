using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Docking;
using DevExpress.Xpf.Docking.VisualElements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.MVVMServices
{
    internal class DocumentPanelService : ServiceBase, IDcoumentPanelService
    {
        private DocumentPanel Panell
        { get { return (DocumentPanel)AssociatedObject; } }

        public void Test()
        {
            var r = Panell.IsSelectedItem;
            var s = Panell;
        }
    }

    public interface IDcoumentPanelService
    {
        void Test();
    }
}