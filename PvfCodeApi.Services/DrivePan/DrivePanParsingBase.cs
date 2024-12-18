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
    /// 网盘解析 用于更新 基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class DrivePanParsingBase
    {
        /// <summary>
        /// 解析
        /// </summary>
        /// <param name="url"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public abstract Task<ResultData<DownLoadData>> Parsing(string url, string? password = null);
    }
}