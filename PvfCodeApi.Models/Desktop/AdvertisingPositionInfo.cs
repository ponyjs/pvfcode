using PvfCode.Dot.Desktop.AdvertisingPosition;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Models.Desktop
{
    [SugarTable("Advertising_Position_Info", "客户端广告位信息")]
    public class AdvertisingPositionInfo : IAdvertisingPositionInfo
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public string? Url { get; set; }

        public string? ImageUrl { get; set; }

        public string? Title { get; set; }
        public string? ShortTitle { get; set; }

        public DateTime Create { get; set; }
        public DateTime OverTime { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [SugarColumn(IsNullable = true, OldColumnName = "text")]
        public string? Tooltip { get; set; }

        public int Sort { get; set; }

        [SugarColumn(IsNullable = true, OldColumnName = "text")]
        public string? Description { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool IsTop { get; set; }
    }
}