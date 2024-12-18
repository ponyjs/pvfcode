using DevExpress.Xpf.Core;
using System.Windows;

namespace PvfCode.Controls.TextEditorFolder
{
    /// <summary>
    /// Interaction logic for WindowGotoLine.xaml
    /// </summary>
    public partial class WindowGotoLine : ThemedWindow
    {
        public WindowGotoLine()
        {
            this.DataContext = this;
            InitializeComponent();
        }

        public int Offset
        {
            get { return (int)GetValue(OffsetProperty); }
            set { SetValue(OffsetProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Offset.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty OffsetProperty =
            DependencyProperty.Register("Offset", typeof(int), typeof(WindowGotoLine), new PropertyMetadata(0));

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}