using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.Models
{
    public class TextureInfo
    {
        public Texture Texture { set; get; }

        /// <summary>
        ///     左上角顶点坐标
        /// </summary>
        public Point LeftUp { set; get; }

        /// <summary>
        ///     右下角顶点坐标
        /// </summary>
        public Point RightDown { set; get; }

        /// <summary>
        ///     大小
        /// </summary>
        public Size Size => new Size(RightDown.X - LeftUp.X, RightDown.Y - LeftUp.Y);

        public int Top { set; get; }

        public Rectangle Rectangle => new Rectangle(LeftUp, Size);

        public int Unknown { get; set; }
    }
}