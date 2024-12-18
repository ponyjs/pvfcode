using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_2nd
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("dblab_avatar_socket")]
    public partial class dblab_avatar_socket
    {
        public dblab_avatar_socket()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int it_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public string jewel_socket { get; set; }
    }
}