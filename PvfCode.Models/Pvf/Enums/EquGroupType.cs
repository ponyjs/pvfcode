using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Pvf.Enums
{
    /// <summary>
    /// 套装文件类型
    /// </summary>
    public enum EquGroupType
    {
        /// <summary>
        /// 非套装
        /// </summary>
        None = 0,

        /// <summary>
        /// 套装主文件
        /// </summary>
        Root,

        /// <summary>
        /// 套装子文件
        /// </summary>
        Children,
        /// <summary>
        /// 异界 时装 都是这种形态
        /// </summary>
        Link,
        /// <summary>
        /// 是套装 属性文件 拥有属性[piece set ability] 则是
        /// </summary>
        GroupPart,
        /// <summary>
        /// 和异界套差不多 但没有附属文件
        /// </summary>
        GroupPart2,
        Error
    }
}