using PvfCode.Dot.Desktop.Enums;
using PvfCode.Dot.Desktop.interfaces;
using SqlSugar;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// 宏数据
    /// </summary>
    [SugarTable("macro_data", "宏数据")]
    public class MacroData : BaseId, IMacroData
    {
        public int UserId { get; set; }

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
        [SugarColumn(ColumnDataType = "text")]
        public string DetailedInstructions { get; set; }

        /// <summary>
        /// 录制的宏数据
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsJson = true)]
        public object Data { get; set; }

        /// <summary>
        /// 宏类型
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(2)")]
        public MacroType MacroType { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool IsShare { get; set; }

        public int DownLoadNumber { get; set; }

        public DateTime Create { get; set; }
    }
}