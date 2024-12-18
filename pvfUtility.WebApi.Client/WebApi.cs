using Newtonsoft.Json;
using PvfCode.Services.SearchModel;
using pvfUtility.WebApi.Client.Models;
using pvfUtility.WebApi.Dto;
using pvfUtility.WebApi.Dto.Res;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Client
{
    internal class WebApi
    {
        private string BaseUrl { get; set; }
        private int _Port;

        public int Port
        {
            get
            {
                return _Port;
            }
            set
            {
                _Port = value;
                BaseUrl = $"http://localhost:{value}/Api/PvfUtiltiy/";
            }
        }

        public WebApi(int port)
        {
            Port = port;
        }

        public async Task<ResultData<Dictionary<string, Dictionary<int, string>>>> FileListToLstRows(List<string> files)
        {
            return await this.DoPost<Dictionary<string, Dictionary<int, string>>>("FileListToLstRows", this.ToJson(files));
        }

        public async Task<ResultData<IEnumerable<string>>> GetAllLstFileList()
        {
            return await this.OnGet<IEnumerable<string>>("GetAllLstFileList");
        }

        public async Task<ResultData<ItemCodesToFileInfosDto>> ItemCodesToFileInfos(ItemCodesToFileInfosRes res)
        {
            return await DoPost<ItemCodesToFileInfosDto>("ItemCodesToFileInfos", this.ToJson(res));
        }

        public async Task<ResultData> ImportFile(string filePath, string fileContent)
        {
            return await DoPost($"ImportFile?filePath={filePath}", fileContent);
        }

        public async Task<ResultData<List<string>>> ImportFiles(IEnumerable<ImportFileRes> fileDataList)
        {
            return await DoPost<List<string>>("ImportFiles", this.ToJson(fileDataList));
        }

        public async Task<ResultData> SaveAsPvfFile(string newPvfFilePath)
        {
            return await this.OnGet("SaveAsPvfFile?filePath=" + newPvfFilePath);
        }

        public async Task<ResultData<FileContentListDto>> GetFileContents(GetFileContentRes res)
        {
            return await DoPost<FileContentListDto>("GetFileContents", this.ToJson(res));
        }

        public async Task<ResultData<string>> GetFileContent(string filePath, bool useCompatibleDecompiler)
        {
            return await this.OnGet<string>($"GetFileContent?filePath={filePath}&useCompatibleDecompiler={useCompatibleDecompiler}");
        }

        public async Task<ResultData<IEnumerable<string>>> SearchPvf(SearchConfig config)
        {
            return await DoPost<IEnumerable<string>>("SearchPvf", this.ToJson(config));
        }

        private async Task<ResultData> OnGet(string rightUrl)
        {
            var res = await OnGetBase(rightUrl);
            if (res.IsError)
            {
                return res;
            }

            return JsonConvert.DeserializeObject<ResultData>(res.Data);
        }

        private async Task<ResultData<T>> OnGet<T>(string rightUrl)
        {
            var res = await OnGetBase(rightUrl);
            if (res.IsError)
            {
                return new ResultData<T>
                {
                    Msg = res.Msg
                };
            }
            return JsonConvert.DeserializeObject<ResultData<T>>(res.Data);
        }

        private async Task<ResultData<string>> OnGetBase(string urlRight)
        {
            ResultData<string> re = new();
            try
            {
                string url = BaseUrl + urlRight;

                using (var httpClient = new HttpClient())
                {
                    re.Data = await httpClient.GetStringAsync(url);
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        private async Task<ResultData> DoPost(string url, string jsonData, bool isAllUrl = false)
        {
            var re = await DoPostBase(url, jsonData, isAllUrl);
            if (re.IsError)
            {
                return re;
            }
            if (string.IsNullOrEmpty(re.Data))
            {
                return re;
            }
            if (re.IsError)
            {
                return re;
            }
            return JsonConvert.DeserializeObject<ResultData>(re.Data);
        }

        private async Task<ResultData<T>> DoPost<T>(string url, string jsonData, bool isAllUrl = false)
        {
            var re = await DoPostBase(url, jsonData, isAllUrl);
            if (re.IsError)
            {
                return new ResultData<T>
                {
                    Msg = re.Msg
                };
            }
            if (re.IsError)
            {
                return new ResultData<T>
                {
                    Msg = re.Msg
                };
            }
            return JsonConvert.DeserializeObject<ResultData<T>>(re.Data);
        }

        private async Task<ResultData<string>> DoPostBase(string urlRight, string jsonContent, bool isAllUrl = false)
        {
            try
            {
                string url = "";
                if (isAllUrl)
                {
                    url = urlRight;
                }
                else
                {
                    url = BaseUrl + urlRight;
                }
                using (HttpClient httpClient = new HttpClient())
                {
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    //请求
                    HttpResponseMessage response = await httpClient.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        Task<string> t = response.Content.ReadAsStringAsync();
                        if (t != null)
                        {
                            return new ResultData<string>
                            {
                                Data = t.Result,
                            };
                        }
                    }

                    var r = response.Content.ReadAsStringAsync();
                    if (r != null)
                    {
                        return new ResultData<string>
                        {
                            Data = r.Result,
                        };
                    }
                    var g = response.StatusCode;
                    return new ResultData<string>
                    {
                        Msg = "api请求失败 StatusCode:" + g
                    };
                }
            }
            catch (Exception e)
            {
                return new ResultData<string>
                {
                    Msg = e.Message
                };
            }
        }

        /// <summary>
        /// 转换json 并把字符串的 Null转换为 ""
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string ToJson(object obj)
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.None);
        }
    }
}