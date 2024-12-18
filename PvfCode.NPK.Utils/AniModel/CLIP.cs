using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using DevExpress.Mvvm;

namespace PvfCode.NPK.Utils.AniModel
{
    public class CLIP : BindableBase
    {
        //上
        public short X1
        {
            get { return GetProperty(() => X1); }
            set { SetProperty(() => X1, value, Up); }
        }

        // 下
        public short X2
        {
            get { return GetProperty(() => X2); }
            set { SetProperty(() => X2, value, Up); }
        }

        // 左
        public short Y1
        {
            get { return GetProperty(() => Y1); }
            set { SetProperty(() => Y1, value, Up); }
        }

        // 右
        public short Y2
        {
            get { return GetProperty(() => Y2); }
            set { SetProperty(() => Y2, value, Up); }
        }

        public CLIP()
        {
        }

        public CLIP(short x1, short y1, short x2, short y2)
        {
            this.X1 = x1;
            this.Y1 = y1;
            this.X2 = x2;
            this.Y2 = y2;
        }
        public Point Center
        {
            get
            {
                return new(this.X2, this.Y2);
            }
        }
        public Rect RECT
        {
            get
            {
                return new Rect(1, 1, 1, 1)
                {
                    X = this.X1,
                    Y = this.Y1,
                    Width = this.X2,
                    Height = this.Y2
                };
            }
        }

        private void Up()
        {
            this.RaisePropertyChanged(nameof(RECT));
            this.RaisePropertyChanged(nameof(Center));
        }

        public bool IsNull()
        {
            return X1 == 0 && Y1 == 0 && Y2 == 0 && X2 == 0;
        }

        public override string ToString()
        {
            return $"{X1}\t{X2}\t{Y1}\t{Y2}";
        }
    }
}