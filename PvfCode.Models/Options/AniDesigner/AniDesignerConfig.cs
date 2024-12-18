using DevExpress.Mvvm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Models.Options.AniDesigner
{
    [JsonObject(MemberSerialization.OptOut)]
    public class AniDesignerConfig : ViewModelBase
    {
        private System.Windows.Media.Color? _PreviewBackBrush;

        public System.Windows.Media.Color PreviewBackBrush
        {
            get
            {
                if (_PreviewBackBrush == null)
                {
                    //_PreviewBackBrush = System.Windows.Media.Brushes.Gray;
                    _PreviewBackBrush = System.Windows.Media.Colors.Gray;
                }

                return _PreviewBackBrush.Value;
            }
            set
            {
                _PreviewBackBrush = value;
                this.RaisePropertyChanged(nameof(PreviewBackBrush));
            }
        }

        private System.Windows.Media.Color? _ImageBorderBrush;

        public System.Windows.Media.Color ImageBorderBrush
        {
            get
            {
                if (_ImageBorderBrush == null)
                {
                    _ImageBorderBrush = System.Windows.Media.Colors.Pink;
                }
                return _ImageBorderBrush.Value;
            }
            set
            {
                _ImageBorderBrush = value; this.RaisePropertyChanged(nameof(ImageBorderBrush));
            }
        }
    }
}