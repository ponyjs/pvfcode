using System;
using System.Linq;
using System.Text;

using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("member_punish_info")]
    public partial class member_punish_info
    {
        public member_punish_info()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int m_id { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string accountname { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int punish_type { get; set; }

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
        public int punish_value { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte apply_flag { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime start_time { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string start_timeStr
        { get { return start_time.ToString("yyyy-MM-dd HH:mm:ss"); } }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime end_time { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string end_timeStr
        { get { return end_time.ToString("yyyy-MM-dd HH:mm:ss"); } }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string admin_id { get; set; }

        private string _reason;

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string reason
        {
            get { return Utools.CodingHelper.Latin1ToGbkNew(_reason); }
            set
            {
                _reason = value;
            }
        }
    }
}