using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("event_goldcard_info")]
    public partial class event_goldcard_info
    {
        public event_goldcard_info()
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
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short coupon { get; set; }
    }
}