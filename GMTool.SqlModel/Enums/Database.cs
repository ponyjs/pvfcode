using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.SqlModel.Enums
{
    /// <summary>
    /// DNFMysql 库
    /// </summary>
    public enum Database
    {
        d_taiwan,
        d_guild,
        gmtool_2021,

        /// <summary>
        /// 点券库
        /// </summary>
        taiwan_billing,

        taiwan_cain,
        taiwan_cain_2nd,

        /// <summary>
        /// 金币寄售
        /// </summary>
        taiwan_cain_auction_cera,

        /// <summary>
        /// 拍卖行
        /// </summary>
        taiwan_cain_auction_gold,

        taiwan_cain_log,
        taiwan_cain_web,
        taiwan_game_event,
        taiwan_login,
        taiwan_login_play,

        /// <summary>
        /// 生产？
        /// </summary>
        taiwan_prod,
    }
}