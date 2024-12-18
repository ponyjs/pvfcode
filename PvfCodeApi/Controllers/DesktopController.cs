using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.AdvertisingPosition;
using PvfCode.Dot.Desktop.interfaces;
using PvfCodeApi.JWTAuthManagement;
using PvfCodeApi.Models.Desktop;
using PvfCodeApi.Services;
using System.IdentityModel.Tokens.Jwt;

namespace PvfCodeApi.Controllers
{
    /// <summary>
    /// PvfCode客户端API
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class DesktopController : ApiControllerBase
    {
        private readonly ServiceDesktop Service;
        private readonly IMapper Mapper;
        private readonly ServiceAccount UserService;
        private const string JwtPwd = "45-069-dspfg;lfghfgh2fg2h+6fg2h6f2sdf";

        private readonly IConfiguration _configuration;
        private readonly JwtSecurityTokenHandler _jwtSecurityTokenHandler;
        private readonly TokenHelper _tokenHelper;

        public DesktopController(ServiceDesktop serviceDesktop, IMapper mapper, ServiceAccount serviceAccount, IConfiguration configuration, JwtSecurityTokenHandler jwtSecurityTokenHandler, TokenHelper tokenHelper)
        {
            this.Mapper = mapper;
            Service = serviceDesktop;
            UserService = serviceAccount;

            _configuration = configuration;
            _jwtSecurityTokenHandler = jwtSecurityTokenHandler;
            _tokenHelper = tokenHelper;
        }

        [HttpPost(nameof(Login))]
        public async Task<IActionResult> Login(LoginAccountRes dto)
        {
            var userService = new ServiceAccount(this.Mapper);
            var re = await userService.Login(dto, this.Request.GetBaseUri());
            if (re.IsError)
            {
                return Ok(re);
            }

            var token = _tokenHelper.CreateJwtToken(re.Data);

            re.Data.TokenData = new TokenResultDot
            {
                Token = token
            };
            re.Data.UserId = -1;

            re.Data.TokenData.Token = Utools.StrHelper.TextEncrypt(re.Data.TokenData.Token, JwtPwd);
            return Ok(re);
        }

        [HttpPost(nameof(RefreshToken))]
        [Authorize]
        public async Task<ResultData<TokenResultDot>> RefreshToken(RefreshTokenRes res)
        {
            ResultData<TokenResultDot> result = new ResultData<TokenResultDot>()
            {
                Data = new TokenResultDot()
            };
            try
            {
                if (string.IsNullOrEmpty(res.Token))
                {
                    result.Msg = "请携带TOKEN！";
                    return result;
                }
                LoginResultDto u = null;
                try
                {
                    u = _tokenHelper.GetToken(res.Token);
                }
                catch (Exception ex)
                {
                    result.Msg = "这里";
                    return result;
                }
                var user = await new ServiceAccount(this.Mapper).TokenLogin(u.UserId, this.Request.GetBaseUri());
                if (user == null)
                {
                    result.Msg = "登录状态已失效，请重新登录！";
                }
                var token = _tokenHelper.CreateJwtToken(user);
                TokenResultDot tokenResultDot = new TokenResultDot
                {
                    Token = token
                };
                result.Data.Token = Utools.StrHelper.TextEncrypt(token, JwtPwd);
            }
            catch (Exception ex)
            {
                result.Msg = ex.Message;
            }
            return result;
        }

        [HttpPost(nameof(Registered))]
        public async Task<ResultData> Registered(RegIsteredAccountRes res)
        {
            var userService = new ServiceAccount(this.Mapper);
            return await userService.Registered(res);
        }

        [HttpPost(nameof(ForgetPassword))]
        public async Task<ResultData> ForgetPassword(RegIsteredAccountRes res)
        {
            var userService = new ServiceAccount(this.Mapper);
            return await userService.ForgetPassword(res);
        }

        /// <summary>
        /// 获取云端公开数据
        /// </summary>
        /// <returns></returns>
        [HttpGet(nameof(GetPvfCodeCloudPublicData))]
        public async Task<ResultData<PvfCodePublicCloudDataRes>> GetPvfCodeCloudPublicData()
        {
            return await new ServiceDesktop(this.Mapper).GetPvfCodeCloudPublicData();
            //return await Service.GetPvfCodeCloudPublicData();
        }

        [HttpPost]
        [Route("AddTreelistComment")]
        public async Task<ResultData> AddTreelistComment([FromBody] TreelistCommentRes dto)
        {
            return await new ServiceDesktop(this.Mapper).AddTreelistComment(dto);
        }

        [HttpGet(nameof(CreateTables))]
        public string CreateTables()
        {
            return Service.CreateTables();
        }

        [HttpPost]
        [Route(nameof(AddPvfComment))]
        public async Task<ResultData> AddPvfComment(PvfCommentDto dto)
        {
            return await new ServiceDesktop(this.Mapper).AddPvfComment(dto, this.UserId);
        }

        [HttpPost]
        [Route(nameof(GetPvfComment))]
        public async Task<ResultData<PvfCommentDto>> GetPvfComment(PvfCommentDtoRes dto)
        {
            return await new ServiceDesktop(this.Mapper).GetPvfComment(dto); ;
            //return await Service.GetPvfComment(dto);
        }

        [HttpPost(nameof(SaveUserInfo))]
        [Authorize]
        public async Task<ResultData> SaveUserInfo(EditUserInfoRes res)
        {
            return await new ServiceAccount(this.Mapper).SaveUserInfo(res, this.UserId);
        }

        [HttpPost(nameof(ShareMacroData))]
        public async Task<ResultData> ShareMacroData(MacroDataRes res)
        {
            return await new ServiceDesktop(this.Mapper).ShareMacroData(res, this.UserId);
        }

        /// <summary>
        /// 宏商店 获取信息
        /// </summary>
        /// <returns></returns>
        [HttpPost(nameof(MacroStoreGetList))]
        public async Task<ResultData<IEnumerable<MacroDataDto>>> MacroStoreGetList(SearchMacroRes searchRes)
        {
            //await Task.Delay(3000);
            return await new ServiceDesktop(this.Mapper).MacroStoreGetList(this.Request.GetBaseUri(), searchRes);
        }

        /// <summary>
        /// 下载宏
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet(nameof(DownLoadMacroDataDto))]
        [Authorize]
        public async Task<ResultData<MacroDataDto>> DownLoadMacroDataDto(int id)
        {
            return await new ServiceDesktop(this.Mapper).DownLoadMacroDataDto(id);
        }

