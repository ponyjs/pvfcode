using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.Web.PvfEditHttpServiceModels
{
    /// <summary>
    /// PVFEdit请求数据
    /// </summary>
    public class PvfEditHttpCommand
    {
        /// <summary>
        /// 错误代码 0=成功 !=0 输出ErrorStr为错误日志
        /// </summary>
        public int Error
        {
            get
            {
                return string.IsNullOrEmpty(ErrorStr) ? 0 : 1;
            }
        }

        /// <summary>
        /// 错误日志
        /// </summary>
        public string ErrorStr { get; set; }

        /// <summary>
        /// 命令类型
        /// </summary>
        public Command Cmd;

        /// <summary>
        /// 命令数据
        /// </summary>
        public string Value;

        /// <summary>
        /// 获取文件内容时是否使用兼容性反编译 -1=PvfEdit默认 0=使用兼容性反编译 1=不使用
        /// </summary>
        public int UseDecompile;

        public bool? GetUseDecompile()
        {
            if (UseDecompile == -1)
            {
                return null;
            }
            return UseDecompile == 1;
        }

        public IEnumerable<string> FilePaths;
        public int ItemCode;
        public string ItemName;
        public string FileText;
        /// <summary>
        /// 更新或写入文件配置
        /// </summary>

        public ExtractSetting ExtractSet;
    }
}