using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.NPK.Studio.Themes
{
    internal static class Res
    {
        private static ImageSource _Image_16x12;

        public static ImageSource Image_16x16
        {
            get
            {
                if (_Image_16x12 == null)
                {
                    _Image_16x12 = (ImageSource)App.Current.FindResource("Image_16x12");
                    _Image_16x12?.Freeze();
                }
                return _Image_16x12;
            }
        }

        private static ImageSource _FolderClosed_16x;

        public static ImageSource FolderClosed_16x
        {
            get
            {
                if (_FolderClosed_16x == null)
                {
                    _FolderClosed_16x = (ImageSource)App.Current.FindResource("FolderClosed_16x");
                    _FolderClosed_16x?.Freeze();
                }
                return _FolderClosed_16x;
            }
        }

        private static ImageSource _FolderOpen_16x;

        public static ImageSource FolderOpen_16x
        {
            get
            {
                if (_FolderOpen_16x == null)
                {
                    _FolderOpen_16x = (ImageSource)App.Current.FindResource("FolderOpen_16x");
                    _FolderOpen_16x?.Freeze();
                }
                return _FolderOpen_16x;
            }
        }
    }
}