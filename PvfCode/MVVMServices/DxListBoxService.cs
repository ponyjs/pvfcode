using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.MVVMServices
{
    public class DxListBoxService : ServiceBase, IDxListBoxService
    {
        private ListBoxEdit ListBox
        { get { return (ListBoxEdit)AssociatedObject; } }

        public void SetSelectedIndex(int index)
        {
            ListBox.SelectedIndex = index;
        }
    }

    public interface IDxListBoxService
    {
        void SetSelectedIndex(int index);
    }
}