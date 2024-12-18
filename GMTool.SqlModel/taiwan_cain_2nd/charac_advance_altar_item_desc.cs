using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_2nd
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("charac_advance_altar_item_desc")]
    public partial class charac_advance_altar_item_desc
    {
        public charac_advance_altar_item_desc()
        {
        }

        /// <summary>
        /// Desc:ｺｯｽﾅｸ?ｺﾅﾍ ｾﾆﾀﾌｵ
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int ridable_id { get; set; }

        /// <summary>
        /// Desc:ｾﾆﾀﾌﾅﾛﾅｸﾀﾔ 0:ﾀｯｴﾖ, 1:ｽｺﾅｳ, 2:ﾅｸｿ
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public short item_type { get; set; }

        /// <summary>
        /// Desc:ｾﾆﾀﾌﾅﾛｾﾆﾀﾌｵ
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int item_id { get; set; }

        /// <summary>
        /// Desc:ｾﾆﾀﾌﾅﾛｼｳｸ
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] item_desc { get; set; }
    }
}