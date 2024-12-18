using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using PvfCode.ViewModels.NpcShopEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PvfCode.Views.NpcShopEditor
{
    /// <summary>
    /// Interaction logic for WinNpcShopEditor.xaml
    /// </summary>
    public partial class WinNpcShopEditor : ThemedWindow
    {
        public WinNpcShopEditor(string filePath = null)
        {
            InitializeComponent();
            if (filePath != null)
            {
                var vm = this.DataContext as NpcShopEditorViewModel;
                var cu = vm.NpcShopList.Where(it => it.File.FileName == filePath).FirstOrDefault();
                vm.CurrentNpcShop = cu;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow?.Activate();
        }
    }
}