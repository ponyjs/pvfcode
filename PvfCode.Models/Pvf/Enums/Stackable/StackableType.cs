using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Pvf.Enums.Stackable
{
    public enum StackableType
    {   /// <summary>
        /// [material expert job] Value：0
        /// </summary>
        材料_炼金控偶_0,

        /// <summary>
        /// [material expert job] Value：1
        /// </summary>
        材料_附魔卡片_1,

        /// <summary>
        /// [material] Value：0
        /// </summary>
        材料_无特殊_0,

        /// <summary>
        /// [material] Value：1
        /// </summary>
        材料_无特殊_1,

        /// <summary>
        /// [material] Value：2
        /// </summary>
        材料_无特殊_2,

        /// <summary>
        /// [material] Value：3
        /// </summary>
        材料_无特殊_3,

        /// <summary>
        /// [material] Value：4
        /// </summary>
        材料_无特殊_4,

        /// <summary>
        /// [material] Value：5
        /// </summary>
        材料_无特殊_5,

        /// <summary>
        /// [material] Value：7
        /// </summary>
        材料_无特殊_7,

        /// <summary>
        /// [material] Value：8
        /// </summary>
        材料_无特殊_8,

        /// <summary>
        /// [material] Value：10
        /// </summary>
        材料_无特殊_10,

        /// <summary>
        /// [material] Value：11
        /// </summary>
        材料_无特殊_11,

        /// <summary>
        /// [stackable legacy] Value：0
        /// </summary>
        材料_自动售卖机使用券_0,

        /// <summary>
        /// [stackable legacy] Value：1
        /// </summary>
        材料_自动售卖机使用券_1,

        /// <summary>
        /// [avatar emblem] Value：0
        /// </summary>
        徽章_镶嵌使用_0,

        /// <summary>
        /// [quest] Value：0
        /// </summary>
        任务品_都是任务品无特殊作用_0,

        /// <summary>
        /// [quest] Value：2
        /// </summary>
        任务品_都是任务品无特殊作用_2,

        /// <summary>
        /// [quest] Value：3
        /// </summary>
        任务品_都是任务品无特殊作用_3,

        /// <summary>
        /// [quest] Value：5
        /// </summary>
        任务品_都是任务品无特殊作用_5,

        /// <summary>
        /// [recipe] Value：0
        /// </summary>
        设计图_杂七杂八_0,

        /// <summary>
        /// [recipe] Value：1
        /// </summary>
        设计图_装备类_1,

        /// <summary>
        /// [recipe] Value：2
        /// </summary>
        设计图_药剂类_2,

        /// <summary>
        /// [recipe] Value：5
        /// </summary>
        设计图_装备类_5,

        /// <summary>
        /// [booster random] Value：0
        /// </summary>
        消耗品_随机盒子_0,

        /// <summary>
        /// [booster selection] Value：0
        /// </summary>
        消耗品_可选盒子_0,

        /// <summary>
        /// [booster] Value：0
        /// </summary>
        消耗品_礼包_0,

        /// <summary>
        /// [booster] Value：1
        /// </summary>
        消耗品_礼包_1,

        /// <summary>
        /// [cera booster] Value：0
        /// </summary>
        消耗品_点券盒子_0,

        /// <summary>
        /// [cera booster] Value：1
        /// </summary>
        消耗品_点券盒子_1,

        /// <summary>
        /// [cera package] Value：0
        /// </summary>
        消耗品_点卷礼包_0,

        /// <summary>
        /// [contract] Value：0
        /// </summary>
        消耗品_契约包_0,

        /// <summary>
        /// [creature expitem] Value：0
        /// </summary>
        消耗品_宠物经验道具_0,

        /// <summary>
        /// [creature] Value：1
        /// </summary>
        消耗品_宠物盒子_1,

        /// <summary>
        /// [disguise] Value：0
        /// </summary>
        消耗品_cosplay道具_0,

        /// <summary>
        /// [dye] Value：0
        /// </summary>
        消耗品_时装染色剂_0,

        /// <summary>
        /// [enchant waste] Value：0
        /// </summary>
        消耗品_附魔宝珠_0,

        /// <summary>
        /// [etc] Value：0
        /// </summary>
        消耗品_其他_0,

        /// <summary>
        /// [etc] Value：1
        /// </summary>
        消耗品_其他_1,

        /// <summary>
        /// [etc] Value：8
        /// </summary>
        消耗品_其他_8,

        /// <summary>
        /// [expert town potion] Value：0
        /// </summary>
        消耗品_疲劳药_0,

        /// <summary>
        /// [feed] Value：1
        /// </summary>
        消耗品_宠物饲料_1,

        /// <summary>
        /// [global effect] Value：0
        /// </summary>
        消耗品_全局效果_0,

        /// <summary>
        /// [legacy] Value：1
        /// </summary>
        消耗品_罐子_1,

        /// <summary>
        /// [legacy] Value：5
        /// </summary>
        消耗品_罐子_5,

        /// <summary>
        /// [legacy] Value：7
        /// </summary>
        消耗品_罐子_7,

        /// <summary>
        /// [legacy] Value：10
        /// </summary>
        消耗品_罐子_10,

        /// <summary>
        /// [legacy] Value：11
        /// </summary>
        消耗品_罐子_11,

        /// <summary>
        /// [legacy] Value：12
        /// </summary>
        消耗品_罐子_12,

        /// <summary>
        /// [legacy] Value：13
        /// </summary>
        消耗品_罐子_13,

        /// <summary>
        /// [legacy] Value：14
        /// </summary>
        消耗品_罐子_14,

        /// <summary>
        /// [legacy] Value：15
        /// </summary>
        消耗品_罐子_15,

        /// <summary>
        /// [legacy] Value：16
        /// </summary>
        消耗品_罐子_16,

        /// <summary>
        /// [legacy] Value：17
        /// </summary>
        消耗品_罐子_17,

        /// <summary>
        /// [legacy] Value：18
        /// </summary>
        消耗品_罐子_18,

        /// <summary>
        /// [legacy] Value：19
        /// </summary>
        消耗品_罐子_19,

        /// <summary>
        /// [legacy] Value：20
        /// </summary>
        消耗品_罐子_20,

        /// <summary>
        /// [legacy] Value：21
        /// </summary>
        消耗品_罐子_21,

        /// <summary>
        /// [legacy] Value：24
        /// </summary>
        消耗品_罐子_24,

        /// <summary>
        /// [multi upgradable legacy bonus cera] Value：0
        /// </summary>
        消耗品_点券魔锤魔盒_0,

        /// <summary>
        /// [multi upgradable legacy] Value：0
        /// </summary>
        消耗品_魔锤魔盒_0,

        /// <summary>
        /// [only effect] Value：0
        /// </summary>
        消耗品_城镇烟花_0,

        /// <summary>
        /// [quest receive] Value：0
        /// </summary>
        消耗品_使用后可接受任务_0,

        /// <summary>
        /// [set] Value：1
        /// </summary>
        消耗品_布置地雷_1,

        /// <summary>
        /// [set] Value：3
        /// </summary>
        消耗品_布置投掷品_3,

        /// <summary>
        /// [teleport potion] Value：0
        /// </summary>
        消耗品_瞬间移动药剂_0,

        /// <summary>
        /// [throw] Value：0
        /// </summary>
        消耗品_投掷品_0,

        /// <summary>
        /// [throw] Value：1
        /// </summary>
        消耗品_投掷品_1,

        /// <summary>
        /// [throw] Value：2
        /// </summary>
        消耗品_投掷品_2,

        /// <summary>
        /// [throw] Value：3
        /// </summary>
        消耗品_投掷品_3,

        /// <summary>
        /// [town and dungeon] Value：0
        /// </summary>
        消耗品_分解机_强化器等_0,

        /// <summary>
        /// [unlimited etc] Value：0
        /// </summary>
        消耗品_洗点水_0,

        /// <summary>
        /// [unlimited town and dungeon] Value：0
        /// </summary>
        消耗品_副职业提取器_0,

        /// <summary>
        /// [unlimited waste] Value：0
        /// </summary>
        消耗品_不会消耗的道具_0,

        /// <summary>
        /// [unlimited waste] Value：1
        /// </summary>
        消耗品_不会消耗的道具_1,

        /// <summary>
        /// [upgradable legacy] Value：0
        /// </summary>
        消耗品_罐子_0,

        /// <summary>
        /// [upgradable legacy] Value：1
        /// </summary>
        消耗品_NPC罐子_1,

        /// <summary>
        /// [upgrade limit cube] Value：0
        /// </summary>
        消耗品_升级装备用的_0,

        /// <summary>
        /// [usable cera package] Value：0
        /// </summary>
        消耗品_可选属性的时装礼包_0,

        /// <summary>
        /// [waste] Value：0
        /// </summary>
        消耗品_药剂等_0,

        /// <summary>
        /// [waste] Value：1
        /// </summary>
        消耗品_药剂等_1,

        /// <summary>
        /// [waste] Value：3
        /// </summary>
        消耗品_药剂等_3,

        /// <summary>
        /// [waste] Value：4
        /// </summary>
        消耗品_药剂等_4,

        /// <summary>
        /// [waste] Value：5
        /// </summary>
        消耗品_药剂等_5,

        /// <summary>
        /// [waste] Value：6
        /// </summary>
        消耗品_药剂等_6,

        /// <summary>
        /// [waste] Value：10
        /// </summary>
        消耗品_药剂等_10,
    }
}