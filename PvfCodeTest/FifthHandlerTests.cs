using Microsoft.VisualStudio.TestTools.UnitTesting;
using PvfCode;
using PvfCode.NPK.Utils;
using PvfCode.NPK.Utils.AniModel;
using PvfCode.NPK.Utils.Handle;
using PvfCode.NPK.Utils.Models;
using PvfCode.NPK.Utils.Models.Enums;
using System.Drawing;
using System.Reflection;

namespace PvfCodeTest
{
    [TestClass]
    public class FifthHandlerTests
    {
        [TestMethod]
        public void ConvertToByte2_ShouldReturnBgraBytes_ForTextureBackedDxt5Image()
        {
            var pack = new ImagePack
            {
                Version = ImgVersion.Ver5
            };
            var handler = new FifthHandler(pack);
            pack.Handler = handler;

            using var sourceBitmap = new Bitmap(2, 2);
            sourceBitmap.SetPixel(0, 0, Color.FromArgb(255, 10, 20, 30));
            sourceBitmap.SetPixel(1, 0, Color.FromArgb(255, 40, 50, 60));
            sourceBitmap.SetPixel(0, 1, Color.FromArgb(255, 70, 80, 90));
            sourceBitmap.SetPixel(1, 1, Color.FromArgb(255, 100, 110, 120));

            var texture = new Texture
            {
                Width = 2,
                Height = 2,
                Type = ColorBits.DXT_5,
                Data = Array.Empty<byte>()
            };
            texture.Pictrue = (Bitmap)sourceBitmap.Clone();

            var img = new ImgFile(pack)
            {
                Index = 0,
                Type = ColorBits.DXT_5,
                Width = 2,
                Height = 2
            };

            var mapField = typeof(FifthHandler).GetField("_map", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(mapField);
            var map = mapField.GetValue(handler) as IDictionary<int, TextureInfo>;
            Assert.IsNotNull(map);
            map[img.Index] = new TextureInfo
            {
                Texture = texture,
                LeftUp = Point.Empty,
                RightDown = new Point(2, 2),
                Top = 0
            };

            byte[] bytes = handler.ConvertToByte2(img, new Size(2, 2));

            Assert.AreEqual(16, bytes.Length);
        }

        [TestMethod]
        public void SetImageSourceEffect_ShouldNotThrow_WhenImageBytesAreCorrupted()
        {
            var pack = new ImagePack
            {
                Version = ImgVersion.Ver2
            };
            pack.Handler = new SecondHandler(pack);

            var img = new ImgFile(pack)
            {
                Index = 0,
                Type = ColorBits.ARGB_8888,
                Width = 2,
                Height = 2,
                CompressMode = CompressMode.ZLIB,
                Data = new byte[] { 0x01, 0x02, 0x03, 0x04 },
                Length = 4
            };
            pack.ImgList.Add(img);

            var frame = new FRAMEModel(0)
            {
                Image = new AniImage("Character/Mage/Effect/cutin/ATMage_BloodMage_neo.img", 0)
                {
                    ImgFile = img
                }
            };

            frame.SetImageSourceEffect();

            Assert.IsNull(frame.ImageSource);
            Assert.IsNull(frame.CompositeImageSource);
        }
    }
}
