using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel.Enums
{
    /// <summary>
    /// 特效
    /// </summary>
    [Obfuscation(Exclude = true, ApplyToMembers = true, StripAfterObfuscation = true)]
    public enum Effect_Item
    {
        /// <summary>
        /// 无特效
        /// </summary>
        NONE,
        /// <summary>
        /// 
        /// </summary>
        DODGE,
        /// <summary>
        /// 线性减淡
        /// </summary>
        LINEARDODGE,
        /// <summary>
        /// 模糊？
        /// </summary>
        DARK,
        /// <summary>
        /// 
        /// </summary>
        XOR,
        /// <summary>
        /// 
        /// </summary>
        MONOCHROME,
        /// <summary>
        /// 
        /// </summary>
        SPACEDISTORT
    }
}