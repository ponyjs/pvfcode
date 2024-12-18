using PvfCode.NPK.Utils.Handle;
using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models.Enums;
using Swordfish.NET.Collections;
using Swordfish.NET.Collections.Auxiliary;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

//using System.Windows.Media;

namespace PvfCode.NPK.Utils.Models
{
    /// <summary>
    /// Image包
    /// </summary>
    public class ImagePack : NpkTreeBase
    {
        public ImagePack()
        {
            this.ImgList = new ConcurrentObservableCollection<ImgFile>();
        }

        /// <summary>
        ///     文件路径
        /// </summary>
        public string Path { set; get; } = string.Empty;

        public string Name
        {
            get => Path.GetSuffix();
            set => Path = Path.Replace(Name, value);
        }

        /// <summary>
        ///     处理器
        /// </summary>
        [LSIgnore]
        public HandlerBase Handler { get; set; }

        /// <summary>
        ///     文件数据
        /// </summary>
        public byte[] Data { get; set; }

        /// <summary>
        /// 贴图个数
        /// </summary>
        public int Count
        {
            get { return GetProperty(() => Count); }
            set { SetProperty(() => Count, value); }
        }

        /// <summary>
        ///     文件数据长度
        /// </summary>
        public int Length { get; set; }

        /// <summary>
        ///     文件所在偏移量
        /// </summary>
        public int Offset { set; get; }

        /// <summary>
        ///     索引信息长度
        /// </summary>
        public long IndexLength { set; get; }

        /// <summary>
        /// 贴图列表
        /// </summary>
        public ConcurrentObservableCollection<ImgFile> ImgList { get; set; }

        /// <summary>
        ///     文件版本
        /// </summary>
        public ImgVersion Version { get; set; } = ImgVersion.Ver2;

        public List<Color> CurrentTable
        {
            get
            {
                if (TableIndex > -1 && TableIndex < Tables.Count)
                {
                    return Tables[TableIndex];
                }
                return new List<Color>();
            }
        }

        private int _tabindex;

        /// <summary>
        ///     色表索引
        /// </summary>
        public int TableIndex
        {
            set
            {
                if (_tabindex != value)
                {
                    Refresh();
                    _tabindex = Math.Min(value, Tables.Count - 1);
                }
            }
            get => _tabindex;
        }

        /// <summary>
        ///     色表
        /// </summary>
        public List<List<Color>> Tables { set; get; } = new List<List<Color>> { new List<Color>() };

        /// <summary>
        /// 重定向目标
        /// </summary>
        public ImagePack Target { set; get; }

        /// <summary>
        ///     重置图片
        /// </summary>
        public void Refresh()
        {
            ImgList.ForEach(e => e.Picture = null);
        }

        public ImgFile this[int index]
        {
            get => ImgList[index];
            set
            {
                if (index < ImgList.Count)
                {
                    ImgList[index] = value;
                }
                else
                {
                    ImgList.Add(value);
                }
            }
        }

        /// <summary>
        ///     初始化处理器
        /// </summary>
        /// <param name="stream"></param>
        public bool InitHandle(Stream stream)
        {
            Handler = HandlerBase.CreateHandler(Version, this);
            if (Handler != null && stream != null)
            {
                return Handler.CreateFromStream(stream);
            }
            return false;
        }

        public bool IniHandle2(Stream stream, Utools.ConcurrentHashSet<int> code, ConcurrentDictionary<int, System.Windows.Media.ImageSource> outDic)
        {
            Handler = HandlerBase.CreateHandler(Version, this);
            if (Handler != null && stream != null)
            {
                return Handler.CreateFromStream2(stream, code, outDic);
            }
            return false;
        }

        /// <summary>
        ///     转储为字节数组
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public byte[] ConvertToByte(ImgFile entity)
        {
            return Handler.ConvertToByte(entity);
        }

        /// <summary>
        ///     替换文件
        /// </summary>
        /// <param name="album"></param>
        public void Replace(ImagePack album)
        {
            album = album.Clone();
            Version = album.Version;
            Tables = album.Tables;
            TableIndex = album.TableIndex;
            Handler = album.Handler;
            Handler.Pack = this;
            ImgList.Clear();
            ImgList.AddRange(album.ImgList);
            AdjustIndex();
        }

        /// <summary>
        ///     转换版本
        /// </summary>
        /// <param name="version"></param>
        public void ConvertTo(ImgVersion version)
        {
            Handler.ConvertToVersion(version);
            Version = version;
            InitHandle(null);
        }

        /// <summary>
        ///     校正序号
        /// </summary>
        public void AdjustIndex()
        {
            for (var i = 0; i < ImgList.Count; i++)
            {
                ImgList[i].Index = i;
                ImgList[i].Parent = this;
            }
        }

        /// <summary>
        ///     隐藏贴图
        /// </summary>
        public void Hide()
        {
            var count = ImgList.Count;
            ImgList.Clear();
            Tables = new List<List<Color>> { new List<Color>() };
            TableIndex = 0;
            ConvertTo(ImgVersion.Ver2);
            NewImage(count, ColorBits.LINK, -1);
        }

        public void HideImage(ImgFile img)
        {
            ImgFile newImg = new ImgFile(this);

            this.ImgList[img.Index] = newImg;
        }

        public ImagePack Clone()
        {
            Adjust();
            var temp = NpkCoder.ReadImg(Data, Path);
            temp.TableIndex = TableIndex;
            return temp;
        }

        public void Save(Stream stream)
        {
            Adjust();
            stream.Write(Data);
        }

        public void Save(string file)
        {
            using (var fs = new FileStream(file, FileMode.Create))
            {
                Save(fs);
            }
        }

        /// <summary>
        ///     根据路径判断唯一
        /// </summary>
        /// <param name="al"></param>
        /// <returns></returns>
        public bool Equals(ImagePack al)
        {
            return Path.Equals(al?.Path);
        }

        /// <summary>
        ///     从流初始化
        /// </summary>
        /// <param name="stream"></param>
        public void CreateFromStream(Stream stream)
        {
            Handler.CreateFromStream(stream);
        }

        /// <summary>
        ///     解析贴图
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Bitmap ConvertToBitmap(ImgFile entity)
        {
            return Handler.ConvertToBitmap(entity);
        }

        public byte[] ConvertToByte2(ImgFile entity, Size size2)
        {
            return Handler.ConvertToByte2(entity, size2);
        }

        /// <summary>
        ///     新建贴图
        /// </summary>
        /// <param name="count"></param>
        /// <param name="type"></param>
        /// <param name="index"></param>
        public void NewImage(int count, ColorBits type, int index)
        {
            Handler.NewImage(count, type, index);
            AdjustIndex();
        }

        /// <summary>
        ///     校正贴图
        /// </summary>
        public void Adjust()
        {
            if (Target != null)
            {
                return;
            }
            AdjustIndex();
            Handler.Adjust();
        }

        public IEnumerator<ImgFile> GetEnumerator()
        {
            return ImgList.GetEnumerator();
        }

        //-------------------------------------------------------------
        public void UpdateCount()
        {
            this.Count = this.ImgList == null ? 0 : this.ImgList.Count;
        }

        public void Delete(IList<ImgFile> files)
        {
            this.ImgList.RemoveRange(files);
            AdjustIndex();
            UpdateCount();
        }
    }
}