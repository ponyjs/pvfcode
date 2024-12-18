using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("charac_view")]
    public partial class charac_view
    {
        public charac_view()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int m_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] info { get; set; }

        /// <summary>
        /// Desc:
        /// Default:18
        /// Nullable:False
        /// </summary>
        public byte slot_effect_count { get; set; }

        /// <summary>
        /// Desc:
        /// Default:18
        /// Nullable:False
        /// </summary>
        public byte charac_slot_limit { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string hash_key { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte charac_count { get; set; }
    }
}