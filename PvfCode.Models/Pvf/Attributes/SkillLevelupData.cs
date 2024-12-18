using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Pvf.Attributes
{
    /// <summary>
    /// 技能提升数据 [skill levelup]
    /// </summary>
    public class SkillLevelupData
    {
        public string JobType { get; set; }

        public int SkillId { get; set; }

        public int UpLevel { get; set; }

    }
}
