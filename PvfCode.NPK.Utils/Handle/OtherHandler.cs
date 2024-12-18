using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using System.Drawing;
using System.IO;

namespace PvfCode.NPK.Utils.Handle
{
    /// <summary>
    ///     其他类型文件的处理
    /// </summary>
    public class OtherHandler : HandlerBase
    {
        private byte[] _data = new byte[0];

        public OtherHandler(ImagePack album) : base(album)
        {
        }

        public override byte[] AdjustData()
        {
            return _data;
        }

        public override Bitmap ConvertToBitmap(ImgFile entity)
        {
            return null;
        }

        public override byte[] ConvertToByte(ImgFile entity)
        {
            return new byte[0];
        }

        public override byte[] ConvertToByte2(ImgFile entity, Size size2)
        {
            throw new NotImplementedException();
        }

        public override bool CreateFromStream(Stream stream)
        {
            stream.Read((int)Pack.IndexLength, out _data);
            Pack.Data = _data;
            return true;
        }
    }
}