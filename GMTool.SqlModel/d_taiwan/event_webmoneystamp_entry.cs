using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("event_webmoneystamp_entry")]
    public partial class event_webmoneystamp_entry
    {
        public event_webmoneystamp_entry()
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
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime occ_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short attend_point { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime last_attend_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte return_flag { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte entry_item { get; set; }
    }
}