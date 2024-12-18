using System.Windows;
using System.Windows.Controls;

namespace PvfCode.Views
{
    /// <summary>
    /// ViewOutPut.xaml 的交互逻辑
    /// </summary>
    public partial class ViewOutPut : UserControl
    {
        //private OffsetColorizer offsetColorizer = new OffsetColorizer();

        public ViewOutPut()
        {
            InitializeComponent();
            this.Loaded += ViewOutPut_Loaded;
        }

        private void ViewOutPut_Loaded(object sender, RoutedEventArgs e)
        {
            //this.editor.TextArea.TextView.LineTransformers.Add(offsetColorizer);
        }

        private void BarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            //offsetColorizer.add
        }
    }
}