using PvfCode.NPK.Utils.Coder.GIF;
using PvfCode.NPK.Utils.Models.Enums;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

using System.Windows.Media.Imaging;

namespace PvfCode.NPK.Utils.Lib
{
    public static class Bitmaps
    {
        /// <summary>
        ///     图片扫描
        /// </summary>
        /// <param name="bmp"></param>
        /// <returns>返回实际有色彩数据的最小矩形范围</returns>
        public static Rectangle Scan(this Bitmap bmp)
        {
            var up = bmp.Height;
            var down = 0;
            var left = bmp.Width;
            var right = 0;
            var data = bmp.ToArray();
            for (var i = 0; i < bmp.Width; i++)
                for (var j = 0; j < bmp.Height; j++)
                    for (var k = 0; k < 4; k++)
                    {
                        var tp = data[(j * bmp.Width + i) * 4 + k];
                        if (tp != 0)
                        {
                            up = up > j ? j : up;
                            left = left > i ? i : left;
                            down = down < j ? j : down;
                            right = right < i ? i : right;
                            break;
                        }
                    }
            var width = Math.Abs(right - left + 1); //最小=1
            var height = Math.Abs(down - up + 1);
            return new Rectangle(left, up, width, height);
        }

        public static Bitmap Canvas(this Bitmap bmp, Rectangle rect)
        {
            var image = new Bitmap(rect.Width, rect.Height);
            using (var g = Graphics.FromImage(image))
            {
                g.DrawImage(bmp, rect.X, rect.Y);
            }
            return image;
        }

        public static Bitmap Trim(this Bitmap bmp)
        {
            var rct = bmp.Scan();
            var image = new Bitmap(rct.Width, rct.Height);
            var g = Graphics.FromImage(image);
            var empty = new Rectangle(Point.Empty, rct.Size);
            g.DrawImage(bmp, empty, rct, GraphicsUnit.Pixel);
            g.Dispose();
            return image;
        }

        /// <summary>
        ///     线性减淡
        /// </summary>
        /// <see>
        ///     <cref>https://www.cnblogs.com/godzza/p/7428080.html</cref>
        /// </see>
        /// <param name="bmp"></param>
        /// <returns></returns>
        /// LinearBrun
        public static Bitmap LinearDodge(this Bitmap bmp)
        {
            var data = ToArray(bmp);
            for (var i = 0; i < data.Length; i += 4)
            {
                var max = Math.Max(data[i], Math.Max(data[i + 1], data[i + 2]));
                var sub = (byte)(0xff - max);
                data[i + 3] = Math.Min(data[i + 3], max);
                data[i + 2] += sub;
                data[i + 1] += sub;
                data[i + 0] += sub;
            }
            bmp = FromArray(data, bmp.Size);
            return bmp;
        }

        public static void LinearBrun(this byte[] bytes)
        {
            for (var i = 0; i < bytes.Length; i += 4)
            {
                var max = Math.Max(bytes[i], Math.Max(bytes[i + 1], bytes[i + 2]));
                var sub = (byte)(0xff - max);
                bytes[i + 3] = Math.Min(bytes[i + 3], max);
                bytes[i + 2] += sub;
                bytes[i + 1] += sub;
                bytes[i + 0] += sub;
            }
        }

        /// <summary>
        ///     线性减淡
        /// </summary>
        /// <see>
        ///     <cref>https://www.cnblogs.com/godzza/p/7428080.html</cref>
        /// </see>
        /// <param name="bmp"></param>
        /// <returns></returns>
        /// LinearDodge
        public static Bitmap LinearBrun(this Bitmap bmp)
        {
            var data = ToArray(bmp);
            for (var i = 0; i < data.Length; i += 4)
            {
                var min = Math.Min(data[i], Math.Max(data[i + 1], data[i + 2]));
                data[i + 3] = Math.Max(data[i + 3], min);
                data[i + 2] = Math.Max((byte)0, (byte)(data[i + 2] - min));
                data[i + 1] = Math.Max((byte)0, (byte)(data[i + 1] - min));
                data[i + 0] = Math.Max((byte)0, (byte)(data[i + 2] - min));
            }
            bmp = FromArray(data, bmp.Size);
            return bmp;
        }

