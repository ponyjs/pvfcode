using PvfCode.Models.Pvf.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    public abstract class avatar_select_ability_Base
    {
        /// <summary>
        /// 命令类型
        /// </summary>
        public string Command { get; set; }

        public abstract string? Text { get; }
    }

    public class avatar_select_ability_Skill : avatar_select_ability_Base
    {
        public avatar_select_ability_Skill(string command, string jobTypeStr, int skillId, int level)
        {
            this.Command = command;
            this.JobTypeStr = jobTypeStr;
            this.SkillId = skillId;
            this.Level = level;
        }

        public string JobTypeStr { get; set; }
        public string SkillName { get; set; }

        public int SkillId { get; set; }

        public int Level { get; set; }

        public override string? Text
        {
            get
            {
                var name = string.IsNullOrEmpty(SkillName) ? this.SkillId.ToString() : SkillName;
                return $"[{name}]技能lv +{Level}";
            }
        }
    }

    public class avatar_select_ability : avatar_select_ability_Base
    {
        public avatar_select_ability(string command, string addType, int value)
        {
            this.Command = command;
            this.AddType = addType;
            this.Value = value;
        }

        public string AddType { get; set; }
        public int Value { get; set; }

        public override string? Text
        {
            get
            {
                PvfFileHelper.avatar_select_abilityCommandTypeDic.TryGetValue(this.Command, out var styleName);
                if (string.IsNullOrEmpty(styleName))
                {
                    styleName = "未识别的效果";
                }
                switch (Command)
                {
                    case "[ACTIVESTATUS_TOLERANCE_ALL]": return $"{styleName} {this.Value} 增加";//所有异常状态抗性
                    case "[ACTIVESTATUS_TOLERANCE_STUCK]": return $"{styleName} {this.Value * 0.1}% 增加";//回避率
                    case "[ATTACK_SPEED]": return $"{styleName} {this.Value * 0.1}% 增加";//攻击速度
                    case "[CAST_SPEED]": return $"{styleName} {this.Value * 0.1}% 增加";//施放速度
                    case "[ELEMENT_TOLERANCE_DARK]": return $"{styleName} {this.Value} 增加";//暗属性抗性
                    case "[ELEMENT_TOLERANCE_FIRE]": return $"{styleName} {this.Value} 增加";//火属性抗性
                    case "[ELEMENT_TOLERANCE_LIGHT]": return $"{styleName} {this.Value} 增加";//光属性抗性
                    case "[ELEMENT_TOLERANCE_WATER]": return $"{styleName} {this.Value} 增加";//冰属性抗性
                    case "[EQUIPMENT_MAGICAL_DEFENSE]": return $"{styleName} {this.Value} 增加";//魔法防御力
                    case "[EQUIPMENT_PHYSICAL_DEFENSE]": return $"{styleName} {this.Value} 增加";//物理防御力
                    case "[HIT_RECOVERY]": return $"{styleName} {this.Value} 增加";//硬直
                    case "[HP MAX]": return $"{styleName} {this.Value} 增加";//HP最大值
                    case "[HP_REGENRATE]": return $"{styleName} {this.Value} 增加";//每分钟恢复HP
                    case "[INVENTORY_MAX_WEIGHT]": return $"{styleName} {this.Value} 增加";//最大负重
                    case "[JUMP_POWER]": return $"{styleName} {this.Value} 增加";//跳跃力
                    case "[MAGICAL ABSOLUTE DEFENSE]": return $"{styleName} {this.Value * 0.1}% 增加";//魔法伤害追加减少
                    case "[MAGICAL_ATTACK]": return $"{styleName} {this.Value} 增加";//智力
                    case "[MAGICAL_DEFENSE]": return $"{styleName} {this.Value} 增加";//精神
                    case "[MOVE_SPEED]": return $"{styleName} {this.Value * 0.1}% 增加";//移动速度
                    case "[MP MAX]": return $"{styleName} {this.Value} 增加";//MP最大值
                    case "[MP_REGENRATE]": return $"{styleName} {this.Value} 增加";//每分钟恢复MP
                    case "[PHYSICAL ABSOLUTE DEFENSE]": return $"{styleName} {this.Value * 0.1}% 增加";//物理伤害追加减少
                    case "[PHYSICAL_ATTACK]": return $"{styleName} {this.Value} 增加";//力量
                    case "[PHYSICAL_DEFENSE]": return $"{styleName} {this.Value} 增加";//体力
                    case "[STUCK ON ATTACK]": return $"{styleName} {this.Value * 0.1}% 增加";//命中率

                }

                return null;
            }
        }
    }
}