using PvfCode.NPK.Utils.Coder;
using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.Models
{
    /// <summary>
    ///     DDS文件信息
    /// </summary>
    public class Texture
    {
        private Bitmap _image;
        public int Index { set; get; }
        public int Width { set; get; } = 4;
        public int Height { set; get; } = 4;
        public int Length { set; get; }
        public int FullLength { set; get; }
        public byte[] Data { set; get; }
        public TextureVersion Version { set; get; } = TextureVersion.Dxt1;
        public ColorBits Type { set; get; } = ColorBits.DXT_1;

        public Bitmap Pictrue
        {
            get
            {
                if (_image != null) return _image;
                var data = Zlib.Decompress(Data, FullLength);
                if (Type < ColorBits.LINK)
                {
                    return Bitmaps.FromArray(data, new Size(Width, Height), Type);
                }
                var dds = DdsDecoder.Decode(data);
                data = dds.DdsMipmaps[0].Data;
                var bmp = Bitmaps.FromArray(data, new Size(Width, Height));
                return bmp;
            }
            set => _image = value;
        }

        public static Texture CreateFromBitmap(ImgFile sprite)
        {
            var bmp = sprite.Picture;
            var type = sprite.Type;
            if (type > ColorBits.LINK) type -= 4;
            var data = bmp.ToArray(type);
            var fullLength = data.Length;
            var width = bmp.Width;
            var height = bmp.Height;
            data = Zlib.Compress(data);
            var dds = new Texture
            {
                Data = data,
                FullLength = fullLength,
                Length = data.Length,
                Width = width,
                Height = height,
                Type = type
            };
            return dds;
        }
    }
}