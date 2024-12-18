using PvfCode.Dot.Desktop.Enums;

namespace PvfCode.Dot.Desktop.interfaces
{
    public interface IMacroData
    {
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

        public int DownLoadNumber { get; set; }

        public DateTime Create { get; set; }
    }
}