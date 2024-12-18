using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("auto_market_condition_ctrl_daily")]
    public partial class auto_market_condition_ctrl_daily
    {
        public auto_market_condition_ctrl_daily()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public DateTime occ_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public long total_gold { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public long auction_gold { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public long over_gold { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public long optimum_gold_supply { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int gold_phase { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int item_phase { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int durability_phase { get; set; }
    }
}