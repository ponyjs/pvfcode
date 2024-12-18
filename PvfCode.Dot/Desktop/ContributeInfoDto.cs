using PvfCode.Dot.Desktop.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop
{
    public class ContributeInfoDto : IContributeInfo
    {
        public string NickName { get; set; }

        public string QQ { get; set; }

        public string Photo { get; set; }

        public string Tooltip { get; set; }
    }

    /// <summary>
    /// 赞助列表信息
    /// </summary>
    public class SponsorInfoDto : IContributeInfo
    {
        public string NickName { get; set; }

        public string QQ { get; set; }

        public string Photo { get; set; }

        public string Tooltip { get; set; }
    }
}