using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool
{
    public class DnfHelper
    {
        /// <summary>
        /// 取得角色职业详细 例如 剑魂，狂战
        /// </summary>
        /// <param name="Job"></职业 例如 鬼剑士 格斗家>
        /// <param name="GrowType"></职业详细 例如 剑魂 狂战>
        /// <returns></returns>
        public static string GetCharGrowType(int Job, int GrowType)
        {
            string Type;
            switch (Job)
            {
                case 0://鬼剑士
                    switch (GrowType)
                    {
                        case 1:
                            Type = "剑魂";
                            break;

                        case 17:
                            Type = "剑圣";
                            break;

                        case 2:
                            Type = "鬼泣";
                            break;

                        case 18:
                            Type = "弑魂";
                            break;

                        case 3:
                            Type = "狂战士";
                            break;

                        case 19:
                            Type = "狱血魔神";
                            break;

                        case 4:
                            Type = "阿修罗";
                            break;

                        case 20:
                            Type = "大暗黑天";
                            break;

                        default:
                            Type = "鬼剑士";
                            break;
                    }
                    break;

                case 1://女格斗
                    switch (GrowType)
                    {
                        case 1:
                            Type = "气功师";
                            break;

                        case 17:
                            Type = "百花缭乱";
                            break;

                        case 2:
                            Type = "散打";
                            break;

                        case 18:
                            Type = "武神";
                            break;

                        case 3:
                            Type = "街霸";
                            break;

                        case 19:
                            Type = "毒王";
                            break;

                        case 4:
                            Type = "柔道家";
                            break;

                        case 20:
                            Type = "暴风眼";
                            break;

                        default:
                            Type = "格斗家-女";
                            break;
                    }
                    break;

                case 2://男神枪手
                    switch (GrowType)
                    {
                        case 1:
                            Type = "漫游枪手";
                            break;

                        case 17:
                            Type = "枪神";
                            break;

                        case 2:
                            Type = "枪炮师";
                            break;

                        case 18:
                            Type = "狂暴者";
                            break;

                        case 3:
                            Type = "机械师";
                            break;

                        case 19:
                            Type = "机械战神";
                            break;

                        case 4:
                            Type = "弹药专家";
                            break;

                        case 20:
                            Type = "大将军";
                            break;

                        default:
                            Type = "神枪手-男";
                            break;
                    }
                    break;

                case 3://女魔法师
                    switch (GrowType)
                    {
                        case 1:
                            Type = "元素师";
                            break;

                        case 17:
                            Type = "大魔导师";
                            break;

                        case 2:
                            Type = "召唤师";
                            break;

                        case 18:
                            Type = "月之女皇";
                            break;

                        case 3:
                            Type = "战斗法师";
                            break;

                        case 19:
                            Type = "贝亚娜斗神";
                            break;

                        case 4:
                            Type = "魔道学者";
                            break;

                        case 20:
                            Type = "魔术师";
                            break;

                        default:
                            Type = "魔法师-女";
                            break;
                    }
                    break;

                case 4://圣职者
                    switch (GrowType)
                    {
                        case 1:
                            Type = "圣骑士";
                            break;

                        case 17:
                            Type = "天启者";
                            break;

                        case 2:
                            Type = "蓝拳圣使";
                            break;

                        case 18:
                            Type = "神之手";
                            break;

                        case 3:
                            Type = "驱魔师";
                            break;

                        case 19:
                            Type = "龙斗士";
                            break;

                        case 4:
                            Type = "复仇者";
                            break;

                        case 20:
                            Type = "末日守护者";
                            break;

                        default:
                            Type = "圣职者-男";
                            break;
                    }
                    break;

                case 5://女神枪手
                    switch (GrowType)
                    {
                        case 1:
                            Type = "漫游枪手";
                            break;

                        case 17:
                            Type = "沾血蔷薇";
                            break;

                        case 2:
                            Type = "枪炮师";
                            break;

                        case 18:
                            Type = "重炮掌控者";
                            break;

                        case 3:
                            Type = "机械师";
                            break;

                        case 19:
                            Type = "机械之心";
                            break;

                        case 4:
                            Type = "弹药专家";
                            break;

                        case 20:
                            Type = "战争女神";
                            break;

                        default:
                            Type = "神枪手-女";
                            break;
                    }
                    break;

                case 6://暗夜使者
                    switch (GrowType)
                    {
                        case 1:
                            Type = "刺客";
                            break;

                        case 17:
                            Type = "银月";
                            break;

                        case 2:
                            Type = "死灵术士";
                            break;

                        case 18:
                            Type = "灵魂收割者";
                            break;

                        default:
                            Type = "暗夜使者";
                            break;
                    }
                    break;

                case 7://男格斗家
                    switch (GrowType)
                    {
                        case 1:
                            Type = "气功师";
                            break;

                        case 17:
                            Type = "狂虎帝";
                            break;

                        case 2:
                            Type = "散打";
                            break;

                        case 18:
                            Type = "武极";
                            break;

                        case 3:
                            Type = "街霸";
                            break;

                        case 19:
                            Type = "千手罗汉";
                            break;

                        case 4:
                            Type = "柔道家";
                            break;

                        case 20:
                            Type = "风林火山";
                            break;

                        default:
                            Type = "格斗家-男";
                            break;
                    }
                    break;

                case 8://男魔法师
                    switch (GrowType)
                    {
                        case 1:
                            Type = "元素爆破师";
                            break;

                        case 17:
                            Type = "魔皇";
                            break;

                        case 2:
                            Type = "冰洁师";
                            break;

                        case 18:
                            Type = "冰冻之心";
                            break;

                        default:
                            Type = "魔法师-男";
                            break;
                    }
                    break;

                case 9://暗黑武士
                    Type = "暗黑武士";
                    break;

                case 10://鼠标妹
                    Type = "缔造者";
                    break;

                default://未知
                    Type = "未知职业";
                    break;
            }
            return Type;
        }
    }
}