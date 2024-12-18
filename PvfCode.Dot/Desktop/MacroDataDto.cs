using PvfCode.Dot.Desktop.Enums;
using PvfCode.Dot.Desktop.interfaces;

namespace PvfCode.Dot.Desktop
{
    public class MacroDataDto : IMacroData
    {
        public int Id { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 简要说明
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// 详细说明
        /// </summary>

        public string DetailedInstructions { get; set; }

        /// <summary>
        /// 录制的宏数据
        /// </summary>

        public object Data { get; set; }

        /// <summary>
        /// 宏类型
        /// </summary>

        public MacroType MacroType { get; set; }

        public bool IsShare { get; set; }

        public int DownLoadNumber { get; set; }
        private string _NickName;
        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_NickName))
                {
                    _NickName = "热心网友";
                }
                return _NickName;
            }
            set
            {
                _NickName = value;
            }
        }

        public string Avatar { get; set; }

        public DateTime Create { get; set; }
    }
}