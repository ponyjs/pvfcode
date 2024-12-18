using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_auction_crea
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("auction_system_main")]
    public partial class auction_system_main
    {
        public auction_system_main()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int sys_auction_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:True
        /// </summary>
        public DateTime? occ_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:True
        /// </summary>
        public int? regist_interval { get; set; }

        /// <summary>
        /// Desc:
        /// Default:00:00:00
        /// Nullable:True
        /// </summary>
        public DateTime? regist_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00
        /// Nullable:True
        /// </summary>
        public DateTime? start_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00
        /// Nullable:True
        /// </summary>
        public DateTime? end_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:True
        /// </summary>
        public short? expire_interval { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:True
        /// </summary>
        public DateTime? last_auction_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:00:00:00
        /// Nullable:True
        /// </summary>
        public DateTime? expected_regist_time { get; set; }
    }
}