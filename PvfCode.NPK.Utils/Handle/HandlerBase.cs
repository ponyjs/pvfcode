using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using PvfCode.NPK.Utils.Models.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Utools;

namespace PvfCode.NPK.Utils.Handle
{
    public abstract class HandlerBase
    {
        public HashSet<int> ColorBitsHas = new HashSet<int>() { 0, 14, 15, 16, 17, 18, 19, 20 };
        private static readonly Dictionary<ImgVersion, Type> Dic = new Dictionary<ImgVersion, Type>();

        static HandlerBase()
        {
            Regisity();
        }

        [LSIgnore] public ImagePack Pack;

        public HandlerBase(ImagePack album)
        {
            Pack = album;
        }

        public static List<ImgVersion> Versions => Dic.Keys.ToList();

        public ImgVersion Version { get; } = ImgVersion.Ver2;

        public static HandlerBase CreateHandler(ImgVersion version, ImagePack album)
        {
            //这里有BUG
            var type = Dic[version];
            return type.CreateInstance(album) as HandlerBase;
        }

        /// <summary>
        ///     从流初始化(默认读取)
        /// </summary>
        /// <param name="stream"></param>
        public abstract bool CreateFromStream(Stream stream);

        public virtual bool CreateFromStream2(Stream stream, ConcurrentHashSet<int> code, ConcurrentDictionary<int, ImageSource> outDic)
        {
            return false;
        }

        /// <summary>
        ///     将字节集转换为图片
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public abstract Bitmap ConvertToBitmap(ImgFile entity);

        public abstract byte[] ConvertToByte2(ImgFile entity, Size size2);

        /// <summary>
        ///     将图片转换为字节集
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public abstract byte[] ConvertToByte(ImgFile entity);

        /// <summary>
        ///     新建指定个数的贴图
        /// </summary>
        /// <param name="count"></param>
        /// <param name="type"></param>
        /// <param name="index"></param>
        public virtual void NewImage(int count, ColorBits type, int index)
        { }

        /// <summary>
        ///     校正数据
        /// </summary>
        public void Adjust()
        {
            foreach (var entity in Pack.ImgList)
            {
                entity.Adjust();
            }
            Pack.Count = Pack.ImgList.Count;
            var ms = new MemoryStream();
            var data = AdjustData();
            if (Pack.Version > ImgVersion.Ver1)
            {
                ms.WriteString(NpkCoder.IMG_FLAG);
                ms.WriteLong(Pack.IndexLength);
                ms.WriteInt((int)Pack.Version);
                ms.WriteInt(Pack.Count);
            }
            ms.Write(data);
            ms.Close();
            Pack.Data = ms.ToArray();
            Pack.Length = Pack.Data.Length;
        }

        /// <summary>
        ///     注册版本处理器
        /// </summary>
        /// <param name="version"></param>
        /// <param name="type"></param>
        public static void Regisity(ImgVersion version, Type type)
        {
            if (Dic.ContainsKey(version))
            {
                Dic.Remove(version);
            }
            Dic.Add(version, type);
        }

        public static void Regisity()
        {
            Regisity(ImgVersion.Other, typeof(OtherHandler));
            Regisity(ImgVersion.Ver1, typeof(FirstHandler));
            Regisity(ImgVersion.Ver2, typeof(SecondHandler));
            Regisity(ImgVersion.Ver4, typeof(FourthHandler));
            Regisity(ImgVersion.Ver5, typeof(FifthHandler));
            Regisity(ImgVersion.Ver6, typeof(SixthHandler));
        }

        public virtual void ConvertToVersion(ImgVersion version)
        { }

        public virtual byte[] AdjustData()
        {
            return new byte[0];
        }
    }
}