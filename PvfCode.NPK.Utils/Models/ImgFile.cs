using DevExpress.Mvvm;
using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PvfCode.NPK.Utils.Models
{
    /// <summary>
    /// 贴图文件
    /// </summary>
    public class ImgFile : ViewModelBase
    {
        [LSIgnore]
        private Bitmap _image;

        /// <summary>
        ///     帧域宽高
        /// </summary>
        [LSIgnore]
        public Size FrameSize = Size.Empty;

        /// <summary>
        ///     压缩类型
        /// </summary>
        public CompressMode CompressMode = CompressMode.NONE;

        /// <summary>
        ///     贴图在V2,V4时的数据
        /// </summary>
        [LSIgnore]
        public byte[] Data = new byte[2];

        /// <summary>
        ///     贴图在img中的下标
        /// </summary>
        public int Index
        {
            get { return GetProperty(() => Index); }
            set { SetProperty(() => Index, value); }
        }

        /// <summary>
        ///     数据长度
        /// </summary>
        [LSIgnore]
        public int Length = 2;

        /// <summary>
        ///     贴图坐标
        /// </summary>
        [LSIgnore]
        public Point Location;

        /// <summary>
        ///     存储该贴图的img
        /// </summary>
        [LSIgnore]
        public ImagePack Parent;

        /// <summary>
        ///     贴图宽高
        /// </summary>
        [LSIgnore]
        public Size Size = new Size(1, 1);

        /// <summary>
        ///     当贴图为链接贴图时所指向的贴图
        /// </summary>
        [LSIgnore]
        public ImgFile Target;

        public ImgFile()
        { }

        public ImgFile(ImagePack parent)
        {
            Parent = parent;
        }

        /// <summary>
        ///     色位
        /// </summary>
        public ColorBits Type { set; get; } = ColorBits.ARGB_1555;

        /// <summary>
        ///     贴图内容
        /// </summary>
        [LSIgnore]
        public Bitmap Picture
        {
            get
            {
                if (Type == ColorBits.LINK)
                {
                    return Target?.Picture;
                }
                if (IsOpen)
                {
                    return _image;
                }
                return _image = Parent.ConvertToBitmap(this); //使用父容器解析
            }
            set
            {
                _image = value;
                if (value != null)
                {
                    Size = value.Size;
                }
            }
        }

        public byte[]? GetImageBytes(Size? size = null)
        {
            if (size == null)
            {
                size = this.Size;
            }
            if (Type == ColorBits.LINK)
            {
                return Target?.GetImageBytes(size);
            }

            return Parent.ConvertToByte2(this, size.Value); //使用父容器解析
        }

        private ImageSource imageSource;

        public ImageSource ImageSource
        {
            get
            {
                if (imageSource == null)
                {
                    imageSource = this.GetImageSouce();
                    imageSource.Freeze();
                }

                return imageSource;
                //return Picture == null ? null : Picture.ToBitmapSourceA();
            }
        }

        /// <summary>
        /// 模拟染色
        /// </summary>
        public bool AllowImageDyeing
        {
            get { return GetProperty(() => AllowImageDyeing); }
            set { SetProperty(() => AllowImageDyeing, value); }
        }

        /// <summary>
        /// 模拟染色的颜色
        /// </summary>
        private System.Windows.Media.Color? ImageDyeingColor { get; set; }

        /// <summary>
        /// ANI染色
        /// </summary>
        public void AniImageDye(System.Windows.Media.Color? color)
        {
            this.AllowImageDyeing = color != null;
            ImageDyeingColor = color;
            var bytes = this.GetImageBytes(this.Size);
            if (color != null)
            {
                imageSource = bytes.ImageDye(ImageDyeingColor.Value).ByteArrayToBitmapSource2(this.Size.Width, this.Size.Height);
            }
            else
            {
                imageSource = this.GetImageSouce();
            }
            imageSource?.Freeze();
            this.RaisePropertyChanged(nameof(ImageSource));
        }

        public void RefreshImage()
        {
            this.imageSource = this.GetImageSouce();
            this.RaisePropertyChanged(nameof(ImageSource));
        }

        public ImageSource GetImageSouce(Size? size = null)
        {
            if (size == null)
            {
                size = this.Size;
            }
            return this.GetImageBytes(size.Value).ByteArrayToBitmapSource2(size.Value.Width, size.Value.Height);
        }

        [LSIgnore]
        public bool IsOpen => _image != null;

        public int X
        {
            get { return Location.X; }
            set { Location.X = value; this.RaisePropertyChanged(nameof(X)); }
            //set => Location.X = value;
            //get => Location.X;
        }

        public int Y
        {
            get { return Location.Y; }
            set { Location.Y = value; this.RaisePropertyChanged(nameof(Y)); }
            //set => Location.Y = value;
            //get => Location.Y;
        }

        public int Width
        {
            get
            {
                return Size.Width;
            }
            set
            {
                Size.Width = value;
                //if (this.imageSource!= null)
                //{
                //    RefreshImage();
                //}
            }
            //set => Size.Width = value;
            //get => Size.Width;
        }

        public int Height
        {
            get
            {
                return Size.Height;
            }
            set
            {
                Size.Height = value;
                //if (this.imageSource != null)
                //{
                //    RefreshImage();
                //}
            }
            //set => Size.Height = value;
            //get => Size.Height;
        }

        public int FrameWidth
        {
            set => FrameSize = new Size(value, FrameHeight);
            get => FrameSize.Width;
        }

        public int FrameHeight
        {
            set => FrameSize = new Size(FrameWidth, value);
            get => FrameSize.Height;
        }

        /// <summary>
        ///     文件版本
        /// </summary>
        [LSIgnore]
        public ImgVersion Version => Parent.Version;

        [LSIgnore]
        public bool Hidden => Width * Height == 1 && CompressMode == CompressMode.NONE;

        public void Load()
        {
            _image = Parent.ConvertToBitmap(this); //使用父容器
        }

        /// <summary>
        ///     替换贴图
        /// </summary>
        /// <param name="type"></param>
        /// <param name="isAdjust"></param>
        /// <param name="bmp"></param>
        public void ReplaceImage(ColorBits type, bool isAdjust, Bitmap bmp)
        {
            if (bmp == null)
            {
                return;
            }
            Picture = bmp;
            Target = null;
            Type = type == ColorBits.UNKNOWN ? Type : type;
            if (type == ColorBits.UNKNOWN)
            {
                if (Type == ColorBits.LINK)
                {
                    type = ColorBits.ARGB_1555;
                }
                else if (Version != ImgVersion.Ver5 && Type > ColorBits.LINK)
                {
                    type = Type - 4;
                }
                else
                {
                    type = Type;
                }
            }
            Type = type;
            if (isAdjust)
            {
                X += bmp.Width - Size.Width;
                Y += bmp.Height - Size.Height;
            }
            Size = bmp.Size;
            if (FrameHeight < bmp.Height)
            {
                FrameHeight = bmp.Height;
            }
            if (FrameWidth < bmp.Width)
            {
                FrameWidth = bmp.Width;
            }
            if (Width * Height > 1)
            {
                CompressMode = CompressMode.ZLIB;
            }
        }

        /// <summary>
        ///     裁剪画布透明部分
        /// </summary>
        public void TrimImage()
        {
            if (Type == ColorBits.LINK || CompressMode == CompressMode.NONE)
            {
                return;
            }
            if (Picture == null)
            {
                return;
            }
            var rct = Picture.Scan();
            var image = new Bitmap(rct.Width, rct.Height);
            var g = Graphics.FromImage(image);
            var empty = new Rectangle(Point.Empty, rct.Size);
            g.DrawImage(Picture, empty, rct, GraphicsUnit.Pixel);
            g.Dispose();
            Size = rct.Size;
            Location = Location.Add(rct.Location);
            Picture = image;
        }

        /// <summary>
        ///     画布化
        /// </summary>
        /// <param name="target"></param>
        public void CanvasImage(Rectangle target)
        {
            if (Type == ColorBits.LINK)
            {
                return;
            }
            Picture = Picture.Canvas(target.Add(new Rectangle(Location, Size.Empty)));
            Size = target.Size;
            Location = target.Location;
        }

        /// <summary>
        ///     数据校正
        /// </summary>
        public virtual void Adjust()
        {
            if (Type == ColorBits.LINK)
            {
                Length = 0;
                return;
            }
            if (!IsOpen)
            {
                return;
            }
            Data = Parent.ConvertToByte(this);
            if (Data.Length > 0 && CompressMode >= CompressMode.ZLIB) Data = Zlib.Compress(Data);
            Length = Data.Length; //不压缩时，按原长度保存
        }

        public bool Equals(ImgFile entity)
        {
            return entity != null && Parent.Equals(entity.Parent) && Index == entity.Index;
        }

        //public override string ToString()
        //{
        //    if (Type == ColorBits.LINK && Target != null)
        //    {
        //        return Index + "," + Language.Default["TargetIndex"] + Target.Index;
        //    }
        //    return Index + "," + Type + "," + Language.Default["Position"] + Location.GetString() + "," +
        //           Language.Default["Size"] + Size.GetString() + "," + Language.Default["FrameSize"] +
        //           FrameSize.GetString();
        //}

        public ImgFile Clone(ImagePack album)
        {
            return new ImgFile(album)
            {
                Picture = Picture,
                CompressMode = CompressMode,
                Type = Type,
                Location = Location,
                FrameSize = FrameSize,
                Target = Target
            };
        }

        /// <summary>
        /// 隐藏贴图
        /// </summary>
        public void Hide()
        {
            CompressMode = CompressMode.NONE;
            this.Data = new byte[0];
            this.imageSource = null;
            this.RaisePropertyChanged(nameof(ImageSource));
            this.RaisePropertyChanged(nameof(Hidden));
        }

        public bool ImgSaveFileAs(string filePath)
        {
            if (this.Data != null && this.Data.Length > 0 && ImageSource != null)
            {
                using (FileStream file = new FileStream(filePath, FileMode.Create))
                {
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create((BitmapSource)this.ImageSource));
                    encoder.Save(file);
                }
            }
            return false;
        }
    }
}