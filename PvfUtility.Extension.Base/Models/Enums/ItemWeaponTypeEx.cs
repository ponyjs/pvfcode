using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfUtility.Extension.Base.Models.Enums
{
    /// <summary>
    /// 武器类型 
    /// </summary>
    public enum ItemWeaponTypeEx
    {
        [Display(Name = "光剑")]
        beamswd,
        [Display(Name = "钝器")]
        club,
        [Display(Name = "巨剑")]
        lswd,
        [Display(Name = "宽刃巨剑")]
        mswd,
        [Display(Name = "太刀")]
        katana,
        [Display(Name = "长太刀")]
        lkatana,
        [Display(Name = "短骨剑")]
        bswd,
        [Display(Name = "短剑")]
        sswd,
        [Display(Name = "短剑")]
        ssword,
        [Display(Name = "宝石短剑")]
        gemswd,
        [Display(Name = "西洋短剑")]
        lgswd,
        [Display(Name = "拳套")]
        bglove,
        [Display(Name = "爪")]
        claw,
        [Display(Name = "骨爪")]
        boneclaw,
        [Display(Name = "臂铠")]
        gauntlet,
        [Display(Name = "机械臂铠")]
        arm,
        [Display(Name = "指虎")]
        knuckle,
        [Display(Name = "手套")]
        glove,
        [Display(Name = "东方棍")]
        tonfa,
        [Display(Name = "自动手枪")]
        automatic,
        [Display(Name = "手弩")]
        bowgun,
        [Display(Name = "手炮")]
        hcannon,
        [Display(Name = "步枪")]
        musket,
        [Display(Name = "左轮手枪")]
        revolver,
        [Display(Name = "扫把")]
        broom,
        [Display(Name = "棍棒")]
        pole,
        [Display(Name = "魔杖")]
        rod,
        [Display(Name = "矛")]
        spear,
        [Display(Name = "法杖")]
        staff,
        [Display(Name = "战斧")]
        axe,
        [Display(Name = "十字架")]
        cross,
        [Display(Name = "念珠")]
        rosary,
        [Display(Name = "镰刀")]
        scythe,
        [Display(Name = "图腾")]
        totem,
        [Display(Name = "匕首")]
        dagger,
        [Display(Name = "双剑")]
        twinswd,
        [Display(Name = "权杖")]
        wand,
        [Display(Name = "苦无")]
        chakram,
        [Display(Name = "降魔杵")]
        vajra,
    }
}
