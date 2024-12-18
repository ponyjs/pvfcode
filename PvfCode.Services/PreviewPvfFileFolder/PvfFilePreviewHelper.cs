using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    public class PvfFilePreviewHelper
    {
        public static string? GetEquWhiteAttributes(ScriptFileParserNew scriptFileParserNewNew, List<SectionBase> sections, PvfGroup Pvf)
        {
            if (sections == null) return null;

            StringBuilder bui = new StringBuilder();
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[equipment physical attack]", sections, out var equipment_physical_attack))
            {
                bui.AppendLine(($"物理攻击力 +{equipment_physical_attack}"));
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[equipment magical attack]", sections, out var equipment_magical_attack))
            {
                bui.AppendLine(($"魔法攻击力 +{equipment_magical_attack}"));
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[separate attack]", sections, out var SeparateAttack))
            {
                bui.AppendLine($"独立攻击力 +{SeparateAttack}");
            }

            if (scriptFileParserNewNew.GetSectionValueArray(sections.Where(it => it.GetSectionName() == "[equipment magical defense]").FirstOrDefault(), out var EquipmentMagicalDefense))
            {
                if (EquipmentMagicalDefense.Count >= 1)
                    bui.AppendLine($"魔法防御力 +{EquipmentMagicalDefense[0]}");
            }
            if (scriptFileParserNewNew.GetSectionValueArray(sections.Where(it => it.GetSectionName() == "[equipment physical defense]").FirstOrDefault(), out var EquipmentPhysicalDefense))
            {
                if (EquipmentPhysicalDefense.Count >= 1)
                {
                    bui.AppendLine($"物理防御力 +{EquipmentPhysicalDefense[0]}");
                }
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[magical attack]", sections, out var MagicalAttack))
            {
                bui.AppendLine($"智力 +{MagicalAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[magical defense]", sections, out var MagicalDefense))
            {
                bui.AppendLine($"精神 +{MagicalDefense}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[physical attack]", sections, out var PhysicalAttack))
            {
                bui.AppendLine($"力量 +{PhysicalAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[physical defense]", sections, out var PhysicalDefense))
            {
                bui.AppendLine($"体力 +{PhysicalDefense}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[anti evil]", sections, out var AntiEvil))
            {
                bui.AppendLine($"抗魔值 +{AntiEvil}");
            }
            return bui.Length > 0 ? bui.ToString() : null;
        }

        public static string? EquBlueAttributes(ScriptFileParserNew scriptFileParserNewNew, List<SectionBase> sections, PvfGroup Pvf)
        {
            if (sections == null) return null;

            StringBuilder bui = new StringBuilder();

            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[MP regen speed]", sections, out var RegenSpeed))
            {
                bui.AppendLine($"每分钟恢复{ValueX(RegenSpeed, 3)}MP (实际效果{ValueX(RegenSpeed, 11)})");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[HP regen speed]", sections, out var HPRegenSpeed))//[HP regen speed]
            {
                bui.AppendLine($"每分钟恢复{ValueX(HPRegenSpeed, 3)}HP (实际效果{ValueX(HPRegenSpeed, 11)})");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[HP MAX]", sections, out var HPMax))
            {
                bui.AppendLine($"HP最大值 +{HPMax} (实际效果 +{ValueX(HPMax, 1.73)})");
            }

            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[MP MAX]", sections, out var MPMax))
            {
                bui.AppendLine($"MP最大值 +{MPMax} (实际效果 +{ValueX(MPMax, 1.73)}");
            }

            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[hit recovery]", sections, out var HitRecovery))
            {
                bui.AppendLine($"硬直 +{HitRecovery}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[rigidity]", sections, out var rigidity))
            {
                bui.AppendLine($"硬直 +{rigidity}");
            }
            if (GeteLemental_property(scriptFileParserNewNew, sections, Pvf, out var elemental_property))
            {
                bui.AppendLine($"{elemental_property}");
            }
            //            [fire element] 火属性
            //[water element] 冰属性
            //[light element] 光属性
            //[dark element] 暗属性
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[attack speed]", sections, out var AttackSpeed))
            {
                bui.AppendLine($"攻击速度 +{ValueX(AttackSpeed, 0.1)}%");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[cast speed]", sections, out var CastSpeed))
            {
                bui.AppendLine($"释放速度 +{ValueX(CastSpeed, 0.1)}%");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[move speed]", sections, out var MoveSpeed))
            {
                bui.AppendLine($"移动速度 +{ValueX(MoveSpeed, 0.1)}%");
            }

            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[physical critical hit]", sections, out var PhysicalCriticalHit))
            {
                bui.AppendLine($"物理暴击率 +{PhysicalCriticalHit}%");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[magical critical hit]", sections, out var MagicalCriticalHit))
            {
                bui.AppendLine($"魔法暴击率 +{MagicalCriticalHit}%");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[inventory limit]", sections, out var inventory_limit))
            {
                bui.AppendLine($"增加负重上限 +{ValueX(inventory_limit, 0.001)}kg");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[fire attack]", sections, out var FireAttack))
            {
                bui.AppendLine($"火属性强化 +{FireAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[dark attack]", sections, out var DrakAttack))
            {
                bui.AppendLine($"暗属性强化 +{DrakAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[water attack]", sections, out var WaterAttack))
            {
                bui.AppendLine($"冰属性强化 +{WaterAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[light attack]", sections, out var LightAttack))
            {
                bui.AppendLine($"光属性强化 +{LightAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[all elemental attack]", sections, out var AllElementalAttack))
            {
                bui.AppendLine($"所有属性强化 +{AllElementalAttack}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[fire resistance]", sections, out var FireResistance))
            {
                bui.AppendLine($"火属性抗性 +{FireResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[dark resistance]", sections, out var DarkResistance))
            {
                bui.AppendLine($"暗属性抗性 +{DarkResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[light resistance]", sections, out var LightResistance))
            {
                bui.AppendLine($"光属性抗性 +{LightResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[water resistance]", sections, out var WaterResistance))
            {
                bui.AppendLine($"冰属性抗性 +{WaterResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[slow resistance]", sections, out var SlowResistance))
            {
                bui.AppendLine($"减速抗性 +{SlowResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[freeze resistance]", sections, out var FreezeResistance))
            {
                bui.AppendLine($"冰冻抗性 +{FreezeResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[poison resistance]", sections, out var PoisonResistance))
            {
                bui.AppendLine($"中毒抗性 +{PoisonResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[stun resistance]", sections, out var StunResistance))
            {
                bui.AppendLine($"眩晕抗性 +{StunResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[curse resistance]", sections, out var CurseResistance))
            {
                bui.AppendLine($"诅咒抗性 +{CurseResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[blind resistance]", sections, out var BlindResistance))
            {
                bui.AppendLine($"失明抗性 +{BlindResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[lightning resistance]", sections, out var LightningResistance))
            {
                bui.AppendLine($"感电抗性 +{LightningResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[stone resistance]", sections, out var StoneResistance))
            {
                bui.AppendLine($"石化抗性 +{StoneResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[sleep resistance]", sections, out var SleepResistance))
            {
                bui.AppendLine($"睡眠抗性 +{SleepResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[burn resistance]", sections, out var BurnResistance))
            {
                bui.AppendLine($"灼伤抗性 +{BurnResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[bleeding resistance]", sections, out var BleedingResistance))
            {
                bui.AppendLine($"流血抗性 +{BleedingResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[piercing resistance]", sections, out var PiercingResistance))
            {
                bui.AppendLine($"穿刺抗性 +{PiercingResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[confuse resistance]", sections, out var ConfuseResistance))
            {
                bui.AppendLine($"混乱抗性 +{ConfuseResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[hold resistance]", sections, out var HoldResistance))
            {
                bui.AppendLine($"束缚抗性 +{HoldResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[all elemental resistance]", sections, out var AllElementalResistance))
            {
                bui.AppendLine($"所有属性抗性 +{AllElementalResistance}");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[all activestatus resistance]", sections, out var all_activestatus_resistance))
            {
                bui.AppendLine($"所有异常状态抗性 +{all_activestatus_resistance}");
            }

            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[stuck resistance]", sections, out var StuckResistance))
            {
                bui.AppendLine($"回避率 +{ValueX(StuckResistance, 0.1)}%");
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[stuck]", sections, out var stuck))
            {
                if (!string.IsNullOrEmpty(stuck))
                {
                    if (int.TryParse(stuck, out int stuckInt))
                    {
                        if (stuckInt < 0)
                        {
                            bui.AppendLine($"命中率 +{stuck.ToString().Remove(0, 1)}%");
                        }
                        else
                        {
                            bui.AppendLine($"命中率 -{stuck.ToString()}%");
                        }
                    }
                    else if (float.TryParse(stuck, out var stuckFloat))
                    {
                        if (stuckFloat < 0)
                        {
                            bui.AppendLine($"命中率 +{stuck.ToString().Remove(0, 1)}%");
                        }
                        else
                        {
                            bui.AppendLine($"命中率 -{stuck.ToString()}%");
                        }
                    }
                    else
                    {
                        bui.AppendLine($"命中率 +{stuck?.ToString()}%");
                    }
                }
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[jump power]", sections, out var JumpPower))
            {
                bui.AppendLine($"跳跃力 +{JumpPower}");
            }
            if (scriptFileParserNewNew.GetItemAuraExplainDataString(sections, out var ItemAuraExplainData))
            {
                bui.AppendLine(ItemAuraExplainData.ToString());
            }
            if (scriptFileParserNewNew.GetSectionValue(Pvf, "[room list move speed rate]", sections, out var room_list_move_speed_rate))
            {
                bui.AppendLine($"城镇内移动速度 +{ValueX(room_list_move_speed_rate, 100)}%");
            }
            if (scriptFileParserNewNew.GetGetSkillLevelUpString(sections, out var SkillLevelUp))
            {
                bui.AppendLine(SkillLevelUp.ToString());
            }
            return bui.Length > 0 ? bui.ToString() : null;
        }

        /// <summary>
        /// 获取属性攻击
        /// </summary>
        /// <param name="scriptFileParserNewNew"></param>
        /// <param name="sections"></param>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        private static bool GeteLemental_property(ScriptFileParserNew scriptFileParserNewNew, List<SectionBase> sections, PvfGroup pvf, out string? val)
        {
            val = null;
            var section = sections.Where(it => it.GetSectionName() == "[elemental property]").FirstOrDefault();
            if (section == null) return false;
            if (scriptFileParserNewNew.GetSectionStringArray(section, out var arr))
            {
                List<string> list = new List<string>();
                foreach (var item in arr)
                {
                    switch (item)
                    {
                        case "[fire element]":
                            list.Add("火属性攻击");
                            break;

                        case "[water element]":
                            list.Add("冰属性攻击");
                            break;

                        case "[light element]":
                            list.Add("光属性攻击");
                            break;

                        case "[dark element]":
                            list.Add("暗属性攻击");
                            break;

                        default:
                            list.Add("未能识别的属性攻击");
                            break;
                    }
                }
                val = string.Join("\r\n", list);
                return true;
            }
            return false;
        }

        private static string ValueX(string? obj, double f)
        {
            if (string.IsNullOrEmpty(obj)) return null;
            if (obj.Contains("."))
            {
                //var val = DataHelper.FormatFloat();

                return (float.Parse(obj) * (float)f).ToString("0.00");
            }
            else
            {
                var val = (int.Parse(obj) * f).ToString();
                return val.Contains(".") ? float.Parse(val).ToString("0.00") : val;
            }
            return null;
        }
    }
}