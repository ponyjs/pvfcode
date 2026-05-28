using DevExpress.Mvvm.POCO;
using DevExpress.Mvvm;
using PvfCode.NPK.Utils.AniModel.Enums;
using PvfCode.NPK.Utils.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using PvfCode.NPK.Utils.AniModel;
using DevExpress.Mvvm.DataAnnotations;
using System.ComponentModel;

namespace PvfCode
{
    /// <summary>
    /// 帧属性
    /// </summary>
    public class FRAMEModel : ViewModelBase
    {
        public FRAMEModel(int index)
        {
            this.Index = index;
        }

        public string Name
        {
            get
            {
                return $"[FRAME{this.Index.ToString("D3")}]";
            }
        }

        /// <summary>
        /// 帧索引 务必对应Items中的索引位置 转换为字符串时：ToString("D3")
        /// </summary>
        public int Index { get; private set; }

        /// <summary>
        /// ani 贴图数据
        /// </summary>
        public AniImage Image { get; set; }

        public POINT IMAGE_POS { get; set; }

        /// <summary>
        /// 循环 value byte 在70原版PVF中没有找到该写法
        /// </summary>
        public bool LOOP { get; set; }

        /// <summary>
        /// 开启阴影 Value:byte
        /// </summary>
        public bool SHADOW
        { get { return GetProperty(() => SHADOW); } set { SetProperty(() => SHADOW, value); } }

        /// <summary>
        /// [INTERPOLATION]
        /// </summary>
        public byte? INTERPOLATION { get; set; }

        /// <summary>
        /// 单色效果 [COORD] value:int16
        /// </summary>
        public ushort? COORD { get; set; }

        /// <summary>
        /// [PRELOAD] 为Flase则忽略 True写入1
        /// </summary>
        public bool PRELOAD
        { get; set; }

        /// <summary>
        /// 缩放效果
        /// </summary>
        private ImageRate? _IMAGE_RATE;

        public ImageRate IMAGE_RATE
        {
            get
            {
                if (_IMAGE_RATE == null)
                {
                    _IMAGE_RATE = new ImageRate(0, 0);
                }
                return _IMAGE_RATE;
            }
            set { _IMAGE_RATE = value; this.RaisePropertyChanged(nameof(IMAGE_RATE)); }
        }

        /// <summary>
        /// 图像旋转 [IMAGE ROTATE]
        /// </summary>
        public float? IMAGE_ROTATE
        {
            get { return GetProperty(() => IMAGE_ROTATE); }
            set { SetProperty(() => IMAGE_ROTATE, value); }
        }

        private RGBA? rgba;

        public RGBA RGBA
        {
            get
            {
                if (rgba == null)
                {
                    rgba = new RGBA();
                }
                return rgba;
            }
            set
            {
                rgba = value;
                SetImageSourceEffect();
            }
        }

        private GRAPHIC_EFFECT_Base? _GRAPHIC_EFFECT;

        /// <summary>
        /// 特效 详情看编译
        /// </summary>
        public GRAPHIC_EFFECT_Base GRAPHIC_EFFECT
        {
            get
            {
                if (_GRAPHIC_EFFECT == null)
                {
                    _GRAPHIC_EFFECT = new GRAPHIC_EFFECT_Base() { Type = Effect_Item.NONE };
                }
                return _GRAPHIC_EFFECT;
            }
            set
            {
                _GRAPHIC_EFFECT = value;
                this.RaisePropertyChanged(nameof(GRAPHIC_EFFECT));
                SetImageSourceEffect();
            }
        }

        /// <summary>
        /// [ATTACK BOX] [DAMAGE BOX] 列表
        /// </summary>
        public List<BOX_Base>? BOX_List { get; set; }

        /// <summary>
        /// 霸体 [DAMAGE TYPE] Value:int16
        /// </summary>
        public DAMAGE_TYPE_Item? DAMAGE_TYPE
        { get { return GetProperty(() => DAMAGE_TYPE); } set { SetProperty(() => DAMAGE_TYPE, value); } }

        /// <summary>
        /// 播放的声音 [PLAY SOUND]
        /// </summary>
        public string? PLAY_SOUND { get; set; }

        /// <summary>
        /// [SET FLAG]
        /// </summary>
        public int? SET_FLAG { get; set; }

