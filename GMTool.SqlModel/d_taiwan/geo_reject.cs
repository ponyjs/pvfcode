using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("geo_reject")]
    public partial class geo_reject
    {
        public geo_reject()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public string rej_ip { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string rej_c_code { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int rej_ip_count { get; set; }

        /// <summary>
        /// Desc:
        /// Default:CURRENT_TIMESTAMP
        /// Nullable:False
        /// </summary>
        public DateTime rej_last_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:N
        /// Nullable:False
        /// </summary>
        public string rej_chk { get; set; }

        /// <summary>
        /// Desc:
        /// Default:w
        /// Nullable:False
        /// </summary>
        public string rej_src { get; set; }
    }
}