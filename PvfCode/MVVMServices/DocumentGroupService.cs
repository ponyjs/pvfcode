using DevExpress.Data.Extensions;
using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Bars.Helpers;
using DevExpress.Xpf.Docking;
using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.MVVMServices
{
    internal class DocumentGroupService : ServiceBase, IDocumentGroupService
    {
        private DocumentGroup Group
        { get { return (DocumentGroup)AssociatedObject; } }

        public void ShowContextMenu()
        {
            var s = Group.ContextMenuCustomizations;
            //Group.ContextMenu.IsOpen = true;
        }

        public void NextDocument(DocumentBase vm)
        {
            var items = this.Group.GetItems();
            if (Group.SelectedItem != null)
            {
                vm = Group.SelectedItem.DataContext as DocumentBase;
            }
            if (items != null && items.Any())
            {
                var index = items.FindIndex(it => it.DataContext == vm);
                if (index < items.Length - 1)
                {
                    if (items[index + 1].DataContext is DocumentBase docu)
                    {
                        docu.IsActive = true;
                    }
                }
            }
        }
   
        public void LastDocument(DocumentBase vm )
        {
            var items = this.Group.GetItems();
            if (Group.SelectedItem != null)
            {
                vm = Group.SelectedItem.DataContext as DocumentBase;
            }
            if (items != null && items.Any())
            {
                var index = items.FindIndex(it => it.DataContext == vm);
                if (index > 0)
                {
                    if (items[index - 1].DataContext is DocumentBase docu)
                    {
                        docu.IsActive = true;
                    }
                }
            }
        }
    
    }

    public interface IDocumentGroupService
    {
        public void ShowContextMenu();

        void NextDocument(DocumentBase vm);
        void LastDocument(DocumentBase vm);
    }
}