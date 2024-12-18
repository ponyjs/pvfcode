using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop.AdvertisingPosition
{
    /// <summary>
    /// 广告位信息 接口
    /// </summary>
    public interface IAdvertisingPositionInfo
    {
        /// <summary>
        /// 数据库ID
        /// </summary>
        int Id { get; set; }

        /// <summary>
        /// 广告标题
        /// </summary>
        string? Title { get; set; }
        /// <summary>
        /// 短标题
        /// </summary>
        string? ShortTitle { get; set; }
        /// <summary>
        /// 广告位链接
        /// </summary>
        string? Url { get; set; }

        /// <summary>
        /// 广告位图片
        /// </summary>
        string? ImageUrl { get; set; }

        /// <summary>
        /// 广告创建日期
        /// </summary>
        DateTime Create { get; set; }

        /// <summary>
        /// 广告到期时间
        /// </summary>
        DateTime OverTime { get; set; }

        /// <summary>
        /// 广告发布时间 续费时间也是它
        /// </summary>
        DateTime? ReleaseDate { get; set; }

        string? Tooltip { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        string? Description { get; set; }

        /// <summary>
        /// 是顶置广告
        /// </summary>
        public bool IsTop { get; set; }
    }
}