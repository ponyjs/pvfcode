using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PvfCode.Models.Pvf.ScriptEnums
{
    /// <summary>
    /// 编号对应 sprite_interface_quest.NPK 中的 quest_tag.img
    /// </summary>
    public enum QuestType
    {
        /// <summary>
        /// 主线
        /// </summary>
        Epic = 0,

        /// <summary>
        /// 普通
        /// </summary>
        Common_unique,

        /// <summary>
        /// 重复
        /// </summary>
        Normaly_repeat,

        /// <summary>
        /// 修炼
        /// </summary>
        Training,

        /// <summary>
        /// 角色转职
        /// </summary>
        Charac_ConvertJob,

        /// <summary>
        /// 角色觉醒
        /// </summary>
        Charac_Awakening = 7,

        /// <summary>
        /// 进化
        /// </summary>
        Evolution,

        /// <summary>
        /// 活动
        /// </summary>
        Activities,

        /// <summary>
        /// 副职业
        /// </summary>
        SecondaryOccupation,

        /// <summary>
        /// 每日
        /// </summary>
        Daily,

        /// <summary>
        /// 成就
        /// </summary>
        Achievement,

        /// <summary>
        /// 限时任务
        /// </summary>
        Schedule,

        /// <summary>
        /// 紧急
        /// </summary>
        Urgent = 14,
    }
}