        public static Bitmap Dye(this Bitmap bmp, Color color)
        {
            var data = ToArray(bmp);
            for (var i = 0; i < data.Length; i += 4)
            {
                var a = data[i + 3];
                var r = data[i + 2];
                var g = data[i + 1];
                var b = data[i + 0];

                a = (byte)(Math.Min(a, color.A) / (color.A + 1.0) * color.A);
                r = (byte)(Math.Min(r, color.R) / (color.R + 1.0) * color.R);
                g = (byte)(Math.Min(g, color.G) / (color.G + 1.0) * color.G);
                b = (byte)(Math.Min(b, color.B) / (color.B + 1.0) * color.B);

                data[i + 3] = a;
                data[i + 2] = r;
                data[i + 1] = g;
                data[i + 0] = b;
            }
            bmp = FromArray(data, bmp.Size);
            return bmp;
        }

        /// <summary>
        /// WPF图片染色
        /// </summary>
        /// <returns></returns>
        public static byte[] ImageDye(this byte[] data, System.Windows.Media.Color color)
        {
            for (var i = 0; i < data.Length; i += 4)
            {
                var a = data[i + 3];
                var r = data[i + 2];
                var g = data[i + 1];
                var b = data[i + 0];

                a = (byte)(Math.Min(a, color.A) / (color.A + 1.0) * color.A);
                r = (byte)(Math.Min(r, color.R) / (color.R + 1.0) * color.R);
                g = (byte)(Math.Min(g, color.G) / (color.G + 1.0) * color.G);
                b = (byte)(Math.Min(b, color.B) / (color.B + 1.0) * color.B);

                data[i + 3] = a;
                data[i + 2] = r;
                data[i + 1] = g;
                data[i + 0] = b;
            }
            return data;
        }

        public static Bitmap Star(this Bitmap bmp, decimal scale)
        {
            var size = bmp.Size.Star(scale);
            var image = new Bitmap(size.Width, size.Height);
            using (var g = Graphics.FromImage(image))
            {
                g.DrawImage(bmp, new Rectangle(Point.Empty, size));
            }
            return image;
        }

        /// <summary>
        ///     将Bitmap转换为rgb数组
        /// </summary>
        /// <param name="bmp"></param>
        /// <returns></returns>
        public static byte[] ToArray(this Bitmap bmp)
        {
            ToArray(bmp, out var data);
            return data;
        }

        public static void ToArray(this Bitmap bmp, out byte[] data)
        {
            data = new byte[bmp.Width * bmp.Height * 4];
            var bmpData = bmp.LockBits(new Rectangle(Point.Empty, bmp.Size), ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb);
            Marshal.Copy(bmpData.Scan0, data, 0, data.Length);
            bmp.UnlockBits(bmpData);
        }

        public static byte[] ToArray(this Bitmap bmp, ColorBits type)
        {
            var data = bmp.ToArray();
            var ms = new MemoryStream();
            for (var i = 0; i < data.Length; i += 4)
            {
                var temp = new byte[4];
                Array.Copy(data, i, temp, 0, 4);
                Colors.WriteColor(ms, temp, type);
            }
            ms.Close();
            return ms.ToArray();
        }

        /// <summary>
        ///     将rgb数组转换为Bitmap
        /// </summary>
        /// <param name="data"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static Bitmap FromArray(this byte[] data, Size size)
        {
            var bmp = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);
            var bmpData = bmp.LockBits(new Rectangle(Point.Empty, size), ImageLockMode.WriteOnly,
                PixelFormat.Format32bppArgb);
            Marshal.Copy(data, 0, bmpData.Scan0, data.Length);
            bmp.UnlockBits(bmpData);
            return bmp;
        }

        /// <summary>
        ///     将rgb数组转换为Bitmap
        /// </summary>
        /// <param name="data"></param>
        /// <param name="size"></param>
        /// <param name="bits"></param>
        /// <returns></returns>
        public static Bitmap FromArray(byte[] data, Size size, ColorBits bits)
        {
            var ms = new MemoryStream(data);
            data = new byte[size.Width * size.Height * 4];
            for (var i = 0; i < data.Length; i += 4)
            {
                Colors.ReadColor(ms, bits, data, i);
            }
            ms.Close();
            return FromArray(data, size);
        }

        public static byte[] FromArray2(byte[] data, Size size, ColorBits bits)
        {
            using (var ms = new MemoryStream(data))
            {
                data = new byte[size.Width * size.Height * 4];
                for (var i = 0; i < data.Length; i += 4)
                {
                    Colors.ReadColor(ms, bits, data, i);
                }
                return data;
            }
        }

