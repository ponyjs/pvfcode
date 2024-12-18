using PvfCode.NPK.Utils.Models;

using System.Windows.Media;

namespace PvfCode.NPK.Utils.AniModel
{
    public class RGBA
    {
        public double R { get; set; }
        public double G { get; set; }
        public double B { get; set; }
        public double A { get; set; }

        public RGBA(double r, double g, double b, double a)
        {
            this.R = r;
            this.G = g;
            this.B = b;
            this.A = a;
        }

        public RGBA()
        {
        }

        public override string ToString()
        {
            return $"{R}\t{G}\t{B}\t{A}";
        }

        public bool IsNull()
        {
            return R == 0 && G == 0 && B == 0 && A == 0;
        }

        /// <summary>
        /// 初始化染色
        /// </summary>
        public void InitImageDyeing(ImgFile imgFile)
        {
            if (imgFile != null && !this.IsNull())
            {
                Color? vl = this.IsNull() ? null : Color;
                imgFile.AniImageDye(vl);
            }
        }

        public Color Color
        {
            get
            {
                return Color.FromArgb((byte)(A), (byte)(R), (byte)(G), (byte)(B));
            }
            set
            {
                this.A = value.A;
                this.R = value.R;
                this.G = value.G;
                this.B = value.B;
            }
        }
    }
}