using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using PvfCode.NPK.Utils.Models.Enums;
using Swordfish.NET.Collections.Auxiliary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Windows.Media;

//using Utools;

namespace PvfCode.NPK.Utils.Handle
{
    public class SecondHandler : HandlerBase
    {
        public SecondHandler(ImagePack album) : base(album)
        {
        }

        public override Bitmap ConvertToBitmap(ImgFile entity)
        {
            var data = entity.Data;
            var type = entity.Type;
            var size = entity.Width * entity.Height * (type == ColorBits.ARGB_8888 ? 4 : 2);
            if (entity.CompressMode == CompressMode.ZLIB)
            {
                data = Zlib.Decompress(data, size);
            }
            return Bitmaps.FromArray(data, entity.Size, type);
        }

        public override byte[] ConvertToByte2(ImgFile entity, Size size2)
        {
            var data = entity.Data;
            var type = entity.Type;
            var size = entity.Width * entity.Height * (type == ColorBits.ARGB_8888 ? 4 : 2);
            if (entity.CompressMode == CompressMode.ZLIB)
            {
                data = Zlib.Decompress(data, size);
            }
            return Bitmaps.FromArray2(data, size2, type);
        }

        public override byte[] ConvertToByte(ImgFile entity)
        {
            if (entity.Type > ColorBits.LINK)
            {
                entity.Type -= 4;
            }
            if (entity.CompressMode > CompressMode.ZLIB)
            {
                entity.CompressMode = CompressMode.ZLIB;
            }
            return entity.Picture.ToArray(entity.Type);
        }

        public override void NewImage(int count, ColorBits type, int index)
        {
            if (count < 1) return;
            var array = new ImgFile[count];
            array[0] = new ImgFile(Pack)
            {
                Index = index
            };
            if (type != ColorBits.LINK) array[0].Type = type;
            for (var i = 1; i < count; i++)
            {
                array[i] = new ImgFile(Pack)
                {
                    Type = type
                };
                if (type == ColorBits.LINK)
                {
                    array[i].Target = array[0];
                }
                array[i].Index = index + i;
            }
            Pack.ImgList.InsertRange(index, array);
            //Pack.ImgList.Insert(index, array);
        }

        public override byte[] AdjustData()
        {
            using (var ms = new MemoryStream())
            {
                foreach (var entity in Pack.ImgList)
                {
                    ms.WriteInt((int)entity.Type);
                    if (entity.Type == ColorBits.LINK && entity.Target != null)
                    {
                        ms.WriteInt(entity.Target.Index);
                        continue;
                    }
                    ms.WriteInt((int)entity.CompressMode);
                    ms.WriteInt(entity.Width);
                    ms.WriteInt(entity.Height);
                    ms.WriteInt(entity.Length);
                    ms.WriteInt(entity.X);
                    ms.WriteInt(entity.Y);
                    ms.WriteInt(entity.FrameWidth);
                    ms.WriteInt(entity.FrameHeight);
                }
                Pack.IndexLength = ms.Length;
                foreach (var entity in Pack.ImgList)
                {
                    if (entity.Type == ColorBits.LINK)
                    {
                        continue;
                    }
                    ms.Write(entity.Data);
                }
                return ms.ToArray();
            }
        }

