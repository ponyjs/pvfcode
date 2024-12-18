using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.Web.PvfEditHttpServiceModels
{
    /// <summary>
    /// PvfEdit提取选项
    /// </summary>
    public class ExtractSetting
    {
        public ExtractSetting()
        {
            IsEncryptScript = true;
            IsEncryptAni = true;
            IsConvertChinese = false;
        }

        /// <summary>
        /// 是否编译脚本文件
        /// </summary>
        public bool IsEncryptScript;

        /// <summary>
        /// 是否编译ani文件
        /// </summary>
        public bool IsEncryptAni;

        /// <summary>
        /// 是否简体转繁体
        /// </summary>
        public bool IsConvertChinese;
    }
}