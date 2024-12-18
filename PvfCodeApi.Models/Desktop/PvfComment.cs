using PvfCode;
using PvfCode.Dot.Desktop.Enums;
using SqlSugar;
using System.ComponentModel.DataAnnotations;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// PVF 注释
    /// </summary>
    [SugarTable("pvf_comment", "PVF注释")]
    public class PvfComment : BaseId
    {
        [Display(Name = "文件类型")]
        [SugarColumn(ColumnDataType = "tinyint(2)", IsNullable = true)]
        public PvfFileType? FileType { get; set; }

        /// <summary>
        /// 注释源 节或 字符串内 不包含 ``不包含 [] 不包含 [/]
        /// </summary>
        [Display(Name = "对象")]
        [Required(ErrorMessage = "{0}是必填项")]

        public string Section { get; set; }

        [Display(Name = "注释")]
        [Required(ErrorMessage = "{0}是必填项")]
        [SugarColumn(ColumnDataType = "text")]
        public string Comment { get; set; }

        public int UserId { get; set; }

        /// <summary>
        /// 作者列表
        /// </summary>
        [Display(Name = "作者们")]
        [SugarColumn(IsNullable = true)]
        public string Authors { get; set; }

        /// <summary>
        /// 管理员设定为True后才能给大家阅读
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(1)")]

        public bool IsShare { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool AdminIsRead { get; set; }

        /// <summary>
        /// 是节还是字符串
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(2)")]
        [Display(Name = "高亮类型")]
        public PvfCommentType PvfCommentType { get; set; }
        [Display(Name = "创建时间")]
        public DateTime Create { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? UpdateTime { get; set; }
    }
}