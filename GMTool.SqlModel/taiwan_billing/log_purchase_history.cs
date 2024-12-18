using System;
using System.Linq;
using System.Text;

using SqlSugar;

namespace GMTool.SqlModel.taiwan_billing
{
    /// <summary>
    /// 点券采购历史记录
    /// </summary>
    [SugarTable("taiwan_billing.log_purchase_history")]
    public partial class log_purchase_history
    {
        public log_purchase_history()
        {
        }

        /// <summary>
        /// 采购ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long tran_id { get; set; }

        /// <summary>
        /// 采购状态 暂时未知作用
        /// </summary>
        public byte tran_state { get; set; }

        /// <summary>
        /// 账号Uid
        /// </summary>
        public string account_id { get; set; }

        private string _charac_id;

        /// <summary>
        /// 角色名
        /// </summary>
        public string charac_id
        {
            get
            {
                string name = Utools.CodingHelper.Latin1ToGbkNew(_charac_id);
                return charac_no == 0 ? $"{name}(已改名)" : name;
            }
            set { _charac_id = value; }
        }

        /// <summary>
        /// 商城编号
        /// </summary>
        public int item_id { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public int cera { get; set; }

        /// <summary>
        /// 消费前剩余点券
        /// </summary>
        public int befor_cera { get; set; }

        /// <summary>
        /// 消费后剩余点券
        /// </summary>
        public int after_cera { get; set; }

        /// <summary>
        /// 操作方 game@localhost
        /// </summary>
        public string query_user { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        public DateTime occ_date { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string accountname { get; set; }

        [SugarColumn(IsIgnore = true)]
        public int charac_no { get; set; }

        [SugarColumn(IsIgnore = true)]
        public int NowCre { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string occ_dateStr
        {
            get
            {
                return occ_date.ToString("yyy-MM-dd HH:mm:ss");
            }
        }
    }
}