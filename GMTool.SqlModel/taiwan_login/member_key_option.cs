using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_login
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("member_key_option")]
    public partial class member_key_option
    {
        public member_key_option()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long m_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public byte key_type { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] key_option { get; set; }
    }
}