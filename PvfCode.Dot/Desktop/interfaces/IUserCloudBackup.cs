using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop.interfaces
{
    /// <summary>
    /// 账户云备份接口
    /// </summary>
    public interface IAccountCloudBackup
    {
        /// <summary>
        /// 书签
        /// </summary>
        UserCloudBackUpData? BookMark { get; set; }

        /// <summary>
        /// 客户端主程序配置
        /// </summary>
        UserCloudBackUpData? AppSetting { get; set; }

        /// <summary>
        /// 代码提示配置文件
        /// </summary>
        UserCloudBackUpData? ItemCodeHoverConfig { get; set; }

        /// <summary>
        /// 文件资源管理器注释
        /// </summary>
        UserCloudBackUpData? TreeListComment { get; set; }

        /// <summary>
        /// 书签翻译
        /// </summary>
        UserCloudBackUpData? SectionComment { get; set; }
    }
}