using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_billing
{
    ///<summary>
    ///消费记录 代币券
    ///</summary>

    [SugarTable("taiwan_billing.log_point_history")]
    public partial class log_point_history
    {
        public log_point_history()
        {
        }

        /// <summary>
        /// 编号
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int no { get; set; }

        /// <summary>
        /// 账号UID
        /// </summary>
        public string account_id { get; set; }

        private string _charac_id;

        /// <summary>
        /// 角色名
        /// </summary>
        public string charac_id
        {
            get { return Utools.CodingHelper.Latin1ToGbkNew(_charac_id); }
            set { _charac_id = value; }
        }

        /// <summary>
        /// 价格
        /// </summary>
        public int cera_point { get; set; }

        /// <summary>
        /// 命令 不知道干嘛用的
        /// </summary>
        public string command { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public byte charge_type { get; set; }

        /// <summary>
        /// 免费类型？ 公开类型？
        /// </summary>
        public byte free_charge_type { get; set; }

        /// <summary>
        /// 商城编号
        /// </summary>
        public int item_id { get; set; }

        /// <summary>
        /// 操作方game@localhost
        /// </summary>
        public string query_user { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        public DateTime reg_date { get; set; }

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
                return reg_date.ToString("yyy-MM-dd HH:mm:ss");
            }
        }
    }
}