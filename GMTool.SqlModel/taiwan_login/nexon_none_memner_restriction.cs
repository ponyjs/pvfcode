using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_login
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("nexon_none_memner_restriction")]
    public partial class nexon_none_memner_restriction
    {
        public nexon_none_memner_restriction()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int m_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int charac_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime last_trade_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int total_trade_gold { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short trade_count { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte nexon_user { get; set; }
    }
}