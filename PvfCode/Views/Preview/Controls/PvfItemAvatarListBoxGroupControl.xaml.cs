using PvfCode.Services.PreviewPvfFileFolder;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PvfCode.Views.Preview.Controls
{
    /// <summary>
    /// PvfItemAvatarListBoxGroupControl.xaml 的交互逻辑
    /// </summary>
    public partial class PvfItemAvatarListBoxGroupControl : UserControl
    {
        public PvfItemAvatarListBoxGroupControl()
        {
            InitializeComponent();
        }

        //public double GroupMaxHeight
        //{
        //    get { return (double)GetValue(GroupMaxHeightProperty); }
        //    set { SetValue(GroupMaxHeightProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for GroupMaxHeight.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty GroupMaxHeightProperty =
        //    DependencyProperty.Register("GroupMaxHeight", typeof(double), typeof(PvfItemAvatarListBoxGroupControl), new PropertyMetadata(0));

        public ConcurrentObservableCollection<FileItemIconPreviewViewModel> Items
        {
            get { return (ConcurrentObservableCollection<FileItemIconPreviewViewModel>)GetValue(ItemsProperty); }
            set { SetValue(ItemsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Items.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ItemsProperty =
            DependencyProperty.Register("Items", typeof(ConcurrentObservableCollection<FileItemIconPreviewViewModel>), typeof(PvfItemAvatarListBoxGroupControl), new PropertyMetadata(null));
    }
}