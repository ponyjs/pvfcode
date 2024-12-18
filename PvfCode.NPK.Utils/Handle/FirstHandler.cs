using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using PvfCode.NPK.Utils.Models.Enums;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;

namespace PvfCode.NPK.Utils.Handle
{
    public class FirstHandler : SecondHandler
    {
        public FirstHandler(ImagePack album) : base(album)
        {
        }

        public override byte[] AdjustData()
        {
            using (var ms = new MemoryStream())
            {
                ms.WriteString(NpkCoder.IMAGE_FLAG);
                ms.Write(new byte[6]);
                ms.WriteInt((int)Pack.Version);
                ms.WriteInt(Pack.Count);
                foreach (var entity in Pack.ImgList)
                {
                    ms.WriteInt((int)entity.Type);
                    if (entity.Type == ColorBits.LINK)
                    {
                        ms.WriteInt(entity.Target.Index);
                        continue;
                    }
                    ms.WriteInt((int)entity.CompressMode);
                    ms.WriteInt(entity.Size.Width);
                    ms.WriteInt(entity.Size.Height);
                    ms.WriteInt(entity.Length);
                    ms.WriteInt(entity.Location.X);
                    ms.WriteInt(entity.Location.Y);
                    ms.WriteInt(entity.FrameSize.Width);
                    ms.WriteInt(entity.FrameSize.Height);
                    ms.Write(entity.Data);
                }
                Pack.IndexLength = ms.Length;
                return ms.ToArray();
            }
        }

        public override bool CreateFromStream(Stream stream)
        {
            Pack.IndexLength = stream.ReadInt();
            stream.Seek(2);
            Pack.Version = (ImgVersion)stream.ReadInt();
            Pack.Count = stream.ReadInt();
            var dic = new Dictionary<ImgFile, int>();
            for (var i = 0; i < Pack.Count; i++)
            {
                var typeNum = stream.ReadInt();
                if (!ColorBitsHas.Contains(typeNum))
                {
                    Pack.ImgList.Clear();
                    Pack.Count = 0;
                    throw new Exception("NPK已被加密 已忽略...");
                }
                var image = new ImgFile(Pack)
                {
                    Index = Pack.ImgList.Count,
                    Type = (ColorBits)typeNum
                };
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
                if (image.CompressMode == CompressMode.NONE)
                {
                    image.Length = image.Size.Width * image.Size.Height * (image.Type == ColorBits.ARGB_8888 ? 4 : 2);
                }
                var data = new byte[image.Length];
                stream.Read(data);
                image.Data = data;
            }

            foreach (var image in Pack.ImgList)
            {
                if (image.Type == ColorBits.LINK)
                {
                    if (dic.ContainsKey(image) && dic[image] > -1 && dic[image] < Pack.ImgList.Count &&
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
                }
            }
            return true;
        }

        public override bool CreateFromStream2(Stream stream, Utools.ConcurrentHashSet<int> code, ConcurrentDictionary<int, ImageSource> outDic)
        {
            Pack.IndexLength = stream.ReadInt();
            stream.Seek(2);
            Pack.Version = (ImgVersion)stream.ReadInt();
            Pack.Count = stream.ReadInt();
            var dic = new Dictionary<ImgFile, int>();

            for (var i = 0; i < Pack.Count; i++)
            {
                var typeNum = stream.ReadInt();
                if (!ColorBitsHas.Contains(typeNum))
                {
                    Pack.ImgList.Clear();
                    Pack.Count = 0;
                    throw new Exception("NPK已被加密 已忽略...");
                }
                var image = new ImgFile(Pack)
                {
                    Index = Pack.ImgList.Count,
                    Type = (ColorBits)typeNum
                };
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
                if (image.CompressMode == CompressMode.NONE)
                {
                    image.Length = image.Size.Width * image.Size.Height * (image.Type == ColorBits.ARGB_8888 ? 4 : 2);
                }
                var data = new byte[image.Length];
                stream.Read(data);
                image.Data = data;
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
                //var data = new byte[image.Length];
                //stream.Read(data);
                //image.Data = data;
                var sou = image.GetImageSouce();
                sou.Freeze();

                outDic.TryAdd(image.Index, sou);
            }

            //foreach (var image in Pack.ImgList)
            //{
            //    if (image.Type == ColorBits.LINK)
            //    {
            //        if (dic.ContainsKey(image) && dic[image] > -1 && dic[image] < Pack.ImgList.Count &&
            //            dic[image] != image.Index)
            //        {
            //            image.Target = Pack.ImgList[dic[image]];
            //            image.Size = image.Target.Size;
            //            image.FrameSize = image.Target.FrameSize;
            //            image.Location = image.Target.Location;
            //        }
            //        else
            //        {
            //            Pack.ImgList.Clear();
            //            return false;
            //        }
            //    }
            //}
            return true;
        }
    }
}