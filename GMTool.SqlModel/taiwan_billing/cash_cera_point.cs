using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_billing
{
    ///<summary>
    ///代币券表
    ///</summary>
    [SugarTable("cash_cera_point")]
    public partial class cash_cera_point
    {
        public cash_cera_point()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public string account { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string accountname { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public int cera_point { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public DateTime reg_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public DateTime mod_date { get; set; }
    }

    ///<summary>
    ///代币券表 查询调用
    ///</summary>
    [SugarTable("cash_cera_point")]
    public partial class cash_cera_pointSearch
    {
        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public string account { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public int cera_point { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public DateTime reg_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public DateTime mod_date { get; set; }

        [SugarColumn(ColumnName = "cera_point")]
        public int NowCre { get; set; }
    }
}