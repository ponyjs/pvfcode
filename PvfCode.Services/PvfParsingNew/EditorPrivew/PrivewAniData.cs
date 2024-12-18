using PvfCode.NPK.Utils.Models;

namespace PvfCode.Services.PvfParsingNew.EditorPrivew
{
    public class PrivewAniData
    {
        private string _icon;

        public string Icon
        {
            get { return _icon == null ? string.Empty : _icon; }
            set { _icon = value; }
        }

        public int IconIndex { get; set; }

        public int Delay { get; set; }

        public ImgFile Sprite { get; set; }
    }
}