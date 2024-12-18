using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfUtility.Extension.Base.Models.Enums
{
    /// <summary>
    /// 交易限制
    /// </summary>
    public enum ItemAttachTypeEx
    {
        [Display(Name = "不限制")]
        free,
        [Display(Name = "封装")]
        sealing,
        [Display(Name = "不可交易")]
        trade,
        [Display(Name = "帐号绑定")]
        account,
        [Display(Name = "无法交易、删除")]
        trade_delete,
        [Display(Name = "封装且不可交易")]
        sealing_trade
    }
}
