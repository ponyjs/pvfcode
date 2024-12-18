using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_2nd
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("charac_advance_altar")]
    public partial class charac_advance_altar
    {
        public charac_advance_altar()
        {
        }

        /// <summary>
        /// Desc:ﾄｳｸｯﾅﾍｹ?｣
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int charac_no { get; set; }

        /// <summary>
        /// Desc:ｺｯｽﾅｸ?ｺﾅﾍ ｾﾆﾀﾌｵ
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int ridable_id { get; set; }

        /// <summary>
        /// Desc:ｹｫｷ眤ﾔﾀ螻ﾇ(ｻ鄂ﾅﾀﾇ ﾃﾊｴ??ﾃｳｷｳ ｸﾅﾀﾏ ﾃ､ｿ??
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short ticket_free { get; set; }

        /// <summary>
        /// Desc:ｼｼｶ?･ｿ｡ｼｭ ｱｸｸﾅﾇﾑ ﾀｯｷ眤ﾔﾀ螻ﾇ
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short ticket_cera { get; set; }

        /// <summary>
        /// Desc:ｽｺﾅﾗﾀﾌﾁ?ﾅｬｸｮｾ?ｺｸｻ?ｸｷﾎ ｹﾞﾀｺ star (ﾁ?｡ﾇﾏｰ?ｰｨｼﾒ ｾ?ｽ)
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int star_game { get; set; }

        /// <summary>
        /// Desc:ｼｼｶ?･ｿ｡ｼｭ ｱｸｸﾅﾇﾑ ﾀｯｷ?star(ﾁ?｡ﾇﾏｰ?ｰｨｼﾒ ｾ?ｽ)
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int star_cera { get; set; }

        /// <summary>
        /// Desc:ｻ鄙?｡ｴﾉﾇﾑ star (=ｻ鄙?ﾏｰ?ｳｲﾀｺ star)
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int star_usable { get; set; }

        /// <summary>
        /// Desc:ｼｭｹﾙﾀﾌｹ??蠢｡ｼｭ ﾅｬｸｮｾ?ﾑ ﾃﾖｴ?ｽｺﾅﾗﾀﾌﾁ??｣
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short survival_best { get; set; }

        /// <summary>
        /// Desc:starｸｦ ﾃﾊｱ篳ｭﾇﾑ ﾈｸｼ?ｱ篳ｹ:ﾃﾊｱ篳ｭ ﾈｽｼ?｡ ｵ??ｺ??ﾌ ｴﾙｸｧ)
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short star_reset_count { get; set; }

        /// <summary>
        /// Desc:ｽｺﾅﾗﾀﾌﾁ?unlock ﾀﾌﾆ衄ｮｸｦ ｺｸｿｩﾁ狎ﾟ ﾇﾏｴﾂﾁ?
        /// Default:0
        /// Nullable:False
        /// </summary>
        public short is_unlock_stage_effect { get; set; }

        /// <summary>
        /// Desc:ﾅｬｸｮｾ?ﾑ, ﾀﾔﾀ?ﾇﾒ ｼ?ﾀﾖｴﾂ ｽｺﾅﾗﾀﾌﾁ?ｮｽｺﾆｮ
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] stage_list { get; set; }

        /// <summary>
        /// Desc:ｽｽｷﾔ ｸｮｽｺﾆｮ
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] slot_list { get; set; }

        /// <summary>
        /// Desc:ｾ?ﾗｷｹﾀﾌｵ?ｻ?｡ｿ｡ｼｭ ｱｸｸﾅﾇﾑ ｾﾆﾀﾌﾅﾛ ｸｮｽｺﾆｮ
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] buy_item_list { get; set; }

        /// <summary>
        /// Desc:ｾ??ｺｸｻ?ｸｮｽｺﾆｮ
        /// Default:
        /// Nullable:False
        /// </summary>
        public byte[] reward_list { get; set; }
    }
}