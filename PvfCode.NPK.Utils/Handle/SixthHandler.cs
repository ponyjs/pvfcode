using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using PvfCode.NPK.Utils.Models.Enums;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace PvfCode.NPK.Utils.Handle
{
    public class SixthHandler : SecondHandler
    {
        public SixthHandler(ImagePack album) : base(album)
        {
        }

        public override Bitmap ConvertToBitmap(ImgFile entity)
        {
            var data = entity.Data;
            var size = entity.Width * entity.Height;
            if (entity.Type == ColorBits.ARGB_1555 && entity.CompressMode == CompressMode.ZLIB)
            {
                data = Zlib.Decompress(data, size);
                var table = Pack.CurrentTable;
                if (table.Count > 0)
                {
                    using (var os = new MemoryStream())
                    {
                        foreach (var i in data)
                        {
                            os.WriteColor(table[i % table.Count], ColorBits.ARGB_8888);
                        }
                        data = os.ToArray();
                    }
                    return Bitmaps.FromArray(data, entity.Size);
                }
            }
            return base.ConvertToBitmap(entity);
        }

        public override byte[] ConvertToByte(ImgFile entity)
        {
            if (entity.CompressMode == CompressMode.NONE) return base.ConvertToByte(entity);
            var data = entity.Picture.ToArray();
            var ms = new MemoryStream();
            var table = Pack.CurrentTable;
            for (var i = 0; i < data.Length && table.Count <= 256; i += 4)
            {
                var color = Color.FromArgb(data[i + 3], data[i + 2], data[i + 1], data[i]);
                if (!table.Contains(color))
                {
                    table.Add(color);
                }
                ms.WriteByte((byte)table.IndexOf(color));
            }
            ms.Close();
            data = ms.ToArray();
            if (data.Length < 2)
            {
                data = new byte[2];
            }
            return data;
        }

        public override byte[] AdjustData()
        {
            using (var ms = new MemoryStream())
            {
                ms.WriteInt(Pack.Tables.Count);
                foreach (var table in Pack.Tables)
                {
                    ms.WriteInt(table.Count);
                    Colors.WritePalette(ms, table);
                }
                ms.Write(base.AdjustData());
                return ms.ToArray();
            }
        }

        public override void ConvertToVersion(ImgVersion version)
        {
            if (version > ImgVersion.Ver2 && version != ImgVersion.Ver5) return;
            foreach (var item in Pack.ImgList)
            {
                if (item.Type != ColorBits.LINK)
                {
                    item.Type = ColorBits.ARGB_8888;
                }
            }
        }

        public override bool CreateFromStream(Stream stream)
        {
            var size = stream.ReadInt();
            Pack.Tables = new List<List<Color>>();
            for (var i = 0; i < size; i++)
            {
                var count = stream.ReadInt();
                var table = Colors.ReadPalette(stream, count);
                Pack.Tables.Add(table.ToList());
            }
            return base.CreateFromStream(stream);
        }
    }
}