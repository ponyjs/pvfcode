using DevExpress.Xpf.Core;
using PvfCode.ViewModels;
using System.Windows;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for WindowAbout.xaml
    /// </summary>
    public partial class WindowAbout : ThemedWindow
    {
        public WindowAbout()
        {
            this.DataContext = new WindowAboutViewModel();
            InitializeComponent();
            labelVersion.Content = Application.ResourceAssembly.GetName().Version.ToString();
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Height = h * 0.4;
            this.Width = w * 0.4;
            //this.MaxHeight = h * 0.7;
        }
    }
}