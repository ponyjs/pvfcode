using DevExpress.Xpf.Core;
using PvfCode.Images;
using PvfCode.Models.Images;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PvfCode
{
    public class Res : IRes
    {
        private static Res _Instance;

        public static Res Instance
        {
            get
            {
                if (_Instance == null) _Instance = new Res();
                return _Instance;
            }
        }

        private CharacJobAvatar _CharacJobAvatar;

        public CharacJobAvatar CharacJobAvatar
        {
            get
            {
                if (this._CharacJobAvatar == null)
                {
                    _CharacJobAvatar = new CharacJobAvatar();
                }
                return _CharacJobAvatar;
            }
            set
            {
                _CharacJobAvatar = value;
            }
        }

        private ImageSource? _ImageSealingMark;

        /// <summary>
        /// 封装效果
        /// </summary>
        public ImageSource ImageSealingMark

        {
            get
            {
                //_ImageSealingMark = null;
                if (_ImageSealingMark == null)
                {
                    // 读取图像文件
                    BitmapImage originalImage = new BitmapImage(new Uri("pack://application:,,,/pvfUtility;component/Images/Pngs/NpcShop/ImageMark.png", UriKind.RelativeOrAbsolute));

                    // 转换图像格式为 Bgra32
                    FormatConvertedBitmap convertedImage = new FormatConvertedBitmap(originalImage, PixelFormats.Bgra32, null, 0);

                    // 创建一个 WriteableBitmap 来修改图像像素
                    WriteableBitmap writableImage = new WriteableBitmap(convertedImage);

                    // 获取图像像素数据
                    int pixelWidth = writableImage.PixelWidth;
                    int pixelHeight = writableImage.PixelHeight;
                    byte[] pixelData = new byte[pixelWidth * pixelHeight * 4];
                    writableImage.CopyPixels(pixelData, pixelWidth * 4, 0);

                    // 将深色替换为透明
                    byte threshold = 50;
                    for (int i = 0; i < pixelData.Length; i += 4)
                    {
                        // 获取当前像素的颜色和亮度
                        byte blue = pixelData[i];
                        byte green = pixelData[i + 1];
                        byte red = pixelData[i + 2];
                        byte alpha = pixelData[i + 3];
                        byte brightness = (byte)((0.2126 * red) + (0.7152 * green) + (0.0722 * blue));

                        // 如果亮度小于阈值，则将像素设置为透明，否则将像素设置为不透明
                        if (brightness < threshold)
                        {
                            pixelData[i + 3] = 20;
                        }
                        else
                        {
                            pixelData[i + 3] = 255;
                        }
                    }

                    // 将修改后的像素数据写回 WriteableBitmap
                    writableImage.WritePixels(new Int32Rect(0, 0, pixelWidth, pixelHeight), pixelData, pixelWidth * 4, 0);
                    _ImageSealingMark = writableImage;
                    _ImageSealingMark.Freeze();
                }

                return _ImageSealingMark;
            }
        }

        private ImageSource? _ItemImageSourceSelected;

        public ImageSource ItemImageSourceSelected
        {
            get
            {
                _ItemImageSourceSelected = null;
                if (_ItemImageSourceSelected == null)
                {
                    // 读取图像文件
                    BitmapImage originalImage = new BitmapImage(new Uri("pack://application:,,,/pvfUtility;component/Images/Pngs/NpcShop/SelectedItem.png", UriKind.RelativeOrAbsolute));

                    // 转换图像格式为 Bgra32
                    FormatConvertedBitmap convertedImage = new FormatConvertedBitmap(originalImage, PixelFormats.Bgra32, null, 0);

                    // 创建一个 WriteableBitmap 来修改图像像素
                    WriteableBitmap writableImage = new WriteableBitmap(convertedImage);

                    // 获取图像像素数据
                    int pixelWidth = writableImage.PixelWidth;
                    int pixelHeight = writableImage.PixelHeight;
                    byte[] pixelData = new byte[pixelWidth * pixelHeight * 4];
                    writableImage.CopyPixels(pixelData, pixelWidth * 4, 0);

                    // 将深色替换为透明
                    byte threshold = 50;
                    for (int i = 0; i < pixelData.Length; i += 4)
                    {
                        // 获取当前像素的颜色和亮度
                        byte blue = pixelData[i];
                        byte green = pixelData[i + 1];
                        byte red = pixelData[i + 2];
                        byte alpha = pixelData[i + 3];
                        byte brightness = (byte)((0.2126 * red) + (0.7152 * green) + (0.0722 * blue));

                        // 如果亮度小于阈值，则将像素设置为透明，否则将像素设置为不透明
                        if (brightness < threshold)
                        {
                            pixelData[i + 3] = 20;
                        }
                        else
                        {
                            pixelData[i + 3] = 255;
                        }
                    }

                    // 将修改后的像素数据写回 WriteableBitmap
                    writableImage.WritePixels(new Int32Rect(0, 0, pixelWidth, pixelHeight), pixelData, pixelWidth * 4, 0);
                    _ItemImageSourceSelected = writableImage;
                    _ItemImageSourceSelected.Freeze();
                }
                return _ItemImageSourceSelected;
            }
        }

        public ImageSource ChatGPTICON
        {
            get
            {
                return new BitmapImage(new Uri("pack://application:,,,/pvfUtility;component/Images/Pngs/chatGPT.png", UriKind.RelativeOrAbsolute));
            }
        }

        public ImageSource OpenFolder_16x
        { get { return GetSvgImage(ResPathBase.OpenFolder_16x); } }

        public ImageSource Save_16x
        {
            get { return GetSvgImage(ResPathBase.Save_16x); }
        }

        public ImageSource ClosePvf
        {
            get { return GetSvgImage(ResPathBase.ClosePvf); }
        }

        public ImageSource ResetLayoutOptions
        {
            get { return GetSvgImage(ResPathBase.ResetLayoutOptions); }
        }

        public ImageSource VisualStudioBlendLogo2015Pre_16x
        {
            get { return GetSvgImage(ResPathBase.VisualStudioBlendLogo2015Pre_16x); }
        }

        public ImageSource ErrorIcon
        {
            get { return GetSvgImage(ResPathBase.ErrorIcon); }
        }

        private ImageSource GetImage(string path)
        {
            return new BitmapImage(new Uri(path, UriKind.Relative));
        }

        public ImageSource GetSvgImage(string path)
        {
            var svgImageSource = new SvgImageSourceExtension() { Uri = new Uri(path) }.ProvideValue(null);
            return (ImageSource)svgImageSource;
        }

        public ResTreeFileTypes TreeFiles { get; set; } = new ResTreeFileTypes();

        public ResSearch Search { get; set; } = new ResSearch();

        public ResEditor Editor { get; set; } = new ResEditor();

        public ImageSource HigSectionIcon
        {
            get
            {
                //return null;
                return (ImageSource)App.Current.TryFindResource("HigSectionIcon");
            }
        }

        public ImageSource MethodSealed
        {
            get
            {
                return (ImageSource)App.Current.TryFindResource("MethodSealed");
            }
        }

        public ImageSource String
        {
            get
            {
                return (ImageSource)App.Current.TryFindResource("StringIcon");
            }
        }

        /// <summary>
        /// 宏图标
        /// </summary>
        public ImageSource MacroIcon
        {
            get
            {
                return (ImageSource)App.Current.TryFindResource("MacroIcon");
            }
        }

        /// <summary>
        /// 全局搜索
        /// </summary>
        public ImageSource FindinFiles_16x
        {
            get
            {
                return (ImageSource)App.Current.TryFindResource("FindinFiles_16x");
            }
        }

        public ImageSource CollapseGroup_16x
        {
            get
            {
                return (ImageSource)App.Current.TryFindResource("CollapseGroup_16x");
            }
        }

        public ImageSource ClearWindowContent
        {
            get
            {
                return (ImageSource)App.Current.TryFindResource("ClearWindowContent");
            }
        }

        private ImageSource? _RedNull;

        /// <summary>
        /// 红X补丁
        /// </summary>
        public ImageSource ReadNull
        {
            get
            {
                if (_RedNull == null)
                {
                    _RedNull = new BitmapImage(new Uri("pack://application:,,,/pvfUtility;component/Images/Pngs/NpcShop/RedNull.png", UriKind.RelativeOrAbsolute));
                    _RedNull.Freeze();
                }

                return _RedNull;
            }
        }
    }
}