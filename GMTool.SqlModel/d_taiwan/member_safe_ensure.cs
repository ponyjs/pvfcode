using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("member_safe_ensure")]
    public partial class member_safe_ensure
    {
        public member_safe_ensure()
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
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime occ_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string mobile_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte service_flag { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte type1_flag { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte type2_flag { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime expire_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string settle_id { get; set; }
    }
}