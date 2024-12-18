using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel.Enums
{
    [Obfuscation(Exclude = true, ApplyToMembers = true, StripAfterObfuscation = true)]
    public enum DAMAGE_TYPE_Item
    {
        NORMAL,
        /// <summary>
        /// 霸体
        /// </summary>
        SUPERARMOR,
        /// <summary>
        /// 无敌？
        /// </summary>
        UNBREAKABLE
    }
}