using Newtonsoft.Json;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.AdvertisingPosition;
using PvfCode.Dot.Desktop.interfaces;
using PvfCode.Models.CodeCompletionModels;
using System.Net.Http.Headers;
using System.Text;
using Utools;

namespace PvfCode
{
    public class ServiceCloud : ModelBase
    {
        private const string JwtPwd = "45-069-dspfg;lfghfgh2fg2h+6fg2h6f2sdf";
        public static ServiceCloud _Instance;

        public static ServiceCloud Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new ServiceCloud();
                }
                return _Instance;
            }
        }

        //private const string BaseUrl = "http://localhost:6888/Api/Desktop/";
        private string BaseUrl = CloudOptionsService.Options.ApiUrl;

        public ServiceCloud()
        {
            PublicCloudData = new PvfCodePublicCloudDataRes();
        }

        public PvfCodePublicCloudDataRes PublicCloudData;

        /// <summary>
        ///获取 PvfCode公开数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<PvfCodePublicCloudDataRes>> GetPvfCodeCloudPublicData()
        {
            var data = await OnGet<PvfCodePublicCloudDataRes>(nameof(GetPvfCodeCloudPublicData));
            try
            {
                List<CodeCompletionData> CodeCompletionDataCloudDatas = new List<CodeCompletionData>();
                if (!data.IsError)
                {
                    this.PublicCloudData = data.Data;

                    try
                    {
                        var CodeCompletionDataCloudDataJson = JsonConvert.SerializeObject(this.PublicCloudData.CodeCompletionDataDtos);

                        if (CodeCompletionDataCloudDataJson != null)
                        {
                            CodeCompletionDataCloudDatas = JsonConvert.DeserializeObject<List<CodeCompletionData>>(CodeCompletionDataCloudDataJson);
                        }
                        if (CodeCompletionDataCloudDatas == null)
                        {
                            CodeCompletionDataCloudDatas = new List<CodeCompletionData>();
                        }
                    }
                    catch (Exception ex)
                    {
                        AppSetting.Instance.GetIlogger().Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SmartTipsLoadError"), ex.Message));
                    }
                }

                //this.PublicCloudData.InitTreeListComment(AppSetting.Instance.PvfConfig.TreelistCommentDic);
                AppSetting.Instance.EditConfig.InitCompletionDatas(CodeCompletionDataCloudDatas);

                //为用户写入默认文件资源管理器注释 数据
                if (PublicCloudData.TreeListComment != null && PublicCloudData.TreeListComment.Any())
                {
                    foreach (var item in PublicCloudData.TreeListComment)
                    {
                        if (!AppSetting.Instance.PvfConfig.TreelistCommentDic.ContainsKey(item.Key))
                        {
                            AppSetting.Instance.PvfConfig.TreelistCommentDic.Add(item.Key, item.Value);
                        }
                    }
                }

                if (!System.IO.File.Exists(ServicePvfTabComment.DbPath))
                {
                    //为用户写入 默认翻译数据
                    if (PublicCloudData.PvfCommentDtoList != null && PublicCloudData.PvfCommentDtoList.Any())
                    {
                        await ServicePvfTabComment.Instance.ClearAddRanged(PublicCloudData.PvfCommentDtoList.ToList());
                    }

                    //if (AppSetting.Instance.PvfConfig.PvfComments != null && AppSetting.Instance.PvfConfig.PvfComments.Count > 0)
                    //{
                    //    foreach (var item in AppSetting.Instance.PvfConfig.PvfComments)
                    //    {
                    //        item.Id = 0;
                    //    }
                    //    await ServicePvfTabComment.Instance.AddRagned(AppSetting.Instance.PvfConfig.PvfComments);
                    //}
                }
            }
            catch (Exception ex)
            {
                data.Msg = ex.Message;
            }
            if (data.IsError)
            {
                AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CloudDataError"), data.Msg));
            }
            return data;
        }

        #region 账户云备份

        //上传账户云备份
        public async Task<ResultData> UploadAccountCloudBackup(AccountCloudBackupDto dto)
        {
            var data = await DoPost(nameof(UploadAccountCloudBackup), dto.ToJson());
            return data;
        }

        //下载账户云备份
        public async Task<ResultData<AccountCloudBackupDto>> DownloadAccountCloudBackup()
        {
            var data = await OnGet<AccountCloudBackupDto>("GetAccountCloudBackup");
            return data;
        }

        #endregion 账户云备份

        #region 广告位

        //添加广告
        public async Task<ResultData> AddAdvert(AdvertisingPositionInfoDto dto)
        {
            var data = await DoPost(nameof(AddAdvert), dto.ToJson());
            return data;
        }

        //删除广告
        public async Task<ResultData> DeleteAdvert(AdvertisingPositionInfoDto dto)
        {
            var data = await DoPost(nameof(DeleteAdvert), dto.ToJson());
            return data;
        }

        //获取广告列表
        public async Task<ResultData<List<AdvertisingPositionInfoDto>>> GetAdvertList()
        {
            var data = await OnGet<List<AdvertisingPositionInfoDto>>(nameof(GetAdvertList));
            return data;
        }

        //修改广告
        public async Task<ResultData> UpdateAdvert(AdvertisingPositionInfoDto dto)
        {
            var data = await DoPost(nameof(UpdateAdvert), dto.ToJson());
            return data;
        }

        #endregion 广告位

        /// <summary>
        /// 提交错误
        /// </summary>
        /// <param name="errorMess"></param>
        /// <returns></returns>
        public async Task DesktopErrorMessage(string errorMess, string version)
        {
            try
            {
                var postData = new DesktopErrorMessageRes
                {
                    Message = errorMess
                    ,
                    Version = version
                };
                await this.DoPost(nameof(DesktopErrorMessage), ToJson(postData));
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 共享书签
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ResultData> AddBookMarkGroup(IBookMarkGroup dto)
        {
            return await this.DoPost(nameof(AddBookMarkGroup), Utools.ObjectConversion.ToJson(dto));
        }

        /// <summary>
        /// 获取书签商店数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<IEnumerable<BookMarkGroupDto>>> BookMarkStoreGetList(string keyword)
        {
            return await Task.Run(() => this.OnGet<IEnumerable<BookMarkGroupDto>>($"{nameof(BookMarkStoreGetList)}?keyWord={keyword}"));
        }

        /// <summary>
        /// 获取书签预览数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<BookMarkGroupDto>> GetPreviewBookMarkData(int id)
        {
            return await Task.Run(() => this.OnGet<BookMarkGroupDto>($"{nameof(GetPreviewBookMarkData)}?id={id}"));
        }

        /// <summary>
        /// 下载书签
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<BookMarkGroupDto>> DownLoadBookMark(int id)
        {
            return await Task.Run(() => this.OnGet<BookMarkGroupDto>($"{nameof(DownLoadBookMark)}?id={id}"));
        }

        /// <summary>
        /// 宏商店获取数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<IList<MacroDataDto>>> MacroStoreGetList(SearchMacroRes searchRes)
        {
            return await Task.Run(() =>

            DoPost<IList<MacroDataDto>>(nameof(MacroStoreGetList), ToJson(searchRes)));
        }

        /// <summary>
        /// 下载宏
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<MacroDataDto>> DownLoadMacroDataDto(int id)
        {
            return await Task.Run(() => OnGet<MacroDataDto>($"DownLoadMacroDataDto?id={id}"));
        }

        /// <summary>
        /// 保存树列表注释
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> SaveTreelistComment(TreelistCommentRes dto)
        {
            ResultData re = new ResultData();
            //保存本地注释
            if (AppSetting.Instance.PvfConfig.TreelistCommentDic.ContainsKey(dto.FilePath))
            {
                AppSetting.Instance.PvfConfig.TreelistCommentDic[dto.FilePath] = dto;
            }
            else
            {
                AppSetting.Instance.PvfConfig.TreelistCommentDic.Add(dto.FilePath, dto);
            }
            //保存注释到云端
            if (AppSetting.Instance.StoreOptions.UploadFileListComment)
            {
                await Task.Run(ServiceCloud.Instance.UploadStoreListDatas);
            }
            ////保存正在使用的注释
            //var dic = this.PublicCloudData.TreeListComment;
            //if (dic.ContainsKey(dto.FilePath))
            //{
            //    dic[dto.FilePath] = dto;
            //}
            //else
            //{
            //    dic.Add(dto.FilePath, dto);
            //}
            //if (dto.MasterIsShare)
            //{
            //    dto.Create = DateTime.Now;

            //    //公开分享 保存到云端
            //    re = await DoPost("AddTreelistComment", this.ToJson(dto));
            //}
            await AppSetting.Instance.SaveSetting();
            return re;
        }

        /// <summary>
        /// 获取PVF注释
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<PvfCommentDto>> GetPvfComment(PvfCommentDtoRes res)
        {
            var re = new ResultData<PvfCommentDto>();
            try
            {
                var diskData = await ServicePvfTabComment.Instance.GetPvfComment(res);
                if (diskData.Data != null)
                {
                    //克隆一下 不然下次修改直接修改了源对象
                    diskData.Data = (PvfCommentDto)diskData.Data.Clone();
                }
                await Task.Run(async () =>
                {
                    re = await DoPost<PvfCommentDto>(nameof(GetPvfComment), this.ToJson(res));
                });
                if (AppSetting.Instance.PvfConfig.PvfCommentPriority == Models.Enums.PvfCommentPriority.云端)
                {
                    if (re.IsError)
                    {
                        return diskData;
                    }

                    if (diskData.IsError)
                    {
                        return re;
                    }

                    if (diskData.Data.UpdateTime > re.Data.UpdateTime)
                    {
                        return diskData;
                    }
                    else
                    {
                        return re;
                    }
                }
                else
                {
                    if (diskData.IsError)
                    {
                        return re;
                    }
                    if (re.IsError)
                    {
                        return re;
                    }
                    if (diskData.Data.UpdateTime > re.Data.UpdateTime)
                    {
                        return diskData;
                    }
                    else
                    {
                        return re;
                    }
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 添加PVF注释
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ResultData> AddPvfComment(PvfCommentDto dto)
        {
            return await DoPost(nameof(AddPvfComment), this.ToJson(dto));
        }

        /// <summary>
        /// 添加智能提示
        /// </summary>
        /// <param name="codeCompletionData"></param>
        /// <param name="isShare"></param>
        /// <returns></returns>
        public async Task<ResultData> AddCodeCompletionData(CodeCompletionData codeCompletionData, bool isShare)
        {
            ResultData re = new ResultData();
            try
            {
                var json = codeCompletionData.ToJson();
                AppSetting.Instance.EditConfig.SaveCompletionDatas(JsonConvert.DeserializeObject<CodeCompletionData>(json));
                await AppSetting.Instance.SaveSetting();
                if (isShare)
                {
                    var status = await this.DoPost(nameof(AddCodeCompletionData), JsonConvert.DeserializeObject<CodeCompletionDataDto>(json).ToJson());
                    if (status.IsError)
                    {
                        AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ShareFailed"), status.Msg));
                    }
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 共享宏
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ResultData> ShareMacroData(MacroDataRes dto)
        {
            return await Task.Run(() => this.DoPost(nameof(ShareMacroData), this.ToJson(dto)));
        }

        /// <summary>
        /// 上传脚本文件解析器配置项
        /// </summary>
        /// <param name="res"></param>
        /// <returns></returns>
        public async Task<ResultData> UploadScriptFileContentFormatting(ScriptFileContentFormattingRes res)
        {
            return await this.DoPost("UploadDiskScriptFileContentFormatting", this.ToJson(res));
        }

        /// <summary>
        /// 上传所有共享数据到商店
        /// </summary>
        public async Task<ResultData> UploadStoreListDatas()
        {
            List<StoreListRes> list = new List<StoreListRes>();

            if (AppSetting.Instance.BookMarkGroup.IsShare)
            {
                list.Add(new StoreListRes
                {
                    Data = AppSetting.Instance.BookMarkGroup.Trees,
                    Description = AppSetting.Instance.BookMarkGroup.Instructions,
                    DetailedInstructions = AppSetting.Instance.BookMarkGroup.DetailedInstructions,
                    Title = AppSetting.Instance.BookMarkGroup.Title,
                    Type = Dot.Desktop.Enums.StoreType.书签
                });
            }

            if (AppSetting.Instance.StoreOptions.UploadFileListComment)
            {
                var data = AppSetting.Instance.StoreOptions.FileListComment.CloneData(AppSetting.Instance.PvfConfig.TreelistCommentDic);
                list.Add(data);
            }
            if (AppSetting.Instance.StoreOptions.UploadTabComment)
            {
                var tabComment = await ServicePvfTabComment.Instance.GetList();
                if (tabComment.Data?.Any() == true)
                {
                    var data = AppSetting.Instance.StoreOptions.TabComment.CloneData(tabComment.Data);
                    list.Add(data);
                }
            }
            if (AppSetting.Instance.StoreOptions.UploadItemCodeHoverConfig)
            {
                var data = AppSetting.Instance.StoreOptions.ItemCodeHoverConfig.CloneData(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.DIC);
                list.Add(data);
                AppSetting.Instance.StoreOptions.ItemCodeHoverConfig.Data = null;
            }
            JsonSerializerSettings settings = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All, ContractResolver = new JsonStringNullToEmpty() };
            var json = JsonConvert.SerializeObject(list, settings);
            var re = await this.DoPost("UploadStoreListDatas", json);
            return re;
        }

        #region 新版商店

        /// <summary>
        /// 删除商店数据 仅管理员有效！
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData> DeleteStoreData(int id)
        {
            return await OnGet<ResultData>($"DeleteStoreData?id={id}");
        }

        public async Task<ResultData<IEnumerable<PvfCommentDto>>> GetAllComment()
        {
            return await OnGet<IEnumerable<PvfCommentDto>>(nameof(GetAllComment));
        }

        /// <summary>
        /// 获取商店数据
        /// </summary>
        /// <param name="queryData"></param>
        /// <returns></returns>
        public async Task<ResultData<List<StoreListDto>>> GetStoreListData(GetStoreListQueryData queryData)
        {
            return await this.DoPost<List<StoreListDto>>(nameof(GetStoreListData), this.ToJson(queryData));
        }

        /// <summary>
        /// 获取商店单个数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<StoreListDto>> GetStoreData(int id)
        {
            return await this.OnGet<StoreListDto>($"{nameof(GetStoreData)}?id={id}");
        }

        /// <summary>
        /// 获取要预览的商店数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<StoreListDto>> GetPreviewStoreData(int id)
        {
            return await this.OnGet<StoreListDto>($"{nameof(GetPreviewStoreData)}?id={id}");
        }

        /// <summary>
        /// 向商店添加数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> AddStoreData(StoreListRes res)
        {
            return await this.DoPost(nameof(AddStoreData), Utools.ObjectConversion.ToJson(res));
        }

        #endregion 新版商店

        public bool IsLogin
        {
            get
            {
                return User != null;
            }
        }

        private bool isAdmin;

        public bool IsAdmin
        { get { return isAdmin; } set { isAdmin = value; this.DoNotify(nameof(IsAdmin)); } }

        private LoginResultDto _User;

        public LoginResultDto User
        {
            get
            {
                return _User;
            }
            set
            {
                _User = value;
                this.DoNotify(nameof(User));
                this.DoNotify(nameof(IsLogin));
                IsAdmin = value != null && User.IsAdmin;
            }
        }

        #region LOGIN

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="res"></param>
        /// <returns></returns>
        public async Task<ResultData<LoginResultDto>> Login(LoginAccountRes res)
        {
            ResultData<LoginResultDto> re = new ResultData<LoginResultDto>();
            int errid = 0;
            try
            {
                var postData = this.ToJson(res);
                errid = 1;
                re = await DoPost<LoginResultDto>(nameof(Login), postData);
                errid = 2;
                if (re == null)
                {
                    re = new ResultData<LoginResultDto>();
                    re.Msg = "登录失败 resultIsNullt3";
                    return re;
                }
                if (!re.IsError)
                {
                    errid = 3;
                    this.User = re.Data;
                    errid = 4;
                    this.DoNotify(nameof(IsLogin));
                    errid = 5;
                    if (re.Data.Phone == 0)
                    {
                        AppSetting.Instance.GetIlogger().Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoPhone"));
                    }
                }
            }
            catch (Exception ex)
            {
                AppSetting.Instance.GetIlogger().ErrorUploadDialog(ex, "ServiceCloud.Login Errid:" + errid);
            }

            return re;
        }

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> Logout()
        {
            this.User = null;

            return await OnGet(nameof(Logout));
        }

        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="res"></param>
        /// <returns></returns>
        public async Task<ResultData> Registered(RegIsteredAccountRes res)
        {
            return await DoPost(nameof(Registered), this.ToJson(res));
        }

        public async Task<ResultData> ForgetPassword(RegIsteredAccountRes res)
        {
            return await DoPost(nameof(ForgetPassword), this.ToJson(res));
        }

        /// <summary>
        /// 保存账号信息
        /// </summary>
        /// <param name="res"></param>
        /// <returns></returns>
        public async Task<ResultData> SaveUserInfo(EditUserInfoRes res)
        {
            return await DoPost(nameof(SaveUserInfo), this.ToJson(res));
        }

        /// <summary>
        /// 刷新TOKEN
        /// </summary>
        /// <returns></returns>
        public async Task RefreshToken()
        {
            if (this.IsLogin)
            {
                var res = ToJson(new RefreshTokenRes()
                {
                    Token = this.User.TokenData.GetToken(JwtPwd)
                });
                var result = await this.DoPost<TokenResultDot>(nameof(RefreshToken), res);
                if (result == null)
                {
                    AppSetting.Instance.GetIlogger()?.Error("Token刷新失败 ResultIsNull");
                    return;
                }
                if (result.IsError)
                {
                    AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_RefreshLoginError"), result.Msg));
                }
                else
                {
                    this.User.TokenData.Token = result.Data.Token;
                }
            }
        }

        #endregion LOGIN

        /// <summary>
        /// 获取贡献列表
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<IEnumerable<ContributeInfoDto>, IEnumerable<ContributeInfoDto>>> GetContributeInfoList()
        {
            return await this.OnGet<IEnumerable<ContributeInfoDto>, IEnumerable<ContributeInfoDto>>(nameof(GetContributeInfoList));
        }

        private async Task<ResultData> OnGet(string rightUrl)
        {
            var res = await OnGetBase(rightUrl);
            if (res.IsError)
            {
                return res;
            }
            return Utools.ObjectConversion.JsonToObject<ResultData>(res.Data);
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
            return Utools.ObjectConversion.JsonToObject<ResultData<T>>(res.Data);
        }

        private async Task<ResultData<T, T2>> OnGet<T, T2>(string rightUrl)
        {
            var res = await OnGetBase(rightUrl);
            if (res.IsError)
            {
                return new ResultData<T, T2>
                {
                    Msg = res.Msg
                };
            }
            return Utools.ObjectConversion.JsonToObject<ResultData<T, T2>>(res.Data);
        }

        private async Task<ResultData<string>> OnGetBase(string urlRight)
        {
            ResultData<string> re = new();
            try
            {
                string url = BaseUrl + urlRight;

                using (var httpClient = new HttpClient())
                {
                    if (IsLogin)
                    {
                        //urlRight += $"?token={Token}";
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", User.TokenData.GetToken(JwtPwd));
                    }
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
            return Utools.ObjectConversion.JsonToObject<ResultData>(re.Data);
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
            return Utools.ObjectConversion.JsonToObject<ResultData<T>>(re.Data);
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
                    if (IsLogin)
                    {
                        //urlRight += $"?token={Token}";
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", User.TokenData.GetToken(JwtPwd));
                    }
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
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return new ResultData<string>
                        {
                            Msg = AppSetting.Instance.GetIlogger().GetStr("mess_LoginExpired"),
                        };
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
            return Newtonsoft.Json.JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.None,
        new Newtonsoft.Json.JsonSerializerSettings { ContractResolver = new JsonStringNullToEmpty() }
      );
        }
    }

    public enum ServiceCloudCmdType
    {
        /// <summary>
        /// 获取公开数据
        /// </summary>
        GetPvfCodeCloudPublicData
    }
}