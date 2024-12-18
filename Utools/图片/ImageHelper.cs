using System;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;

namespace Utools
{
    public class ImageHelper
    {
        public static byte[] Base64ImageToBytes(string baseImageUrl)
        {
            if (string.IsNullOrEmpty(baseImageUrl))
            {
                return null;
            }

            var baseString = baseImageUrl.Replace("data:image/jpeg;base64,", string.Empty)
                 .Replace("data:image/bmp;base64,", string.Empty)
                   .Replace("data:image/jpg;base64,", string.Empty)
                     .Replace("data:image/png;base64,", string.Empty)
                             .Replace("data:image/gif;base64,", string.Empty);
            return Convert.FromBase64String(baseString);
        }

        public static string BytesToBase64Image(byte[] imageBytes)
        {
            if (imageBytes == null)
            {
                return string.Empty;
            }
            var base64 = Convert.ToBase64String(imageBytes);
            return "data:image/jpeg;base64," + base64;
        }

        public static byte[] BitmapToBytes(Bitmap bitmap)
        {
            // 1.先将BitMap转成内存流
            MemoryStream ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Bmp);
            ms.Seek(0, SeekOrigin.Begin);
            // 2.再将内存流转成byte[]并返回
            byte[] bytes = new byte[ms.Length];
            ms.Read(bytes, 0, bytes.Length);
            ms.Dispose();
            return bytes;
        }

        public static PixelFormat[] pixelFormats = new PixelFormat[]
{
    PixelFormat.Format8bppIndexed,
    PixelFormat.Format16bppArgb1555,
    PixelFormat.Format32bppArgb,
    PixelFormat.Format64bppArgb
};

        //public static Bitmap ComBit(Bitmap oldBitmap)
        //{
        //    //用指定的位深度复制Bitmap
        //    Bitmap newBitmap = oldBitmap.Clone(new Rectangle(oldBitmap.Width, oldBitmap.Height), pixelFormats);
        //}
    }
}