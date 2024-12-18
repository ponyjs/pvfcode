using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.independent_drop.Enums
{
    /// <summary>
    /// 掉落类型
    /// </summary>
    public enum DropType
    {
        Default = 0,
        List = 1,

        /// <summary>
        /// 独立掉落列表 由这里控制：etc/independentdrop.lst
        /// </summary>
        DropFile = 2,
    }
}