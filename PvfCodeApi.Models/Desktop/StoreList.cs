using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PvfCode.Dot.Desktop.Enums;
using SqlSugar;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// 商店列表
    /// </summary>

    [SugarTable("store_list", "商店列表")]
    public class StoreList : BaseId
    {
        public int UserId { get; set; }

        /// <summary>
        /// 商店类型
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(2)")]
        public StoreType Type { get; set; }
        /// <summary>
        /// 宏类型
        /// </summary>
        [SugarColumn(ColumnDataType = "tinyint(2)",IsNullable =true)]
        public MacroType? MacroType { get; set; }
        public string Title { get; set; }

        /// <summary>
        /// 分享的数据
        /// </summary>
        [SugarColumn(IsJson = true, IsNullable = true, ColumnDataType = "LongText")]
        public object Data { get; set; }

        [SugarColumn(IsNullable = true)]
        public string Description { get; set; }

        [SugarColumn(IsNullable = true, ColumnDataType = "varchar(500)")]
        public string DetailedInstructions { get; set; }

        public int DownLoadNumber { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Create { get; set; }

        /// <summary>
        /// 更新世间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}