using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Dto
{
    /// <summary>
    /// 批量获取文件内容返回数据 键为文件路径 值为文件内容
    /// </summary>
    public class FileContentListDto
    {
        public Dictionary<string, string> FileContentData { get; set; }
    }
}