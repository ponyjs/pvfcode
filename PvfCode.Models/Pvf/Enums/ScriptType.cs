using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode
{
    /// <summary>
    /// 数据类型
    /// </summary>
    public enum ScriptType
    {
        Int = 2,
        IntEx,
        Float,
        Section,
        Command,
        String,
        CommandSeparator,
        StringLinkIndex,
        StringLink,
        StringNational,
        StringWithBackTick
    }
}
