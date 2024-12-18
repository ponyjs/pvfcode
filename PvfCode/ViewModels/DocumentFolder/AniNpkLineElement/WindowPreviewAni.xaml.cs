using DevExpress.Xpf.Core;
using PvfCode.Services.PvfParsingNew.EditorPrivew;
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

namespace PvfCode.ViewModels.DocumentFolder.AniNpkLineElement
{
    /// <summary>
    /// Interaction logic for WindowPreviewAni.xaml
    /// </summary>
    public partial class WindowPreviewAni : ThemedWindow
    {
        public WindowPreviewAni(IList<PrivewAniData> items)
        {
            this.DataContext = new WindowPreviewAniViewModel(items);
            InitializeComponent();
        }
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow.Activate();
        }
        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}