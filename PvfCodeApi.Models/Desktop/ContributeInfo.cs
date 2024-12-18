using PvfCode.Dot.Desktop.interfaces;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// 贡献列表
    /// </summary>
    [SugarTable("contribute_info", "贡献列表")]
    public class ContributeInfo : IContributeInfo
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public string NickName { get; set; }

        public string QQ { get; set; }

        public string Photo { get; set; }

        public string Tooltip { get; set; }
    }

    //赞助列表信息
    [SugarTable("sponsor_info", "赞助列表信息")]
    public class SponsorInfo : IContributeInfo
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public string NickName { get; set; }

        public string QQ { get; set; }

        public string Photo { get; set; }

        public string Tooltip { get; set; }
    }
}