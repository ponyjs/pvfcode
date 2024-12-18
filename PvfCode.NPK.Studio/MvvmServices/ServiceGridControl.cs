using DevExpress.Data.Extensions;
using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using PvfCode.NPK.Utils.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace PvfCode.NPK.Studio.MvvmServices
{
    public class ServiceGridControl : ServiceBase, IServiceGridControl
    {
        private GridControl Grid
        { get { return (GridControl)AssociatedObject; } }

        public int Count<T>()
        {
            var items = (IEnumerable<T>)Grid.ItemsSource;
            return items == null ? 0 : items.Count();
        }

        public bool CurrentItemIsLast()
        {
            var currentItem = (ImgFile)this.Grid.CurrentItem;
            var items = (IList<ImgFile>)this.Grid.ItemsSource;
            if (currentItem == null || items == null || items.Count == 0) return false;

            return currentItem == items[items.Count - 1];
        }

        public T GetCurrentItem<T>()
        {
            return (T)this.Grid.CurrentItem;
        }

        public IEnumerable<T> GetItems<T>()
        {
            return (IEnumerable<T>)Grid.ItemsSource;
        }

        public void MoveFirstRow()
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Grid.View.MoveFirstRow();
                this.Grid.UnselectAll();
                this.Grid.SelectItem(this.Grid.View.FocusedRowHandle);
            });
        }

        public void MoveNextRow()
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                Grid.View.MoveNextRow();
                this.Grid.UnselectAll();
                this.Grid.SelectItem(this.Grid.View.FocusedRowHandle);
            });
        }

        public void SelectAll()
        {
            Grid.SelectAll();
        }

        public void UnselectAll()
        {
            Grid.UnselectAll();
        }
    }

    public interface IServiceGridControl
    {
        int Count<T>();

        IEnumerable<T> GetItems<T>();

        void MoveNextRow();

        T GetCurrentItem<T>();

        bool CurrentItemIsLast();

        void MoveFirstRow();

        void SelectAll();

        void UnselectAll();
    }
}