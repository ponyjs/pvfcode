using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel
{
    /// <summary>
    /// 图像缩放 不仅仅可以用来改变 贴图显示的大小还可以进行翻转等操作
    /// </summary>
    public class ImageRate
    {
        public ImageRate(float left, float right)
        {
            this.ScaleX = left;
            this.ScaleY = right;
        }

        public float ScaleX { get; set; }

        public float ScaleY { get; set; }

        public bool IsNull()
        {
            return ScaleX == 0 && ScaleY == 0;
        }

        public override string ToString()
        {
            return $"\t[IMAGE RATE]\r\n\t\t{ScaleX}\t{ScaleY}";
        }
    }
}