        /// <summary>
        /// [FLIP TYPE] Value:int16
        /// </summary>
        public FLIP_TYPE_Item? FLIP_TYPE
        {
            get { return GetProperty(() => FLIP_TYPE); }
            set { SetProperty(() => FLIP_TYPE, value); }
        }

        /// <summary>
        /// [LOOP START] True=有值
        /// </summary>
        public bool LOOP_START { get; set; }

        /// <summary>
        /// [LOOP END]
        /// </summary>
        public int? LOOP_END { get; set; }

        private CLIP _CLIP;

        /// <summary>
        /// 裁剪
        /// </summary>
        public CLIP CLIP
        {
            get
            {
                if (_CLIP == null) _CLIP = new CLIP();
                return _CLIP;
            }
            set
            {
                _CLIP = value;
                this.RaisePropertyChanged(nameof(CLIP));
            }
        }

        /// <summary>
        /// 延迟 毫秒
        /// </summary>
        public int DELAY { get; set; }

        private ImageSource _ImageSource;
        private bool _imageSourceLoadFailed;

        /// <summary>
        /// 图片文件 在此处单独调用因为图片效果可能有染色或线行减淡什么的！！！
        /// </summary>
        public ImageSource ImageSource
        {
            get
            {
                if (this.Image == null || string.IsNullOrEmpty(Image.Img) || Image.ImgFile == null) return null;
                if (_ImageSource == null && !_imageSourceLoadFailed)
                {
                    try
                    {
                        _ImageSource = Image.ImgFile.GetImageSouce();
                    }
                    catch
                    {
                        // 单帧资源损坏时返回空图，避免整个ANI预览直接失败。
                        _imageSourceLoadFailed = true;
                        _ImageSource = null;
                    }
                }
                return _ImageSource;
            }
        }

        private ImageSource _CompositeImageSource;
        private bool _compositeImageSourceLoadFailed;

        /// <summary>
        /// 合成图像 - 根据FLIP_TYPE将原图与翻转版本合成
        /// HORIZON: 原图 + 水平翻转 (左右拼接)
        /// VERTICAL: 原图 + 垂直翻转 (上下拼接)
        /// ALL: 原图 + 3个翻转版本 (四方拼接)
        /// 无FLIP_TYPE时返回原始ImageSource
        /// </summary>
        public ImageSource CompositeImageSource
        {
            get
            {
                if (this.Image == null || string.IsNullOrEmpty(Image.Img) || Image.ImgFile == null) return null;

                // 如果没有FLIP_TYPE，直接返回原始ImageSource
                if (FLIP_TYPE == null)
                {
                    return ImageSource;
                }

                if (_CompositeImageSource == null)
                {
                    if (_compositeImageSourceLoadFailed)
                    {
                        return ImageSource;
                    }

                    try
                    {
                        _CompositeImageSource = CreateCompositeImage();
                    }
                    catch
                    {
                        // 合成失败时回退到原图显示，避免翻转或坏帧导致整个预览中断。
                        _compositeImageSourceLoadFailed = true;
                        _CompositeImageSource = null;
                        return ImageSource;
                    }
                }
                return _CompositeImageSource;
            }
        }

        /// <summary>
        /// 合成图像的宽度
        /// </summary>
        public int CompositeWidth
        {
            get
            {
                if (this.Image == null || Image.ImgFile == null) return 0;
                if (FLIP_TYPE == FLIP_TYPE_Item.HORIZON) return Image.ImgFile.Width * 2;
                if (FLIP_TYPE == FLIP_TYPE_Item.ALL) return Image.ImgFile.Width * 2;
                return Image.ImgFile.Width;
            }
        }

        /// <summary>
        /// 合成图像的高度
        /// </summary>
        public int CompositeHeight
        {
            get
            {
                if (this.Image == null || Image.ImgFile == null) return 0;
                if (FLIP_TYPE == FLIP_TYPE_Item.VERTICAL) return Image.ImgFile.Height * 2;
                if (FLIP_TYPE == FLIP_TYPE_Item.ALL) return Image.ImgFile.Height * 2;
                return Image.ImgFile.Height;
            }
        }

