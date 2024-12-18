using DevExpress.Mvvm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.NPK.Utils.Options
{
    [JsonObject(MemberSerialization.OptOut)]
    public class CanvasOptions : BindableBase
    {
        private System.Windows.Media.Color? _BackBrush;

        /// <summary>
        /// 画布背景色
        /// </summary>
        public System.Windows.Media.Color BackBrush
        {
            get
            {
                if (_BackBrush == null)
                {
                    //_PreviewBackBrush = System.Windows.Media.Brushes.Gray;
                    _BackBrush = System.Windows.Media.Colors.Gray;
                }
                return _BackBrush.Value;
            }
            set { _BackBrush = value; this.RaisePropertyChanged(nameof(BackBrush)); }
        }

        private System.Windows.Media.Color? _ImageBorderBrush;

        public System.Windows.Media.Color ImageBorderBrush
        {
            get
            {
                if (_ImageBorderBrush == null)
                {
                    //_PreviewBackBrush = System.Windows.Media.Brushes.Gray;
                    _ImageBorderBrush = System.Windows.Media.Colors.Pink;
                }
                return _ImageBorderBrush.Value;
            }
            set { _ImageBorderBrush = value; this.RaisePropertyChanged(nameof(ImageBorderBrush)); }
        }
    }
}