using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_billing
{
    ///<summary>
    ///现金交易 干嘛的不清楚
    ///</summary>
    [SugarTable("cash_transaction")]
    public partial class cash_transaction
    {
        public cash_transaction()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long tran_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string dummy { get; set; }
    }
}