        /// <summary>
        /// 创建合成图像 (仅在有FLIP_TYPE时调用)
        /// </summary>
        private ImageSource CreateCompositeImage()
        {
            if (this.Image == null || Image.ImgFile == null) return null;

            var imgFile = Image.ImgFile;
            byte[] originalBytes = imgFile.GetImageBytes();
            if (originalBytes == null || originalBytes.Length == 0) return null;

            // 在拼接之前，先应用图像效果处理（与SetImageSourceEffect相同的逻辑）
            // 这样可以确保透明度正确
            if (this.GRAPHIC_EFFECT.Type == Effect_Item.LINEARDODGE)
            {
                // 线性减淡 - 这会修正alpha通道
                originalBytes.LinearBrun();
            }

            int width = imgFile.Width;
            int height = imgFile.Height;

            switch (FLIP_TYPE.Value)
            {
                case FLIP_TYPE_Item.HORIZON:
                    return CreateHorizonComposite(originalBytes, width, height);
                case FLIP_TYPE_Item.VERTICAL:
                    return CreateVerticalComposite(originalBytes, width, height);
                case FLIP_TYPE_Item.ALL:
                    return CreateAllComposite(originalBytes, width, height);
                default:
                    return originalBytes.ByteArrayToBitmapSource2(width, height);
            }
        }

        /// <summary>
        /// 创建水平翻转合成图像 (原图 + 水平翻转拼在右边)
        /// </summary>
        private ImageSource CreateHorizonComposite(byte[] originalBytes, int width, int height)
        {
            int newWidth = width * 2;
            byte[] compositeBytes = new byte[newWidth * height * 4];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int srcIndex = (y * width + x) * 4;
                    // 左边放原图
                    int dstIndexLeft = (y * newWidth + x) * 4;
                    // 右边放水平翻转图 (镜像)
                    int dstIndexRight = (y * newWidth + (newWidth - 1 - x)) * 4;

                    compositeBytes[dstIndexLeft] = originalBytes[srcIndex];
                    compositeBytes[dstIndexLeft + 1] = originalBytes[srcIndex + 1];
                    compositeBytes[dstIndexLeft + 2] = originalBytes[srcIndex + 2];
                    compositeBytes[dstIndexLeft + 3] = originalBytes[srcIndex + 3];

                    compositeBytes[dstIndexRight] = originalBytes[srcIndex];
                    compositeBytes[dstIndexRight + 1] = originalBytes[srcIndex + 1];
                    compositeBytes[dstIndexRight + 2] = originalBytes[srcIndex + 2];
                    compositeBytes[dstIndexRight + 3] = originalBytes[srcIndex + 3];
                }
            }

