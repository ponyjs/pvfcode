using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_guild
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("guild_stat")]
    public partial class guild_stat
    {
        public guild_stat()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public DateTime occ_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public byte lev { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public byte server_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int create_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int acc_create_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int member_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int acc_member_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public float? avg_lev { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public float? avg_master_lev { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int expire_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int new_account_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int new_member_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int acc_account_no { get; set; }
    }
}