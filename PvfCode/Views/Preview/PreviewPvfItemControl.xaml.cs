using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PvfCode.Views.Preview
{
    /// <summary>
    /// PreviewPvfItemControl.xaml 的交互逻辑
    /// </summary>
    public partial class PreviewPvfItemControl : UserControl
    {
        public PreviewPvfItemControl()
        {
            InitializeComponent();
        }

        public object ContentEx
        {
            get { return (object)GetValue(ContentExProperty); }
            set { SetValue(ContentExProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentEx.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentExProperty =
            DependencyProperty.Register("ContentEx", typeof(object), typeof(PreviewPvfItemControl), new PropertyMetadata(null));
    }
}