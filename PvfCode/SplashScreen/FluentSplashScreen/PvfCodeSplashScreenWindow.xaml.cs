using DevExpress.Xpf.Core;
using System.Windows;

namespace PvfCode.SplashScreen
{
    /// <summary>
    /// Interaction logic for PvfCodeSplashScreenWindow.xaml
    /// </summary>
    public partial class PvfCodeSplashScreenWindow : SplashScreenWindow
    {
        public PvfCodeSplashScreenWindow()
        {
            InitializeComponent();
            PART_SubTitle.Text = Application.ResourceAssembly.GetName().Version.ToString();
        }
    }
}