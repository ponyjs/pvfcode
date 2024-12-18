using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Dto.Res
{
    /// <summary>
    /// 批量获取文件内容PstData
    /// </summary>
    public class GetFileContentRes
    {
        public List<string> FileList { get; set; }

        /// <summary>
        /// 使用兼容性反编译器
        /// </summary>
        public bool UseCompatibleDecompiler { get; set; }
        public string? EncodingType { get; set; }

    

    }
}