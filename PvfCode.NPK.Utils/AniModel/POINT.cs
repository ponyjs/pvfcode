using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel
{
    public class POINT : BindableBase
    {
        //[RefreshProperties(RefreshProperties.All)]
        public int X
        {
            get { return GetProperty(() => X); }
            set { SetProperty(() => X, value); }
        }

        //[RefreshProperties(RefreshProperties.All)]
        public int Y
        {
            get { return GetProperty(() => Y); }
            set { SetProperty(() => Y, value); }
        }

        public POINT(int x, int y)
        {
            this.X = x;
            this.Y = y;
        }

        public override string ToString()
        {
            return $"({X},{Y})";
        }
    }
}