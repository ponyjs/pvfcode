using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Newtonsoft.Json;
using PvfCode.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PvfCode.Models.Options
{
    /// <summary>
    /// PVF文件预览 选项
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class PvfFilePreviewOptions : ViewModelBase
    {
        private Dictionary<ThemeType, PvfFilePreviewColorOptions> _ColorConfigs;

        public Dictionary<ThemeType, PvfFilePreviewColorOptions> ColorConfigs
        {
            get
            {
                if (_ColorConfigs == null)
                {
                    _ColorConfigs = new();
                }
                foreach (var item in Enum.GetValues(typeof(ThemeType)))
                {
                    var type = (ThemeType)Enum.Parse(typeof(ThemeType), item.ToString());
                    if (!_ColorConfigs.ContainsKey(type))
                    {
                        _ColorConfigs.Add(type, new(type));
                    }
                }
                return _ColorConfigs;
            }
        }

        public void ChangedCurrentColorConfing()
        {
            this.RaisePropertiesChanged(nameof(CurrentColorConfing));
        }

        [JsonIgnore]
        public PvfFilePreviewColorOptions CurrentColorConfing
        {
            get
            {
                if (ColorConfigs.TryGetValue(AppSetting.Instance.NowThemeType, out var val))
                {
                    return val;
                }
                return null;
            }
        }
        private double? _FontSize;
        public double? FontSize
        {
            get {

                if (_FontSize == null)
                {
                    _FontSize = 12;
                }
                return _FontSize;
            }
            set { _FontSize = value;this.RaisePropertyChanged(nameof(FontSize)); }
        }

        /// <summary>
        /// 禁用
        /// </summary>
        public bool ForbidShowToolTip
        {
            get { return GetProperty(() => ForbidShowToolTip); }
            set { SetProperty(() => ForbidShowToolTip, value); }
        }

        private bool? _EnableAniHoverPreview;
        /// <summary>
        /// 启用ANI文件悬浮预览
        /// </summary>
        public bool EnableAniHoverPreview
        {
            get { return _EnableAniHoverPreview ?? true; }
            set { _EnableAniHoverPreview = value; RaisePropertyChanged(nameof(EnableAniHoverPreview)); }
        }

        private bool? _EnableAlsHoverPreview;
        /// <summary>
        /// 启用ALS文件悬浮预览
        /// </summary>
        public bool EnableAlsHoverPreview
        {
            get { return _EnableAlsHoverPreview ?? true; }
            set { _EnableAlsHoverPreview = value; RaisePropertyChanged(nameof(EnableAlsHoverPreview)); }
        }

        private bool? _EnableObjHoverPreview;
        /// <summary>
        /// 启用OBJ文件悬浮预览
        /// </summary>
        public bool EnableObjHoverPreview
        {
            get { return _EnableObjHoverPreview ?? true; }
            set { _EnableObjHoverPreview = value; RaisePropertyChanged(nameof(EnableObjHoverPreview)); }
        }
    }

    [JsonObject(MemberSerialization.OptOut)]
    public class PvfFilePreviewColorOptions : ViewModelBase
    {
        public PvfFilePreviewColorOptions(ThemeType themeTypeChina)
        {
            this.ThemeTypeChina = themeTypeChina;
        }

        public ThemeType ThemeTypeChina { get; set; }
        private System.Windows.Media.Color? _PvfFilePreviewBackBrush;

        /// <summary>
        /// 背景色
        /// </summary>
        public System.Windows.Media.Color PvfFilePreviewBackBrush
        {
            get
            {
                if (_PvfFilePreviewBackBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _PvfFilePreviewBackBrush = ToColor("#EA000000");

                            break;

                        case ThemeType.VS2019Dark:
                            _PvfFilePreviewBackBrush = ToColor("#E0052236");
                            break;

                        case ThemeType.VS2019Light:
                            _PvfFilePreviewBackBrush = ToColor("#EA000000");

                            break;
                    }
                }
                return _PvfFilePreviewBackBrush.Value;
            }
            set
            {
                _PvfFilePreviewBackBrush = value;
                this.RaisePropertyChanged(nameof(PvfFilePreviewBackBrush));
            }
        }

        private System.Windows.Media.Color? _PvfFilePreviewBorderBrush;

        /// <summary>
        /// 边框色
        /// </summary>
        public System.Windows.Media.Color PvfFilePreviewBorderBrush
        {
            get
            {
                if (_PvfFilePreviewBorderBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _PvfFilePreviewBorderBrush = ToColor("#5d6b99");

                            break;

                        case ThemeType.VS2019Dark:
                            _PvfFilePreviewBorderBrush = ToColor("#007acc");
                            break;

                        case ThemeType.VS2019Light:
                            _PvfFilePreviewBorderBrush = ToColor("#007acc");

                            break;
                    }
                }
                return _PvfFilePreviewBorderBrush.Value;
            }
            set
            {
                _PvfFilePreviewBorderBrush = value;
                this.RaisePropertyChanged(nameof(PvfFilePreviewBorderBrush));
            }
        }

        private Color ToColor(string str)
        {
            return (Color)System.Windows.Media.ColorConverter.ConvertFromString(str);
            var arr = str.Split(",", options: StringSplitOptions.RemoveEmptyEntries);
            if (arr.Length != 4)
            {
                return System.Windows.Media.Color.FromArgb(0, 0, 0, 0);
            }
            return System.Windows.Media.Color.FromArgb(ToByte(arr[3]), ToByte(arr[0]), ToByte(arr[1]), ToByte(arr[2]));
        }

        private byte ToByte(string str)
        {
            return byte.TryParse(str, out var b) ? b : (byte)0;
        }

        [Command]
        public void OnRest()
        {
            this._PvfFilePreviewBackBrush = null;
            this.RaisePropertyChanged(nameof(PvfFilePreviewBackBrush));
        }
    }
}