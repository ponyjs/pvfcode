using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PvfCode.Converts
{
    public class ConverterUrlToImageSource : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return null;
            }
            var url = value.ToString();
            if (url.ToLower().Contains("http://") || url.ToLower().Contains("https://"))
            {
                return UrlToImageSource(url);
            }
            else
            {
                var bytes = Utools.ImageHelper.Base64ImageToBytes(url);
                return ImageSourceUtils.ConvertByteArrayToBitmapImage(bytes);
                //base64
            }
        }

        private ImageSource UrlToImageSource(string? url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return null;
            }
            try
            {
                BitmapImage bitImage = new BitmapImage();
                bitImage.BeginInit();
                bitImage.UriSource = new Uri(url, UriKind.Absolute);
                bitImage.DecodePixelWidth = 300;
                bitImage.EndInit();
                return bitImage;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}