        [HttpPost(nameof(AddCodeCompletionData))]
        public async Task<ResultData> AddCodeCompletionData(CodeCompletionDataDto res)
        {
            return await new ServiceDesktop(this.Mapper).AddCodeCompletionData(res, this.UserId);
        }

        [HttpPost(nameof(DesktopErrorMessage))]
        public async Task<ResultData> DesktopErrorMessage(DesktopErrorMessageRes res)
        {
            return await new ServiceDesktop(this.Mapper).DesktopErrorMessage(res, this.UserId);
        }

        [Authorize]
        [HttpPost(nameof(AddBookMarkGroup))]
        public async Task<ResultData> AddBookMarkGroup(BookMarkGroupDto dto)
        {
            return await new ServiceDesktop(this.Mapper).AddBookMarkGroup(dto, this.UserId);
        }

        [HttpGet(nameof(BookMarkStoreGetList))]
        public async Task<ResultData<IEnumerable<BookMarkGroupDto>>> BookMarkStoreGetList(string? keyWord = null)
        {
            return await new ServiceDesktop(this.Mapper).BookMarkStoreGetList(keyWord, this.Request.GetBaseUri());
        }

        [HttpGet(nameof(GetPreviewBookMarkData))]
        public async Task<ResultData<BookMarkGroupDto>> GetPreviewBookMarkData(int id)
        {
            return await new ServiceDesktop(this.Mapper).GetPreviewBookMarkData(id);
        }

