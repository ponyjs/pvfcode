using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PvfCode.Views.SearchPvf.SearchName
{
    /// <summary>
    /// ViewSearchName.xaml 的交互逻辑
    /// </summary>
    public partial class ViewSearchNameControl : UserControl
    {
        public ViewSearchNameControl()
        {
            InitializeComponent();
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}