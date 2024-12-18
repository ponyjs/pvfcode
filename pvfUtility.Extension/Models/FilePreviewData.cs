using PvfUtility.Extension.Base.Models;
using PvfUtility.Extension.Base.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.Extension.Models
{
    /// <summary>
    /// 文件预览数据
    /// </summary>
    public class FilePreviewData : IFilePreviewData
    {
        public string Name { get; set; }
        public string Name2 { get; set; }
        public string BasicExplain { get; set; }
        public long Price { get; set; }
        public long Weight { get; set; }
        public ItemRarityEx Rarity { get; set; }
        public int Level { get; set; }
        public int AttachType { get; set; }
        public ItemWeaponTypeEx ItemWeaponType { get; set; }
        public UsableJobTypeEx UsableJob { get; set; }
        public string PhysicalAttack { get; set; }
        public string MagicalAttack { get; set; }
    }
}