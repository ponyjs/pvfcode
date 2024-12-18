using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PvfCode.Controls.AvatarControl
{
    /// <summary>
    /// AvatarControlEx.xaml 的交互逻辑
    /// </summary>
    public partial class AvatarControlEx : UserControl
    {
        public AvatarControlEx()
        {
            InitializeComponent();
        }

        public ImageSource ImageSource
        {
            get { return (ImageSource)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ImageSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(AvatarControlEx), new PropertyMetadata(null));
    }
}