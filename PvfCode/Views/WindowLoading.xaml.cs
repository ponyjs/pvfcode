using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using System.Threading;
using System.Windows.Input;

namespace PvfCode
{
    /// <summary>
    /// Interaction logic for WindowLoading.xaml
    /// </summary>
    public partial class WindowLoading : ThemedWindow
    {
        public WindowLoading(string text)
        {
            this.DataContext = new WindowLoadingViewModel(text);
            InitializeComponent();
        }

        public WindowLoading(string text, CancellationTokenSource cancellationTokenSource)
        {
            this.DataContext = new WindowLoadingViewModel(text, cancellationTokenSource);
            InitializeComponent();
        }

        private void ThemedWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Escape)//Esc键
            {
                this.Close();
            }
        }
    }

    public class WindowLoadingViewModel : ViewModelBase
    {
        public bool ShowStopButton { get; set; }
        public string Text { get; set; }

        private readonly CancellationTokenSource TaskCancellationTokenSource;

        public WindowLoadingViewModel(string text)
        {
            this.Text = text;
        }

        public WindowLoadingViewModel(string text, CancellationTokenSource cancellationTokenSource)
        {
            ShowStopButton = true;
            this.Text = text;
            this.TaskCancellationTokenSource = cancellationTokenSource;
        }

        [Command]
        public void OnStop()
        {
            TaskCancellationTokenSource.Cancel();
        }
    }
}