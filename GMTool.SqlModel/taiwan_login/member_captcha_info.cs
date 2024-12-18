using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_login
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("member_captcha_info")]
    public partial class member_captcha_info
    {
        public member_captcha_info()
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
        public int cert_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte fail_count { get; set; }
    }
}