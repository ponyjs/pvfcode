using PvfCode.Dot;
using PvfCodeApi.Models.DrivePan;
using PvfCodeApi.Services.DrivePan;
using PvfCodeApi.Services.DrivePan.FlowUs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Services.DrivePan
{
    /// <summary>
    /// FlowUs 网盘的解析器
    /// </summary>
    public class DrivePanParsing_FlowUs : DrivePanParsingBase
    {
        public override async Task<ResultData<DownLoadData>> Parsing(string url, string? password = null)
        {
            ResultData<DownLoadData> re = new();
            try
            {
                if (string.IsNullOrEmpty(url))
                {
                    re.ErrorId = (int)DrivePanError.Url不能为空;
                    return re;
                }
                string shareKey = Utools.StrHelper.Between(url + "|", "/share/", "|");
                if (string.IsNullOrEmpty(shareKey))
                {
                    re.ErrorId = (int)DrivePanError.分享链接已失效;
                    return re;
                }
                using (HttpClient http = new HttpClient())
                {
                    var str = await http.GetStringAsync($"https://flowus.cn/api/docs/{shareKey}");

                    if (string.IsNullOrEmpty(str))
                    {
                        re.ErrorId = (int)DrivePanError.分享链接已失效1;

                        return re;
                    }
                    var data = Utools.ObjectConversion.JsonToObject<SurlData>(str);
                    if (data.Code != 200)
                    {
                        re.ErrorId = (int)DrivePanError.分享链接已失效2;
                        return re;
                    }

                    //re.Msg = $"https://flowus.cn/api/download_url/{shareKey}/{data.data.blocks.ToArray()[0].Value.data.ossName}?filename={data.data.blocks.ToArray()[0].Value.title}";
                    //return re;
                    string ossNmae = Utools.CodingHelper.UrlEncode(data.data.blocks.ToArray()[0].Value.data.ossName);
                    var json = await http.GetStringAsync($"https://flowus.cn/api/download_url/{shareKey}/{ossNmae}?filename={data.data.blocks.ToArray()[0].Value.title}");
                    var downData = Utools.ObjectConversion.JsonToObject<SurlDownInfo>(json);
                    if (downData.code != 200)
                    {
                        re.ErrorId = (int)DrivePanError.下载地址解析失败;
                        return re;
                    }
                    re.Data = new DownLoadData()
                    {
                        DownLoadUrl = downData.data.url
                    };
                }
            }
            catch (Exception)
            {
                re.ErrorId = (int)DrivePanError.未知错误;
            }
            return re;
        }
    }
}