            // 使用与原始ImageSource相同的方法创建BitmapSource
            return compositeBytes.ByteArrayToBitmapSource2(newWidth, height);
        }

        /// <summary>
        /// 创建垂直翻转合成图像 (原图 + 垂直翻转拼在下面)
        /// </summary>
        private ImageSource CreateVerticalComposite(byte[] originalBytes, int width, int height)
        {
            int newHeight = height * 2;
            byte[] compositeBytes = new byte[width * newHeight * 4];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int srcIndex = (y * width + x) * 4;
                    // 上边放原图
                    int dstIndexTop = (y * width + x) * 4;
                    // 下边放垂直翻转图 (镜像)
                    int dstIndexBottom = ((newHeight - 1 - y) * width + x) * 4;

                    compositeBytes[dstIndexTop] = originalBytes[srcIndex];
                    compositeBytes[dstIndexTop + 1] = originalBytes[srcIndex + 1];
                    compositeBytes[dstIndexTop + 2] = originalBytes[srcIndex + 2];
                    compositeBytes[dstIndexTop + 3] = originalBytes[srcIndex + 3];

                    compositeBytes[dstIndexBottom] = originalBytes[srcIndex];
                    compositeBytes[dstIndexBottom + 1] = originalBytes[srcIndex + 1];
                    compositeBytes[dstIndexBottom + 2] = originalBytes[srcIndex + 2];
                    compositeBytes[dstIndexBottom + 3] = originalBytes[srcIndex + 3];
                }
            }

            // 使用与原始ImageSource相同的方法创建BitmapSource
            return compositeBytes.ByteArrayToBitmapSource2(width, newHeight);
        }

        /// <summary>
        /// 创建四方翻转合成图像 (原图位于左上，水平翻转在右上，垂直翻转在左下，双翻转在右下)
        /// </summary>
        private ImageSource CreateAllComposite(byte[] originalBytes, int width, int height)
        {
            int newWidth = width * 2;
            int newHeight = height * 2;
            byte[] compositeBytes = new byte[newWidth * newHeight * 4];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int srcIndex = (y * width + x) * 4;

                    // 左上: 原图
                    int dstIndexTopLeft = (y * newWidth + x) * 4;
                    // 右上: 水平翻转
                    int dstIndexTopRight = (y * newWidth + (newWidth - 1 - x)) * 4;
                    // 左下: 垂直翻转
                    int dstIndexBottomLeft = ((newHeight - 1 - y) * newWidth + x) * 4;
                    // 右下: 水平+垂直翻转
                    int dstIndexBottomRight = ((newHeight - 1 - y) * newWidth + (newWidth - 1 - x)) * 4;

                    byte b = originalBytes[srcIndex];
                    byte g = originalBytes[srcIndex + 1];
                    byte r = originalBytes[srcIndex + 2];
                    byte a = originalBytes[srcIndex + 3];

                    compositeBytes[dstIndexTopLeft] = b;
                    compositeBytes[dstIndexTopLeft + 1] = g;
                    compositeBytes[dstIndexTopLeft + 2] = r;
                    compositeBytes[dstIndexTopLeft + 3] = a;

                    compositeBytes[dstIndexTopRight] = b;
                    compositeBytes[dstIndexTopRight + 1] = g;
                    compositeBytes[dstIndexTopRight + 2] = r;
                    compositeBytes[dstIndexTopRight + 3] = a;

                    compositeBytes[dstIndexBottomLeft] = b;
                    compositeBytes[dstIndexBottomLeft + 1] = g;
                    compositeBytes[dstIndexBottomLeft + 2] = r;
                    compositeBytes[dstIndexBottomLeft + 3] = a;

                    compositeBytes[dstIndexBottomRight] = b;
                    compositeBytes[dstIndexBottomRight + 1] = g;
                    compositeBytes[dstIndexBottomRight + 2] = r;
                    compositeBytes[dstIndexBottomRight + 3] = a;
                }
            }

            // 使用与原始ImageSource相同的方法创建BitmapSource
            return compositeBytes.ByteArrayToBitmapSource2(newWidth, newHeight);
        }

        /// <summary>
        /// 实际坐标 X
        /// </summary>
        public double ActualX
        {
            get
            {
                return this.Image != null && Image.ImgFile != null ? IMAGE_POS.X + Image.ImgFile.X : IMAGE_POS.X;
            }
        }

        /// <summary>
        /// 实际坐标Y
        /// </summary>
        public double ActualY
        {
            get
            {
                return this.Image != null && Image.ImgFile != null ? IMAGE_POS.Y + Image.ImgFile.Y : IMAGE_POS.Y;
            }
        }

        /// <summary>
        /// 坐标发生更改
        /// </summary>
        [Command]
        public void PositionChanged()
        {
            this.RaisePropertyChanged(nameof(ActualX));
            this.RaisePropertyChanged(nameof(ActualY));
        }

        [Command]
        public void GRAPHIC_EFFECTChanged()
        {
            SetImageSourceEffect();
        }

        /// <summary>
        /// 设置图像效果
        /// </summary>
        public void SetImageSourceEffect()
        {
            if (this.Image == null || string.IsNullOrEmpty(Image.Img) || Image.ImgFile == null) return;
            try
            {
                byte[] bytes = Image.ImgFile.GetImageBytes();
                if (bytes == null || bytes.Length == 0)
                {
                    _ImageSource = null;
                    _imageSourceLoadFailed = true;
                    _CompositeImageSource = null;
                    _compositeImageSourceLoadFailed = true;
                    this.RaisePropertyChanged(nameof(ImageSource));
                    this.RaisePropertyChanged(nameof(CompositeImageSource));
                    return;
                }

                if (!this.RGBA.IsNull())
                {
                    //染色
                    bytes = bytes.ImageDye(rgba.Color);
                }
                if (this.GRAPHIC_EFFECT.Type == Effect_Item.LINEARDODGE)
                {
                    //线性减淡
                    bytes.LinearBrun();
                }
                _ImageSource = bytes.ByteArrayToBitmapSource2(Image.ImgFile.Size.Width, Image.ImgFile.Size.Height);
                _imageSourceLoadFailed = _ImageSource == null;
                _CompositeImageSource = null;
                _compositeImageSourceLoadFailed = false;
            }
            catch
            {
                // 单帧资源损坏时清空当前帧图像，避免异常冒泡到整个ANI预览。
                _ImageSource = null;
                _imageSourceLoadFailed = true;
                _CompositeImageSource = null;
                _compositeImageSourceLoadFailed = true;
            }
            this.RaisePropertyChanged(nameof(ImageSource));
            this.RaisePropertyChanged(nameof(CompositeImageSource));
        }

        public string ToString(StringBuilder bui)
        {
            bui.AppendLine($"[FRAME{this.Index.ToString("D3")}]");

            bui.AppendLine(Image.GetStringData());

            bui.AppendLine($"\t[IMAGE POS]\r\n\t\t{IMAGE_POS.X}\t{IMAGE_POS.Y}");
            //在原PVF中没有找到该写法
            if (LOOP) bui.AppendLine($"\t[LOOP]\r\n\t\t{LOOP}");

            if (SHADOW) bui.AppendLine($"\t[SHADOW]\r\n\t\t1");
            if (COORD != null) bui.AppendLine($"\t[COORD]\r\n\t\t{COORD}");
            if (PRELOAD) bui.AppendLine($"\t[PRELOAD]\r\n\t\t1");
            if (IMAGE_RATE != null) bui.AppendLine(IMAGE_RATE.ToString());
            if (IMAGE_ROTATE != null) bui.AppendLine($"\t[IMAGE ROTATE]\r\n\t\t{IMAGE_ROTATE}");
            if (RGBA != null) bui.AppendLine($"\t[RGBA]\r\n\t\t{RGBA.ToString()}");
            if (GRAPHIC_EFFECT != null) GRAPHIC_EFFECTConvertString(bui);
            if (DELAY != null) bui.AppendLine($"\t[DELAY]\r\n\t\t{DELAY}");
            if (DAMAGE_TYPE != null) bui.AppendLine($"\t[DELAY]\r\n\t\t{DAMAGE_TYPE}");
            if (PLAY_SOUND != null) bui.AppendLine($"\t[DELAY]\r\n\t\t{PLAY_SOUND}");
            if (SET_FLAG != null) bui.AppendLine($"\t[DELAY]\r\n\t\t{SET_FLAG}");
            if (FLIP_TYPE != null) bui.AppendLine($"\t[FLIP TYPE]\r\n\t\t{FLIP_TYPE}");
            if (LOOP_START) bui.AppendLine($"\t[DELAY]");
            if (LOOP_END != null) bui.AppendLine($"\t[LOOP_END]\r\n\t\t{LOOP_END}");
            if (CLIP != null) bui.AppendLine($"\t[CLIP]\r\n\t\t{CLIP.ToString()}");
            bui.AppendLine(IMAGE_RATE.ToString());
            return bui.ToString();
        }

        /// <summary>
        /// GRAPHIC_EFFECT转换字符串
        /// </summary>
        /// <returns></returns>
        private void GRAPHIC_EFFECTConvertString(StringBuilder bui)
        {
            if (GRAPHIC_EFFECT.Type != Effect_Item.NONE)
            {
                bui.Append($"\r\n\t[GRAPHIC EFFECT]\r\n\t\t`{GRAPHIC_EFFECT.Type}`\r\n");
                switch (GRAPHIC_EFFECT.Type)
                {
                    case Effect_Item.MONOCHROME:
                        bui.Append("\t\t");
                        bui.Append(GRAPHIC_EFFECT.RGB.ToString());
                        break;

                    case Effect_Item.SPACEDISTORT:
                        bui.Append("\t\t");
                        bui.Append($"{GRAPHIC_EFFECT.X}\t{GRAPHIC_EFFECT.Y}");
                        break;
                }
            }
            //这里编译时要重写哦！！！！！！！！！！！！！！！
            //bui.Append($"\r\n\t[GRAPHIC EFFECT]\r\n\t\t`{GRAPHIC_EFFECT.Key}`\r\n");
        }

        public void ChangeIndex(int index)
        {
            this.Index = index;
        }
    }
}
