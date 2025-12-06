using PvfCode.Dot;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Models.Pvf.Enums.Stackable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode
{
    public static class PvfFileHelper
    {
        /// <summary>
        /// 转换lst列表的完整路径
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="lstFile"></param>
        /// <param name="rightPath"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool GetLstFullPath(this PvfPack pvf, PvfFile lstFile, string rightPath, out string filePath)
        {
            string lstPath = lstFile.FileName;
            rightPath = rightPath.ToLower();
            filePath = rightPath;
            if (!string.IsNullOrEmpty(rightPath) && rightPath[0] == '/')
            {
                rightPath = rightPath.Remove(0, 1);
            }
            if (lstPath == "event/bluemarble/bluemarblemap.lst" || lstPath == "event/bluemarble/bluemarbletile.lst")
            {
                filePath = $"event/bluemarble/{rightPath}";
            }
            else if (lstPath == AppSetting.Instance.PvfConfig.StringLstFileName)
            {
                filePath = rightPath;
            }
            else if (lstPath == "creature/script/creature.lst")
            {
                filePath = $"creature/script/{rightPath}";
            }
            else if (lstPath == "etc/randomoption/randomoption.lst")
            {
                filePath = $"etc/randomoption/{rightPath}";
            }
            else if (lstPath == "etc/randomoption/randomoptionskill.lst")
            {
                filePath = $"etc/randomoption/{rightPath}";
            }
            else if (lstPath == "event/eventcharacter/eventcharacter.lst")
            {
                filePath = $"event/eventcharacter/{rightPath}";
            }
            else if (filePath.Contains("../"))
            {
                try
                {
                    while (filePath.Length > 3 && filePath.Substring(0, 3) == "../")
                    {
                        filePath = filePath.Substring(3, filePath.Length - 3);
                    }
                }
                catch (Exception)
                {
                    return false;
                }
            }
            else
            {
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
                {
                    if (lstPath != null && lstPath.StartsWith("list/"))
                    {
                        // 直接跳过，不处理
                        filePath = rightPath;
                    }
                    else
                    {
                        filePath = lstFile.LstItemPathToFilePath(rightPath).ToLower();
                    }
                }
                else {
                    filePath = lstFile.LstItemPathToFilePath(rightPath).ToLower();
                }


                var any = pvf.FileAny(filePath);
                if (!any)
                {
                    if (lstPath == "etc/globaltutorialinfo/characterlist.lst")
                    {
                        filePath = System.IO.Path.Combine("etc/globaltutorialinfo", rightPath).Replace("\\", "/");
                    }
                }
            }
            return pvf.FileAny(filePath);
        }

        /// <summary>
        /// 转换默认职业
        /// </summary>
        /// <param name="job"></param>
        /// <param name="jobType"></param>
        /// <returns></returns>
        public static bool JobDefaultStringConvertEnum(string job, out JobType? jobType)
        {
            jobType = null;
            if (job == null) return false;
            switch (job)
            {
                case "[swordman]": jobType = JobType.鬼剑士; break;
                case "[fighter]": jobType = JobType.女格斗家; break;
                case "[gunner]": jobType = JobType.男神枪手; break;
                case "[mage]": jobType = JobType.女魔法师; break;
                case "[priest]": jobType = JobType.男圣职者; break;
                case "[at gunner]": jobType = JobType.女神枪手; break;
                case "[thief]": jobType = JobType.暗夜使者; break;
                case "[at fighter]": jobType = JobType.男格斗家; break;
                case "[at mage]": jobType = JobType.男魔法师; break;
                case "[demonic swordman]": jobType = JobType.黑暗武士; break;
                case "[creator mage]": jobType = JobType.缔造者; break;
                case "[at swordman]": jobType = JobType.女鬼剑士; break;
                case "[knight]": jobType = JobType.守护者; break;
                case "[demonic lancer]": jobType = JobType.魔枪士; break;
                case "[at priest]": jobType = JobType.女圣职者; break;
                case "[gun blader]": jobType = JobType.枪剑士; break;
                case "[all]": jobType = JobType.通用; break;
            }
            return jobType != null;
        }

        private static Dictionary<string, string> _avatar_select_abilityCommandTypeHasSet;

        public static Dictionary<string, string> avatar_select_abilityCommandTypeDic
        {
            get
            {
                if (_avatar_select_abilityCommandTypeHasSet == null)
                {
                    _avatar_select_abilityCommandTypeHasSet = new();
                    _avatar_select_abilityCommandTypeHasSet.Add("[ACTIVESTATUS_TOLERANCE_ALL]", " 所有异常状态抗性");
                    _avatar_select_abilityCommandTypeHasSet.Add("[ACTIVESTATUS_TOLERANCE_STUCK]", " 回避率");
                    _avatar_select_abilityCommandTypeHasSet.Add("[ATTACK_SPEED]", " 攻击速度");
                    _avatar_select_abilityCommandTypeHasSet.Add("[CAST_SPEED]", " 施放速度");
                    _avatar_select_abilityCommandTypeHasSet.Add("[ELEMENT_TOLERANCE_DARK]", " 暗属性抗性");
                    _avatar_select_abilityCommandTypeHasSet.Add("[ELEMENT_TOLERANCE_FIRE]", " 火属性抗性");
                    _avatar_select_abilityCommandTypeHasSet.Add("[ELEMENT_TOLERANCE_LIGHT]", " 光属性抗性");
                    _avatar_select_abilityCommandTypeHasSet.Add("[ELEMENT_TOLERANCE_WATER]", " 冰属性抗性");
                    _avatar_select_abilityCommandTypeHasSet.Add("[EQUIPMENT_MAGICAL_DEFENSE]", " 魔法防御力");
                    _avatar_select_abilityCommandTypeHasSet.Add("[EQUIPMENT_PHYSICAL_DEFENSE]", " 物理防御力");
                    _avatar_select_abilityCommandTypeHasSet.Add("[HIT_RECOVERY]", " 硬直");
                    _avatar_select_abilityCommandTypeHasSet.Add("[HP MAX]", " HP最大值");
                    _avatar_select_abilityCommandTypeHasSet.Add("[HP_REGENRATE]", " 每分钟恢复HP");
                    _avatar_select_abilityCommandTypeHasSet.Add("[INVENTORY_MAX_WEIGHT]", " 最大负重");
                    _avatar_select_abilityCommandTypeHasSet.Add("[JUMP_POWER]", " 跳跃力");
                    _avatar_select_abilityCommandTypeHasSet.Add("[MAGICAL ABSOLUTE DEFENSE]", " 魔法伤害追加减少");
                    _avatar_select_abilityCommandTypeHasSet.Add("[MAGICAL_ATTACK]", " 智力");
                    _avatar_select_abilityCommandTypeHasSet.Add("[MAGICAL_DEFENSE]", " 精神");
                    _avatar_select_abilityCommandTypeHasSet.Add("[MOVE_SPEED]", " 移动速度");
                    _avatar_select_abilityCommandTypeHasSet.Add("[MP MAX]", " MP最大值");
                    _avatar_select_abilityCommandTypeHasSet.Add("[MP_REGENRATE]", " 每分钟恢复MP");
                    _avatar_select_abilityCommandTypeHasSet.Add("[PHYSICAL ABSOLUTE DEFENSE]", " 物理伤害追加减少");
                    _avatar_select_abilityCommandTypeHasSet.Add("[PHYSICAL_ATTACK]", " 力量");
                    _avatar_select_abilityCommandTypeHasSet.Add("[PHYSICAL_DEFENSE]", " 体力");
                    _avatar_select_abilityCommandTypeHasSet.Add("[STUCK ON ATTACK]", " 命中率");
                    _avatar_select_abilityCommandTypeHasSet.Add("[SKILL_LEVEL]", " 技能等级提升");
                }
                return _avatar_select_abilityCommandTypeHasSet;
            }
        }

        /// <summary>
        /// 转换 Stackable
        /// </summary>
        /// <param name="cmd"></param>
        /// <param name="num"></param>
        /// <param name="type"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ScriptContentToStackableType(string cmd, int num, out StackableType? type, out string? err)
        {
            err = null;
            type = null;
            switch (cmd)
            {
                case "[material expert job]":
                    switch (num)
                    {
                        case 0: type = StackableType.材料_炼金控偶_0; return true;
                        case 1: type = StackableType.材料_附魔卡片_1; return true;
                    }
                    break;

                case "[material]":
                    switch (num)
                    {
                        case 0: type = StackableType.材料_无特殊_0; return true;
                        case 1: type = StackableType.材料_无特殊_1; return true;
                        case 2: type = StackableType.材料_无特殊_2; return true;
                        case 3: type = StackableType.材料_无特殊_3; return true;
                        case 4: type = StackableType.材料_无特殊_4; return true;
                        case 5: type = StackableType.材料_无特殊_5; return true;
                        case 7: type = StackableType.材料_无特殊_7; return true;
                        case 8: type = StackableType.材料_无特殊_8; return true;
                        case 10: type = StackableType.材料_无特殊_10; return true;
                        case 11: type = StackableType.材料_无特殊_11; return true;
                    }
                    break;

                case "[stackable legacy]":
                    switch (num)
                    {
                        case 0: type = StackableType.材料_自动售卖机使用券_0; return true;
                        case 1: type = StackableType.材料_自动售卖机使用券_1; return true;
                    }
                    break;

                case "[avatar emblem]":
                    switch (num)
                    {
                        case 0: type = StackableType.徽章_镶嵌使用_0; return true;
                    }
                    break;

                case "[quest]":
                    switch (num)
                    {
                        case 0: type = StackableType.任务品_都是任务品无特殊作用_0; return true;
                        case 2: type = StackableType.任务品_都是任务品无特殊作用_2; return true;
                        case 3: type = StackableType.任务品_都是任务品无特殊作用_3; return true;
                        case 5: type = StackableType.任务品_都是任务品无特殊作用_5; return true;
                    }
                    break;

                case "[recipe]":
                    switch (num)
                    {
                        case 0: type = StackableType.设计图_杂七杂八_0; return true;
                        case 1: type = StackableType.设计图_装备类_1; return true;
                        case 2: type = StackableType.设计图_药剂类_2; return true;
                        case 5: type = StackableType.设计图_装备类_5; return true;
                    }
                    break;

                case "[booster random]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_随机盒子_0; return true;
                    }
                    break;

                case "[booster selection]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_可选盒子_0; return true;
                    }
                    break;

                case "[booster]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_礼包_0; return true;
                        case 1: type = StackableType.消耗品_礼包_1; return true;
                    }
                    break;

                case "[cera booster]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_点券盒子_0; return true;
                        case 1: type = StackableType.消耗品_点券盒子_1; return true;
                    }
                    break;

                case "[cera package]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_点卷礼包_0; return true;
                    }
                    break;

                case "[contract]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_契约包_0; return true;
                    }
                    break;

                case "[creature expitem]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_宠物经验道具_0; return true;
                    }
                    break;

                case "[creature]":
                    switch (num)
                    {
                        case 1: type = StackableType.消耗品_宠物盒子_1; return true;
                    }
                    break;

                case "[disguise]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_cosplay道具_0; return true;
                    }
                    break;

                case "[dye]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_时装染色剂_0; return true;
                    }
                    break;

                case "[enchant waste]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_附魔宝珠_0; return true;
                    }
                    break;

                case "[etc]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_其他_0; return true;
                        case 1: type = StackableType.消耗品_其他_1; return true;
                        case 8: type = StackableType.消耗品_其他_8; return true;
                    }
                    break;

                case "[expert town potion]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_疲劳药_0; return true;
                    }
                    break;

                case "[feed]":
                    switch (num)
                    {
                        case 1: type = StackableType.消耗品_宠物饲料_1; return true;
                    }
                    break;

                case "[global effect]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_全局效果_0; return true;
                    }
                    break;

                case "[legacy]":
                    switch (num)
                    {
                        case 1: type = StackableType.消耗品_罐子_1; return true;
                        case 5: type = StackableType.消耗品_罐子_5; return true;
                        case 7: type = StackableType.消耗品_罐子_7; return true;
                        case 10: type = StackableType.消耗品_罐子_10; return true;
                        case 11: type = StackableType.消耗品_罐子_11; return true;
                        case 12: type = StackableType.消耗品_罐子_12; return true;
                        case 13: type = StackableType.消耗品_罐子_13; return true;
                        case 14: type = StackableType.消耗品_罐子_14; return true;
                        case 15: type = StackableType.消耗品_罐子_15; return true;
                        case 16: type = StackableType.消耗品_罐子_16; return true;
                        case 17: type = StackableType.消耗品_罐子_17; return true;
                        case 18: type = StackableType.消耗品_罐子_18; return true;
                        case 19: type = StackableType.消耗品_罐子_19; return true;
                        case 20: type = StackableType.消耗品_罐子_20; return true;
                        case 21: type = StackableType.消耗品_罐子_21; return true;
                        case 24: type = StackableType.消耗品_罐子_24; return true;
                    }
                    break;

                case "[multi upgradable legacy bonus cera]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_点券魔锤魔盒_0; return true;
                    }
                    break;

                case "[multi upgradable legacy]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_魔锤魔盒_0; return true;
                    }
                    break;

                case "[only effect]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_城镇烟花_0; return true;
                    }
                    break;

                case "[quest receive]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_使用后可接受任务_0; return true;
                    }
                    break;

                case "[set]":
                    switch (num)
                    {
                        case 1: type = StackableType.消耗品_布置地雷_1; return true;
                        case 3: type = StackableType.消耗品_布置投掷品_3; return true;
                    }
                    break;

                case "[teleport potion]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_瞬间移动药剂_0; return true;
                    }
                    break;

                case "[throw]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_投掷品_0; return true;
                        case 1: type = StackableType.消耗品_投掷品_1; return true;
                        case 2: type = StackableType.消耗品_投掷品_2; return true;
                        case 3: type = StackableType.消耗品_投掷品_3; return true;
                    }
                    break;

                case "[town and dungeon]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_分解机_强化器等_0; return true;
                    }
                    break;

                case "[unlimited etc]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_洗点水_0; return true;
                    }
                    break;

                case "[unlimited town and dungeon]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_副职业提取器_0; return true;
                    }
                    break;

                case "[unlimited waste]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_不会消耗的道具_0; return true;
                        case 1: type = StackableType.消耗品_不会消耗的道具_1; return true;
                    }
                    break;

                case "[upgradable legacy]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_罐子_0; return true;
                        case 1: type = StackableType.消耗品_NPC罐子_1; return true;
                    }
                    break;

                case "[upgrade limit cube]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_升级装备用的_0; return true;
                    }
                    break;

                case "[usable cera package]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_可选属性的时装礼包_0; return true;
                    }
                    break;

                case "[waste]":
                    switch (num)
                    {
                        case 0: type = StackableType.消耗品_药剂等_0; return true;
                        case 1: type = StackableType.消耗品_药剂等_1; return true;
                        case 3: type = StackableType.消耗品_药剂等_3; return true;
                        case 4: type = StackableType.消耗品_药剂等_4; return true;
                        case 5: type = StackableType.消耗品_药剂等_5; return true;
                        case 6: type = StackableType.消耗品_药剂等_6; return true;
                        case 10: type = StackableType.消耗品_药剂等_10; return true;
                    }
                    break;
            }
            err = $"{cmd}\t{num} 未能识别";
            return false;
        }

        public static bool StrConvertEquipmentType(string str, out EquipmentType? re)
        {
            re = null;
            //判断 Type2 并返回 EquipmentType case 为注释 返回内容为对应的枚举
            switch (str)
            {
                case "[title name]":
                    re = EquipmentType.称号; break;
                case "[weapon]":
                    re = EquipmentType.武器; break;
                case "[coat]":
                    re = EquipmentType.上衣; break;
                case "[pants]":
                    re = EquipmentType.下衣; break;
                case "[waist]":

                    re = EquipmentType.腰带; break;
                case "[shoulder]":
                    re = EquipmentType.护肩; break;
                case "[shoes]":
                    re = EquipmentType.鞋; break;
                case "[amulet]":
                    re = EquipmentType.项链; break;
                case "[wrist]":
                    re = EquipmentType.手镯; break;
                case "[ring]":
                    re = EquipmentType.戒指; break;
                case "[support]":
                    re = EquipmentType.辅助装备; break;
                case "[magic stone]":
                    re = EquipmentType.魔法石; break;
                case "[creature]":
                    //这里不必详细转换 如有特殊需求再说
                    //int subTypeStrId = pvf.Strtable.GetStringTableId("[sub type]");
                    //if (FindSectionIndex(subTypeStrId, out var subTypeIndex) && subTypeIndex + 5 < this.DataLen)
                    //{
                    //    if (BitConverter.ToInt32(Data, subTypeIndex + 5) == 1)
                    //    {
                    //        re = EquipmentType.宠物蛋; break;
                    //    }
                    //    else
                    //    {
                    //        re = EquipmentType.宠物; break;
                    //    }
                    //}
                    //else
                    //{
                    //    re = EquipmentType.宠物; break;
                    //}
                    re = EquipmentType.宠物; break;
                case "[artifact red]":
                    re = EquipmentType.宠物装备_红; break;
                case "[artifact blue]":
                    re = EquipmentType.宠物装备_蓝; break;
                case "[artifact green]":
                    re = EquipmentType.宠物装备_绿; break;
                case "[aurora avatar]":
                    re = EquipmentType.光环装扮; break;
                case "[skin avatar]":
                    re = EquipmentType.皮肤装扮; break;

                case "[waist avatar]":
                    re = EquipmentType.腰部装扮; break;
                case "[hat avatar]":
                    re = EquipmentType.帽子装扮; break;
                case "[coat avatar]":
                    re = EquipmentType.上衣装扮; break;
                case "[face avatar]":
                    re = EquipmentType.脸部装扮; break;
                case "[hair avatar]":
                    re = EquipmentType.头部装扮; break;
                case "[breast avatar]":
                    re = EquipmentType.胸部装扮; break;
                case "[pants avatar]":
                    re = EquipmentType.下装装扮; break;
                case "[shoes avatar]":
                    re = EquipmentType.鞋装扮; break;
            }

            return re != null;
        }

        public static MonsterCategoryType? StrConvertMonsterCategoryEnum(string str)
        {
            if (str == null) return null;

            switch (str)
            {
                case "[human]": return MonsterCategoryType.人型; //人型
                case "[beast]": return MonsterCategoryType.野兽;//野兽
                case "[plant]": return MonsterCategoryType.植物; //植物
                case "[insect]": return MonsterCategoryType.昆虫; //昆虫
                case "[machine]": return MonsterCategoryType.机械; //机械
                case "[hybrid]": return MonsterCategoryType.组合体; //组合体
                case "[undead]": return MonsterCategoryType.不死族; //不死族
                case "[devil]": return MonsterCategoryType.恶魔; //恶魔
                case "[spirit]": return MonsterCategoryType.精灵; //精灵
                case "[dragon]": return MonsterCategoryType.龙族; //龙族
                case "[angel]": return MonsterCategoryType.天使; //天使
            }
            return null;
        }
    }
}