        /// <summary>
        /// 下载书签
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Authorize]
        [HttpGet(nameof(DownLoadBookMark))]
        public async Task<ResultData<BookMarkGroupDto>> DownLoadBookMark(int id)
        {
            return await new ServiceDesktop(this.Mapper).DownLoadBookMark(id);
        }

        //[Authorize]
        [HttpPost(nameof(UploadDiskScriptFileContentFormatting))]
        public async Task<ResultData> UploadDiskScriptFileContentFormatting(ScriptFileContentFormattingRes res)
        {
            return await new ServiceDesktop(this.Mapper).UploadScriptFileContentFormatting(res, this.UserId);
        }

        #region 新版商店

        /// <summary>
        /// 获取商店数据列表
        /// </summary>
        /// <param name="queryData"></param>
        /// <returns></returns>
        [HttpPost(nameof(GetStoreListData))]
        public async Task<ResultData<List<StoreListDto>>> GetStoreListData(GetStoreListQueryData queryData)
        {
            return await new ServiceDesktop(this.Mapper).GetStoreListData(queryData, this.Request.GetBaseUri());
        }

        /// <summary>
        /// 获取商店单个数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet(nameof(GetStoreData))]
        [Authorize]
        public async Task<ResultData<StoreListDto>> GetStoreData(int id)
        {
            return await new ServiceDesktop(this.Mapper).GetStoreData(id);
        }

        /// <summary>
        /// 获取商店预览数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet(nameof(GetPreviewStoreData))]
        public async Task<ResultData<StoreListDto>> GetPreviewStoreData(int id)
        {
            return await new ServiceDesktop(this.Mapper).GetPreviewStoreData(id);
        }

        [HttpPost(nameof(AddStoreData))]
        [Authorize]
        public async Task<ResultData> AddStoreData(StoreListRes res)
        {
            return await new ServiceDesktop(this.Mapper).AddStoreData(this.UserId, res);
        }

        //批量上传数据到商店
        [HttpPost(nameof(UploadStoreListDatas))]
        [Authorize]
        public async Task<ResultData> UploadStoreListDatas(List<StoreListRes> resList)
        {
            return await new ServiceDesktop(this.Mapper).UploadStoreDataList(this.UserId, resList);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet(nameof(DeleteStoreData))]
        public async Task<ResultData> DeleteStoreData(int id)
        {
            return await new ServiceDesktop(this.Mapper).DeleteStoreData(id);
        }

        #endregion 新版商店

        #region 账户云备份

        //上传账户云备份
        [HttpPost(nameof(UploadAccountCloudBackup))]
        [Authorize]
        public async Task<ResultData> UploadAccountCloudBackup(AccountCloudBackupDto res)
        {
            return await new ServiceDesktop(this.Mapper).UploadAccountCloudBackup(this.UserId, res);
        }

        //获取账户云备份
        [HttpGet(nameof(GetAccountCloudBackup))]
        [Authorize]
        public async Task<ResultData<AccountCloudBackupDto>> GetAccountCloudBackup()
        {
            return await new ServiceDesktop(this.Mapper).GetAccountCloudBackup(this.UserId);
        }

        #endregion 账户云备份

        #region 广告位

        //添加广告
        [Authorize(Roles = "Admin")]
        [HttpPost(nameof(AddAdvert))]
        public async Task<ResultData> AddAdvert(AdvertisingPositionInfoDto res)
        {
            return await new ServiceDesktop(this.Mapper).AddAdvert(res);
        }

        //获取广告
        [Authorize(Roles = "Admin")]
        [HttpGet(nameof(GetAdvert))]
        public async Task<ResultData<AdvertisingPositionInfoDto>> GetAdvert(int id)
        {
            return await new ServiceDesktop(this.Mapper).GetAdvert(id);
        }

        //获取广告列表
        [Authorize(Roles = "Admin")]
        [HttpGet(nameof(GetAdvertList))]
        public async Task<ResultData<List<AdvertisingPositionInfoDto>>> GetAdvertList()
        {
            return await new ServiceDesktop(this.Mapper).GetAdvertList();
        }

        //删除广告
        [Authorize(Roles = "Admin")]
        [HttpGet(nameof(DeleteAdvert))]
        public async Task<ResultData> DeleteAdvert(int id)
        {
            return await new ServiceDesktop(this.Mapper).DeleteAdvert(id);
        }

        //修改广告
        [Authorize(Roles = "Admin")]
        [HttpPost(nameof(UpdateAdvert))]
        public async Task<ResultData> UpdateAdvert(AdvertisingPositionInfoDto res)
        {
            return await new ServiceDesktop(this.Mapper).UpdateAdvert(res);
        }

        #endregion 广告位

        [HttpGet(nameof(GetAllComment))]
        public async Task<ResultData<IEnumerable<PvfComment>>> GetAllComment()
        {
            ResultData<IEnumerable<PvfComment>> re = new ResultData<IEnumerable<PvfComment>>()
            {
                Data = await new ServiceDesktop(this.Mapper).GetAllComments()
            };
            return re;
        }

        /// <summary>
        /// 获取贡献列表
        /// </summary>
        /// <returns></returns>
        [HttpGet(nameof(GetContributeInfoList))]
        public async Task<ResultData<IEnumerable<IContributeInfo>, IEnumerable<IContributeInfo>>> GetContributeInfoList()
        {
           
            return new ResultData<IEnumerable<IContributeInfo>, IEnumerable<IContributeInfo>>
            {
                Data = (await new ServiceDesktop(this.Mapper).GetContributionList()).Data
                ,
                Data2 = (await new ServiceDesktop(this.Mapper).GetSponsorList()).Data
            };
        }

        /// <summary>
        /// 迁移书签商店数据
        /// </summary>
        /// <returns></returns>
        [HttpGet(nameof(TestBookMark))]
        public async Task<string> TestBookMark()
        {
            return "";
            return await this.Service.TestBookMark();
        }
    }
}