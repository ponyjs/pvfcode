using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Pvf.Enums
{
    /// <summary>
    /// 怪物类别
    /// </summary>
    public enum MonsterCategoryType
    {
        None = -1,

        /// <summary>
        /// [human]	人型	imgEum:0
        /// </summary>
        人型,

        /// <summary>
        /// [beast]	野兽	imgEum:1
        /// </summary>
        野兽,

        /// <summary>
        /// [plant]	植物	imgEum:2
        /// </summary>
        植物,

        /// <summary>
        /// [insect]	昆虫	imgEum:3
        /// </summary>
        昆虫,

        /// <summary>
        /// [machine]	机械	imgEum:4
        /// </summary>
        机械,

        /// <summary>
        /// [hybrid]	组合体	imgEum:5
        /// </summary>
        组合体,

        /// <summary>
        /// [undead]	不死族	imgEum:6
        /// </summary>
        不死族,

        /// <summary>
        /// [devil]	恶魔	imgEum:7
        /// </summary>
        恶魔,

        /// <summary>
        /// [spirit]	精灵	imgEum:8
        /// </summary>
        精灵,

        /// <summary>
        /// [dragon]	龙族	imgEum:9
        /// </summary>
        龙族,

        /// <summary>
        /// [angel]	天使	imgEum:14
        /// </summary>
        天使,
    }
}