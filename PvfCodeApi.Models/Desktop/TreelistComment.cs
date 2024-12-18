using SqlSugar;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// 树列表注释
    /// </summary>
    [SugarTable("treelist_comment", "树列表注释")]
    public class TreelistComment
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public int UserId { get; set; }

        public string FilePath { get; set; }

        /// <summary>
        /// 注释
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 详细注释
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDataType = "text(0)")]
        public string DetailedComment { get; set; }

        [SugarColumn(IsNullable = true)]
        public string NickName { get; set; }

        [SugarColumn(IsNullable = true)]
        public string NickNames { get; set; }

        /// <summary>
        /// 用户同意分享
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool MasterIsShare { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool AdminIsRead { get; set; }

        /// <summary>
        /// 管理员已允许共享 同一个文件路径 只允许一个公开分享
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool AdminAllowShare { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Create { get; set; }
    }
}