        public override bool CreateFromStream(Stream stream)
        {
            var dic = new Dictionary<ImgFile, int>();
            var pos = stream.Position + Pack.IndexLength;

            for (var i = 0; i < Pack.Count; i++)
            {
                var image = new ImgFile(Pack);
                image.Index = Pack.ImgList.Count;
                var val = stream.ReadInt();
                if (!ColorBitsHas.Contains(val))
                {
                    Pack.ImgList.Clear();
                    Pack.Count = 0;
                    throw new Exception("NPK已被加密 已忽略...");
                }
                image.Type = (ColorBits)val;
                Pack.ImgList.Add(image);
                if (image.Type == ColorBits.LINK)
                {
                    dic.Add(image, stream.ReadInt());
                    continue;
                }
                image.CompressMode = (CompressMode)stream.ReadInt();
                image.Width = stream.ReadInt();
                image.Height = stream.ReadInt();
                image.Length = stream.ReadInt();
                image.X = stream.ReadInt();
                image.Y = stream.ReadInt();
                image.FrameWidth = stream.ReadInt();
                image.FrameHeight = stream.ReadInt();
            }
            if (stream.Position < pos)
            {
                Pack.ImgList.Clear();
                return false;
            }

            foreach (var image in Pack.ImgList.ToArray())
            {
                if (image.Type == ColorBits.LINK)
                {
                    if (dic.ContainsKey(image) && dic[image] < Pack.ImgList.Count && dic[image] > -1 &&
                        dic[image] != image.Index)
                    {
                        image.Target = Pack.ImgList[dic[image]];
                        image.Size = image.Target.Size;
                        image.FrameSize = image.Target.FrameSize;
                        image.Location = image.Target.Location;
                    }
                    else
                    {
                        Pack.ImgList.Clear();
                        return false;
                    }
                    continue;
                }
                if (image.CompressMode == CompressMode.NONE)
                {
                    image.Length = image.Width * image.Height * (image.Type == ColorBits.ARGB_8888 ? 4 : 2);
                }
                //var n = image.TypeNum;
                var data = new byte[image.Length];
                var red = stream.Read(data);
                image.Data = data;
                //var sou =    image.GetImageSouce();
            }
            return true;
        }

        public override bool CreateFromStream2(Stream stream, Utools.ConcurrentHashSet<int> code, ConcurrentDictionary<int, ImageSource> outDic)
        {
            var dic = new Dictionary<ImgFile, int>();
            var pos = stream.Position + Pack.IndexLength;
            for (var i = 0; i < Pack.Count; i++)
            {
                var typeNum = stream.ReadInt();

                if (!ColorBitsHas.Contains(typeNum))
                {
                    Pack.ImgList.Clear();
                    Pack.Count = 0;
                    throw new Exception("NPK已被加密 已忽略...");
                }
                var type = (ColorBits)typeNum;
                var image = new ImgFile(Pack);
                image.Index = i;
                image.Type = type;
                Pack.ImgList.Add(image);
                if (!code.Contains(i))
                {
                    if (type == ColorBits.LINK)
                    {
                        dic.Add(image, stream.ReadInt());
                        continue;
                    }
                    else
                    {
                        image.CompressMode = (CompressMode)stream.ReadInt();
                        image.Width = stream.ReadInt();
                        image.Height = stream.ReadInt();
                        image.Length = stream.ReadInt();
                        stream.Position += 16;
                    }

                    continue;
                }

                if (image.Type == ColorBits.LINK)
                {
                    dic.Add(image, stream.ReadInt());
                    continue;
                }
                image.CompressMode = (CompressMode)stream.ReadInt();
                image.Width = stream.ReadInt();
                image.Height = stream.ReadInt();
                image.Length = stream.ReadInt();
                stream.Position += 16;
            }
            if (stream.Position < pos)
            {
                Pack.ImgList.Clear();
                return false;
            }
            foreach (var image in Pack.ImgList.ToArray())
            {
                if (image.Type == ColorBits.LINK)
                {
                    if (dic.ContainsKey(image) && dic[image] < Pack.ImgList.Count && dic[image] > -1 &&
                        dic[image] != image.Index)
                    {
                        image.Target = Pack.ImgList[dic[image]];
                        image.Size = image.Target.Size;
                        image.FrameSize = image.Target.FrameSize;
                        image.Location = image.Target.Location;
                    }
                    else
                    {
                        Pack.ImgList.Clear();
                        return false;
                    }
                    continue;
                }
                if (image.CompressMode == CompressMode.NONE)
                {
                    image.Length = image.Width * image.Height * (image.Type == ColorBits.ARGB_8888 ? 4 : 2);
                }
                if (!code.Contains(image.Index))
                {
                    stream.Position += image.Length;
                    continue;
                }
                //var n = image.TypeNum;
                var data = new byte[image.Length];
                stream.Read(data);
                image.Data = data;
                var sou = image.GetImageSouce();
                sou.Freeze();

                outDic.TryAdd(image.Index, sou);
            }

            return true;
        }

        public override void ConvertToVersion(ImgVersion version)
        {
            if (version == ImgVersion.Ver4 || version == ImgVersion.Ver6)
            {
                Pack.ImgList.ForEach(item => item.Type = ColorBits.ARGB_1555);
            }
        }
    }
}