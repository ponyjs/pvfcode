using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Pvf.Enums
{
    /// <summary>
    /// 装备类型名称 枚举
    /// </summary>
    public enum ItemGroupName
    {
        #region 圣职者

        /// <summary>
        /// axe
        /// </summary>
        战斧,

        /// <summary>
        /// totem
        /// </summary>
        图腾,

        /// <summary>
        /// rosary
        /// </summary>
        念珠,

        /// <summary>
        /// scythe
        /// </summary>
        镰刀,

        /// <summary>
        /// cross
        /// </summary>
        十字架,

        #endregion 圣职者

        #region 神枪手

        /// <summary>
        /// revolver
        /// </summary>
        左轮枪,

        /// <summary>
        /// automatic
        /// </summary>
        自动手枪,

        /// <summary>
        /// hcannon
        /// </summary>
        手炮,

        /// <summary>
        /// bowgun
        /// </summary>
        手弩,

        /// <summary>
        /// musket
        /// </summary>
        步枪,

        #endregion 神枪手

        #region 魔法师

        /// <summary>
        /// broom
        /// </summary>
        扫把,

        /// <summary>
        /// rod
        /// </summary>
        魔杖,

        /// <summary>
        /// spear
        /// </summary>
        矛,

        /// <summary>
        /// pole
        /// </summary>
        棍棒,

        /// <summary>
        /// staff
        /// </summary>
        法杖,

        #endregion 魔法师

        #region 鬼剑士

        /// <summary>
        /// katana
        /// </summary>
        太刀,

        /// <summary>
        /// lswd
        /// </summary>
        巨剑,

        /// <summary>
        /// beamswd
        /// </summary>
        光剑,

        /// <summary>
        /// club
        /// </summary>
        钝器,

        /// <summary>
        /// ssword
        /// </summary>
        短剑,

        #endregion 鬼剑士

        #region 格斗家

        /// <summary>
        /// claw
        /// </summary>
        爪,

        /// <summary>
        /// knuckle
        /// </summary>
        手套,

        /// <summary>
        /// bglove
        /// </summary>
        拳套,

        /// <summary>
        /// tonfa
        /// </summary>
        东方棍,

        /// <summary>
        /// gauntlet
        /// </summary>
        臂铠,

        #endregion 格斗家

        #region 暗夜使者

        /// <summary>
        /// twinswd
        /// </summary>
        双剑,

        /// <summary>
        /// wand
        /// </summary>
        手杖,

        /// <summary>
        /// dagger
        /// </summary>
        匕首,

        #endregion 暗夜使者

        #region 防具重甲

        /// <summary>
        /// ha waist
        /// </summary>
        重甲_腰带,

        /// <summary>
        /// ha shoes
        /// </summary>
        重甲_鞋子,

        /// <summary>
        /// ha pants
        /// </summary>
        重甲_下装,

        /// <summary>
        /// ha coat
        /// </summary>
        重甲_上衣,

        /// <summary>
        /// ha shoulder
        /// </summary>
        重甲_护肩,

        #endregion 防具重甲

        #region 防具轻甲

        /// <summary>
        /// la waist
        /// </summary>
        轻甲_腰带,

        /// <summary>
        /// la shoes
        /// </summary>
        轻甲_鞋子,

        /// <summary>
        /// la pants
        /// </summary>
        轻甲_下装,

        /// <summary>
        /// la coat
        /// </summary>
        轻甲_上衣,

        /// <summary>
        /// la shoulder
        /// </summary>
        轻甲_护肩,

        #endregion 防具轻甲

        #region 防具皮甲

        /// <summary>
        /// lt waist
        /// </summary>
        皮甲_腰带,

        /// <summary>
        /// lt shoes
        /// </summary>
        皮甲_鞋子,

        /// <summary>
        /// lt pants
        /// </summary>
        皮甲_下装,

        /// <summary>
        /// lt coat
        /// </summary>
        皮甲_上衣,

        /// <summary>
        /// lt shoulder
        /// </summary>
        皮甲_护肩,

        #endregion 防具皮甲

        #region 防具布甲

        /// <summary>
        /// cl waist
        /// </summary>
        布甲_腰带,

        /// <summary>
        /// cl shoes
        /// </summary>
        布甲_鞋子,

        /// <summary>
        /// cl pants
        /// </summary>
        布甲_下装,

        /// <summary>
        /// cl coat
        /// </summary>
        布甲_上衣,

        /// <summary>
        /// cl shoulder
        /// </summary>
        布甲_护肩,

        #endregion 防具布甲

        #region 防具板甲

        /// <summary>
        /// mt waist
        /// </summary>
        板甲_腰带,

        /// <summary>
        /// mt shoes
        /// </summary>
        板甲_鞋子,

        /// <summary>
        /// mt pants
        /// </summary>
        板甲_下装,

        /// <summary>
        /// mt coat
        /// </summary>
        板甲_上衣,

        /// <summary>
        /// mt shoulder
        /// </summary>
        板甲_护肩,

        #endregion 防具板甲

        #region 首饰

        /// <summary>
        /// amulet
        /// </summary>
        项链,

        /// <summary>
        /// wrist
        /// </summary>
        手镯,

        /// <summary>
        /// ring
        /// </summary>
        戒指,

        #endregion 首饰

        #region 扩展装备

        /// <summary>
        /// magic stone
        /// </summary>
        魔法石,

        /// <summary>
        /// support
        /// </summary>
        辅助装备,

        #endregion 扩展装备

        #region 道具

        /// <summary>
        /// plant stuff
        /// </summary>
        植物,

        /// <summary>
        /// element stuff
        /// </summary>
        元素,

        /// <summary>
        /// potion
        /// </summary>
        药剂,

        /// <summary>
        /// food
        /// </summary>
        食物,

        /// <summary>
        /// food etc
        /// </summary>
        食物ETC,

        /// <summary>
        /// mineral stuff
        /// </summary>
        矿物,

        /// <summary>
        /// cube stuff
        /// </summary>
        晶体,

        /// <summary>
        /// animal stuff
        /// </summary>
        动物,

        /// <summary>
        /// stuff etc
        /// </summary>
        材料,

        /// <summary>
        /// cloth stuff
        /// </summary>
        布料,

        #endregion 道具
    }
}