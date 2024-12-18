using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_login
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("member_game_option")]
    public partial class member_game_option
    {
        public member_game_option()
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
        public byte[] option_1 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] option_2 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] option_3 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] shortcut_emoticon { get; set; }
    }
}