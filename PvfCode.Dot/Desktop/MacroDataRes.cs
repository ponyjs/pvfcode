using PvfCode.Dot.Desktop.Enums;

namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 宏DTO
    /// </summary>
    public class MacroDataRes : ModelBase
    {
        private string _Title;

        /// <summary>
        /// 标题
        /// </summary>
        public string Title
        {
            get
            {
                if (_Title == null)
                {
                    _Title = string.Empty;
                }
                return _Title;
            }
            set { _Title = value; this.DoNotify(nameof(Title)); }
        }

        private string _Instructions;

        /// <summary>
        /// 简要说明
        /// </summary>
        public string Instructions
        {
            get
            {
                if (_Instructions == null)
                {
                    _Instructions = string.Empty;
                }
                return _Instructions;
            }
            set { _Instructions = value; this.DoNotify(nameof(Instructions)); }
        }

        private string _DetailedInstructions;

        /// <summary>
        /// 详细说明
        /// </summary>
        public string DetailedInstructions
        {
            get
            {
                if (_DetailedInstructions == null)
                {
                    _DetailedInstructions = string.Empty;
                }
                return _DetailedInstructions;
            }
            set { _DetailedInstructions = value; this.DoNotify(nameof(DetailedInstructions)); }
        }

        /// <summary>
        /// 录制的宏数据
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// 宏类型
        /// </summary>
        public MacroType MacroType { get; set; }

        public DateTime Create { get; set; }
    }
}