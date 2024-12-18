using GMTool.SqlModel.d_taiwan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.Dot
{
    public class AccountDto : accounts
    {
        /// <summary>
        /// 注册日期 d_taiwan.member_info
        /// </summary>
        public DateTime updt_date { get; set; }

        public bool login_status { get; set; }

        public string login_ip { get; set; }
    }
}