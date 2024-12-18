using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop.AdvertisingPosition
{
    /// <summary>
    /// 广告位Item DTO
    /// </summary>
    public class AdvertisingPositionInfoDto : IAdvertisingPositionInfo
    {
        public string? Title { get; set; }
        public string? ShortTitle { get; set; }

        public string? Url { get; set; }

        public string? ImageUrl { get; set; }
        public int Id { get; set; }
        public DateTime Create { get; set; }
        public DateTime OverTime { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? Tooltip { get; set; }
        public string? Description { get; set; }

        /// <summary>
        /// 是定置广告
        /// </summary>
        public bool IsTop { get; set; }
    }
}