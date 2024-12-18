using DevExpress.Xpf.Core;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for ViewScriptEditor.xaml
    /// </summary>
    public partial class ViewScriptEditor : ThemedWindow
    {
        public ViewScriptEditor(ViewScriptEditorViewModel vm)
        {
            this.DataContext = vm;
            InitializeComponent();

            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.Height = h * 0.6;
            this.Width = w * 0.6;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            var vm = (ViewScriptEditorViewModel)this.DataContext;
            vm.Dispose();
            this.DataContext = null;
            App.Current.MainWindow.Activate(); ;
        }
    }
}