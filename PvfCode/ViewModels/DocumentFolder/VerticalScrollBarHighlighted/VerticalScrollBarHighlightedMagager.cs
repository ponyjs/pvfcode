using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Utools;
using System.Linq;

namespace PvfCode.ViewModels.DocumentFolder.VerticalScrollBarHighlighted
{
    /// <summary>
    /// 垂直滚动条高亮管理器
    /// </summary>
    public class VerticalScrollBarHighlightedMagager : ViewModelBase, IDisposable
    {
        private ObservableCollection<VerticalScrollBarHighlightedData> _Items;

        public ObservableCollection<VerticalScrollBarHighlightedData> Items
        {
            get { return _Items; }
            set { _Items = value; this.RaisePropertyChanged(nameof(Items)); }
        }

        public VerticalScrollBarHighlightedMagager()
        {
            this.Items = new();
        }

        /// <summary>
        /// 刷新选中行
        /// </summary>
        public void RefreshSelectedRow(double position)
        {
            var ol = this.Items?.FirstOrDefault(it => it.Type == VerticalScrollBarHighlightedType.当前选中行);
            if (ol != null)
            {
                Items.Remove(ol);
            }

            this.Items?.Add(new VerticalScrollBarHighlightedData(position, 3, VerticalScrollBarHighlightedType.当前选中行));
        }

        public void Remove(VerticalScrollBarHighlightedType key)
        {
            var items = this.Items.Where(it => it.Type == key);
            if (items != null)
            {
                foreach (var item in items.ToArray())
                {
                    this.Items.Remove(item);
                }
            }
        }

        public void AddRanged(IEnumerable<int> lines, double a, double ActualHeight)
        {
        }

        public void Dispose()
        {
            this.Items = null;
        }
    }
}