using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Studio.MvvmServices
{
    public class ServiceDxListBox : ServiceBase, IServiceDxListBox
    {
        private ListBoxEdit ListBox
        { get { return (ListBoxEdit)AssociatedObject; } }

        public int GetSelectedIndex()
        {
            return this.ListBox.SelectedIndex;
        }
    }

    public interface IServiceDxListBox
    {
        public int GetSelectedIndex();
    }
}