using PvfCode;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Dot.Desktop.interfaces;
using SqlSugar;
using System.ComponentModel.DataAnnotations;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// 智能提示数据
    /// </summary>
    [SugarTable("code_completion_data", "智能提示数据")]
    public class CodeCompletionData : BaseId, ICodeCompletionData
    {
        public int UserId { get; set; }

        [Display(Name = "对象")]
        public string Text { get; set; }

        /// <summary>
        /// 描述 说明
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDataType = "varchar(200)")]
        public string Description { get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        public double Priority { get; set; }

        /// <summary>
        /// Section 有结束部分
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(1)", IsNullable = true)]
        public bool HaveEndSection { get; set; }

        /// <summary>
        /// 高亮类型
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(2)", IsNullable = true)]
        public HighlightingType HighlightingType { get; set; }

        /// <summary>
        /// 自动完成文本
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDataType = "text")]
        [Display(Name = "自动完成文本")]
        public string CompleteText
        {
            get; set;
        }

        /// <summary>
        /// 脚本文件类型
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(2)", IsNullable = true)]
        [Display(Name = "脚本文件类型")]
        public CodeCompletScriptType CodeCompletScriptType { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(2)", IsNullable = true)]
        public PvfFileType PvfFileType { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)", IsNullable = true)]
        public bool IsShare { get; set; }

        public DateTime Create { get; set; }
        public string NickNames { get; set; }
    }
}