        public static Bitmap[] ReadGif(string path)
        {
            using (var fs = File.OpenRead(path))
            {
                return ReadGif(fs);
            }
        }

        public static Bitmap[] ReadGif(Stream stream)
        {
            var decoder = new GifDecoder();
            decoder.Read(stream);
            var count = decoder.GetFrameCount();
            var array = new Bitmap[count];
            for (var i = 0; i < count; i++)
            {
                array[i] = new Bitmap(decoder.GetFrame(i));
            }
            return array;
        }

        public static void WriteGif(string path, Image[] array, Color transparent, int delay = 75)
        {
            var encoder = new AnimatedGifEncoder();
            encoder.Start();
            encoder.SetDelay(75);
            encoder.SetTransparent(transparent);
            foreach (var a in array) encoder.AddFrame(a);
            encoder.Finish();
            encoder.Output(path);
        }

        public static System.Windows.Media.ImageSource ToBitmapSourceA(this Bitmap bitmap)
        {
            return CreateBitmapSourceFromGdiBitmap(bitmap);
            //using (MemoryStream stream = new MemoryStream())
            //{
            //    bitmap.Save(stream, ImageFormat.Bmp);
            //    stream.Position = 0;

            //    BitmapImage bitmapImage = new BitmapImage();
            //    bitmapImage.BeginInit();
            //    bitmapImage.StreamSource = stream;
            //    bitmapImage.EndInit();

            //    return bitmapImage;
            //}
        }

        public static BitmapSource CreateBitmapSourceFromGdiBitmap(Bitmap bitmap)
        {
            if (bitmap == null)
                return null;

            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            var bitmapData = bitmap.LockBits(
                rect,
                ImageLockMode.ReadWrite,
                PixelFormat.Format32bppArgb);

            try
            {
                var size = (rect.Width * rect.Height) * 4;

                return BitmapSource.Create(
                    bitmap.Width,
                    bitmap.Height,
                    bitmap.HorizontalResolution,
                    bitmap.VerticalResolution,
                 System.Windows.Media.PixelFormats.Bgra32,
                    null,
                    bitmapData.Scan0,
                    size,
                    bitmapData.Stride);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }
        }

        public static BitmapSource ByteArrayToBitmapSource2(this byte[] bytes, int width, int height)
        {
            var pixelFormat = System.Windows.Media.PixelFormats.Bgra32;
            int stride = width * pixelFormat.BitsPerPixel / 8;
            return BitmapSource.Create(width, height, 0, 0,
                pixelFormat, null, bytes, stride);
        }

        private static Bitmap Blur(Bitmap image, Rectangle rectangle, Int32 blurSize)
        {
            Bitmap blurred = new Bitmap(image.Width, image.Height);

            // make an exact copy of the bitmap provided
            using (Graphics graphics = Graphics.FromImage(blurred))
                graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height),
                    new Rectangle(0, 0, image.Width, image.Height), GraphicsUnit.Pixel);

            // look at every pixel in the blur rectangle
            for (int xx = rectangle.X; xx < rectangle.X + rectangle.Width; xx++)
            {
                for (int yy = rectangle.Y; yy < rectangle.Y + rectangle.Height; yy++)
                {
                    int avgR = 0, avgG = 0, avgB = 0;
                    int blurPixelCount = 0;

                    // average the color of the red, green and blue for each pixel in the
                    // blur size while making sure you don't go outside the image bounds
                    for (int x = xx; (x < xx + blurSize && x < image.Width); x++)
                    {
                        for (int y = yy; (y < yy + blurSize && y < image.Height); y++)
                        {
                            Color pixel = blurred.GetPixel(x, y);

                            avgR += pixel.R;
                            avgG += pixel.G;
                            avgB += pixel.B;

                            blurPixelCount++;
                        }
                    }

                    avgR = avgR / blurPixelCount;
                    avgG = avgG / blurPixelCount;
                    avgB = avgB / blurPixelCount;

                    // now that we know the average for the blur size, set each pixel to that color
                    for (int x = xx; x < xx + blurSize && x < image.Width && x < rectangle.Width; x++)
                        for (int y = yy; y < yy + blurSize && y < image.Height && y < rectangle.Height; y++)
                            blurred.SetPixel(x, y, Color.FromArgb(avgR, avgG, avgB));
                }
            }

            return blurred;
        }
    }
}