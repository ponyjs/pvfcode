using PvfCode.Dot;
using PvfCodeApi.Models.DrivePan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Services.DrivePan
{
    /// <summary>
    /// 解析分秒帧的下载地址
    /// </summary>
    internal class DrivePanParsing_FenMiaoZhen : DrivePanParsingBase
    {
        public override Task<ResultData<DownLoadData>> Parsing(string url, string? password = null)
        {
            throw new NotImplementedException();
        }
    }
}