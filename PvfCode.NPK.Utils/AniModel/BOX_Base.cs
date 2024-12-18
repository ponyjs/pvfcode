using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel
{
    public abstract class BOX_Base
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        //长
        public int L { get; set; }

        //宽
        public int W { get; set; }

        //高
        public int H { get; set; }

        public BOX_Base(int x, int y, int z, int l, int w, int h)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
            this.L = l;
            this.W = w;
            this.H = h;
        }

        public string ToString(string section)
        {
            return $"\t{section}\r\n\t\t{X}\t{Y}\t{Z}\t{L}\t{W}\t{H}";
        }
    }

    public class ATTACK_BOX : BOX_Base
    {
        public ATTACK_BOX(int x, int y, int z, int l, int w, int h) : base(x, y, z, l, w, h)
        {
        }

        //这里要注意底层是否能够获得到值
        public override string ToString()
        {
            return base.ToString("[ATTACK BOX]");
        }
    }

    public class DAMAGE_BOX : BOX_Base
    {
        public DAMAGE_BOX(int x, int y, int z, int l, int w, int h) : base(x, y, z, l, w, h)
        {
        }

        //这里要注意底层是否能够获得到值
        public override string ToString()
        {
            return base.ToString("[DAMAGE BOX]");
        }
    }
}