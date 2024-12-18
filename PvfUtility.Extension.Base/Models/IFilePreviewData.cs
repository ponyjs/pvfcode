using PvfUtility.Extension.Base.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfUtility.Extension.Base.Models
{
    /// <summary>
    /// 文件预览数据 接口
    /// </summary>
    public interface IFilePreviewData
    {
        public string Name { get; set; }
        public string Name2 { get; set; }

        /// <summary>
        /// [basic explain]
        /// </summary>
        public string BasicExplain { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public long Price { get; set; }

        /// <summary>
        /// 重量
        /// </summary>
        public long Weight { get; set; }

        /// <summary>
        /// 稀有类型
        /// </summary>
        public ItemRarityEx Rarity { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 交易限制
        /// </summary>
        public int AttachType { get; set; }

        /// <summary>
        /// 武器类型
        /// </summary>
        public ItemWeaponTypeEx ItemWeaponType { get; set; }

        /// <summary>
        /// 可用职业
        /// </summary>
        public UsableJobTypeEx UsableJob { get; set; }

        /// <summary>
        /// 力量 例: +100
        /// </summary>
        public string PhysicalAttack { get; set; }

        /// <summary>
        /// 智力 例：+200
        /// </summary>
        public string MagicalAttack { get; set; }
    }
}