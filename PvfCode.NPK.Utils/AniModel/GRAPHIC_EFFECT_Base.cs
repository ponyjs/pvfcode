using DevExpress.Mvvm.POCO;
using DevExpress.Mvvm;
using PvfCode.NPK.Utils.AniModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel
{
    public class GRAPHIC_EFFECT_Base : BindableBase
    {
        [RefreshProperties(RefreshProperties.All)]
        public Effect_Item Type
        {
            get { return GetProperty(() => Type); }
            set { SetProperty(() => Type, value); }
        }

        private RGB _RGB;

        public RGB RGB
        {
            get
            {
                if (_RGB == null)
                {
                    _RGB = new RGB(0, 0, 0);
                }
                return _RGB;
            }
            set
            {
                _RGB = value;
                this.RaisePropertyChanged(nameof(RGB));
            }
        }

        public short X
        {
            get { return GetProperty(() => X); }
            set { SetProperty(() => X, value); }
        }

        public short Y
        {
            get { return GetProperty(() => Y); }
            set { SetProperty(() => Y, value); }
        }

        public GRAPHIC_EFFECT_Base()
        {
        }

        public GRAPHIC_EFFECT_Base(short x, short y, Effect_Item type)
        {
            X = x;
            Y = y;
            this.Type = type;
        }

        public override string ToString()
        {
            return this.Type.ToString();
        }
    }
}