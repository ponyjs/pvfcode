using PvfCode.Dot.Desktop;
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
    /// 账户云备份 数据库表
    /// </summary>
    [SugarTable("user_cloud_backup", "账户云备份本地数据")]
    public class AccountCloudBackup : IAccountCloudBackup
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public int UserId { get; set; }

        [SugarColumn(IsJson = true, ColumnDataType = "LONGTEXT", IsNullable = true)]
        public UserCloudBackUpData? BookMark { get; set; }

        [SugarColumn(IsJson = true, ColumnDataType = "LONGTEXT", IsNullable = true)]
        public UserCloudBackUpData? AppSetting { get; set; }

        [SugarColumn(IsJson = true, ColumnDataType = "LONGTEXT", IsNullable = true)]
        public UserCloudBackUpData? ItemCodeHoverConfig { get; set; }

        [SugarColumn(IsJson = true, ColumnDataType = "LONGTEXT", IsNullable = true)]
        public UserCloudBackUpData? TreeListComment { get; set; }

        [SugarColumn(IsJson = true, ColumnDataType = "LONGTEXT", IsNullable = true)]
        public UserCloudBackUpData? SectionComment { get; set; }

        public DateTime? UpdateTime { get; set; }
    }
}