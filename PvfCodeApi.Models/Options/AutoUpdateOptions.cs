using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Models.Options
{
    /// <summary>
    /// 自动更新配置
    /// </summary>
    public class AutoUpdateOptions
    {
        public string NewDownLoadUrl { get; set; }
        public string NewVersion { get; set; }
        public string UpdateUrl { get; set; }
        public DrivePan.Enums.DriveType DriveType { get; set; }
    }
}