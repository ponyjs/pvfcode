using System.Windows.Media;
using static PvfCode.ResPathBase;

namespace PvfCode.Images
{
    public class ResSearch
    {
        /// <summary>
        /// 正则表达式
        /// </summary>
        public ImageSource RegularExpression
        {
            get { return Res.Instance.GetSvgImage(ResSearchPathBase.RegularExpression); }
        }
    }
}