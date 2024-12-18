using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("charac_housing_water_history")]
    public partial class charac_housing_water_history
    {
        public charac_housing_water_history()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int charac_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:CURRENT_TIMESTAMP
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public DateTime give_time { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string give_charac_name { get; set; }
    }
}