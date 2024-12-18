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
using System.Windows.Shapes;
using DevExpress.Xpf.Core;

namespace PvfCode.ViewModels.DocumentFolder.AniNpkLineElement
{
    /// <summary>
    /// Interaction logic for WindowPrivewNpkImg.xaml
    /// </summary>
    public partial class WindowPrivewNpkImg : ThemedWindow
    {
        public WindowPrivewNpkImg(string imgPath, string npkFilePath, int index)
        {
            this.DataContext = new WindowPrivewNpkImgViewModel(imgPath, npkFilePath, index);
            InitializeComponent();
        }
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow.Activate();
        }
    }
}