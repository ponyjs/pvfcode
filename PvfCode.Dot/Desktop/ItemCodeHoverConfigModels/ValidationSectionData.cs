using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options.Editor
{
    public class ValidationSectionData
    {
        /// <summary>
        /// 要验证的值索引
        /// </summary>
        public int? Index { get; set; }

        /// <summary>
        /// 要验证的值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 验证当前行
        /// </summary>
        public bool? CurrentLine { get; set; }
    }
}