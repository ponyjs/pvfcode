using AutoMapper;
using PvfCode;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.AdvertisingPosition;
using PvfCode.Dot.Desktop.Enums;
using PvfCodeApi.Models;
using PvfCodeApi.Models.Desktop;
using SqlSugar;
using System.Collections.Generic;
using System.Diagnostics;
using Utools;

namespace PvfCodeApi.Services
{
    /// <summary>
    /// PvfCode桌面端 api较少 使用一个业务类即可
    /// </summary>
    public class ServiceDesktop : Repository<Accounts>
    {
        private readonly IMapper Mapper;

        public ServiceDesktop(IMapper mapper)
        {
            Mapper = mapper;
        }

        /// <summary>
        /// 获取 PvfCode公开数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<PvfCodePublicCloudDataRes>> GetPvfCodeCloudPublicData()
        {
            ResultData<PvfCodePublicCloudDataRes> re = new ResultData<PvfCodePublicCloudDataRes>
            {
                Data = new PvfCodePublicCloudDataRes()
            };

            try
            {
                re.Data.TreeListComment = await GetTreelistCommentPublic();
                re.Data.CodeCompletionDataDtos = await this.ClientGetAllCodeCompletionDatas();
                re.Data.PvfCommentDtoList = await GetAllCommentDots();
            }
            catch (Exception ex)
            {
                re.Msg = "获取云端数据时发生故障：" + ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 获取 树列表注释 公开的
        /// </summary>
        /// <param name="userId">若没有传入则只获取公开的注释 </param>
        /// <returns></returns>
        public async Task<Dictionary<string, TreelistCommentRes>> GetTreelistCommentPublic(int? userId = null)
        {
            Dictionary<string, TreelistComment> result = new();

            var list = await base.Context.Queryable<TreelistComment>().Where(it => it.AdminAllowShare).ToListAsync();
            if (list == null)
            {
                list = new List<TreelistComment>();
            }
            foreach (var item in list)
            {
                if (!result.ContainsKey(item.FilePath))
                {
                    result.Add(item.FilePath, item);
                }
            }
            return Mapper.Map<Dictionary<string, TreelistCommentRes>>(result);
        }

        /// <summary>
        /// 添加树列表公开注释
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> AddTreelistComment(TreelistCommentRes dto)
        {
            ResultData re = new ResultData();
            try
            {
                TreelistComment data = Mapper.Map<TreelistComment>(dto);
                data.Create = DateTime.Now;

                await base.Context.Insertable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 添加注释
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ResultData> AddPvfComment(PvfCommentDto dto, int userId)
        {
            ResultData re = new();
            try
            {
                PvfComment data = Mapper.Map<PvfComment>(dto);
                //确认没有重复
                if (await base.Context.Queryable<PvfComment>().Where(it => it.Comment == dto.Comment
                && dto.PvfCommentType == dto.PvfCommentType
                && it.Section == dto.Section && dto.FileType == dto.FileType).AnyAsync())
                {
                    return re;
                }

                //data.Create = DateTime.Now;
                //data.UpdateTime = DateTime.Now;
                data.UserId = userId;
                data.IsShare = false;
                data.AdminIsRead = false;
                await base.Context.Insertable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        public async Task<ResultData<PvfCommentDto>> GetPvfComment(PvfCommentDtoRes res)
        {
            ResultData<PvfCommentDto> re = new();
            try
            {
                var sql = base.Context.Queryable<PvfComment>();
                res.Section = res.Section.Replace("/", "").Replace("[", "").Replace("]", "").Replace("`", "");
                var data = await sql.Clone()
                 .Where(it => it.FileType == res.FileType && it.Section == res.Section && it.PvfCommentType == res.PvfCommentType).FirstAsync();
                if (data == null)
                {
                    data = await sql.Clone()
                       .Where(it => it.FileType == res.FileType && it.Section == res.Section).FirstAsync();
                    if (data == null)
                    {
                        data = await sql.Clone().Where(it => it.Section == res.Section).FirstAsync();
                    }
                }
                if (data == null)
                {
                    re.Msg = "待翻译，请编辑完善!";
                    return re;
                }

                re.Data = Mapper.Map<PvfCommentDto>(data);
                //}
            }
            catch (Exception ex)
            {
                re.Msg = "Err:" + ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 获取所有注释
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<PvfComment>> GetAllComments()
        {
            var re = await base.Context.Queryable<PvfComment>().ToListAsync();
            if (re == null)
            {
                re = new();
            }
            return re;
        }

        public async Task<IEnumerable<PvfCommentDto>> GetAllCommentDots()
        {
            var re = await base.Context.Queryable<PvfComment>().ToListAsync();
            if (re == null)
            {
                re = new();
            }

            return this.Mapper.Map<IEnumerable<PvfCommentDto>>(re);
        }

        public async Task<bool> UpdatePvfComment(PvfComment pvfComment)
        {
            return await base.Context.Updateable(pvfComment).ExecuteCommandHasChangeAsync();
        }

        public async Task<bool> UpdatePvfComment(IEnumerable<PvfComment> pvfComment)
        {
            return await base.Context.Updateable(pvfComment.ToList()).ExecuteCommandHasChangeAsync();
        }

        public async Task<bool> DeletePvfComment(PvfComment pvfComment)
        {
            return await base.Context.Deleteable(pvfComment).ExecuteCommandHasChangeAsync();
        }

        public async Task<bool> DeletePvfComment(IEnumerable<PvfComment> pvfComments)
        {
            return await base.Context.Deleteable(pvfComments.ToList()).ExecuteCommandHasChangeAsync();
        }

        /// <summary>
        /// 获取未审核的
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<PvfComment>> GetNotShareComments()
        {
            var re = await base.Context.Queryable<PvfComment>().Where(it => it.IsShare == false).ToListAsync();
            if (re == null)
            {
                re = new();
            }
            return re;
        }

        /// <summary>
        /// 审核时 获取相同的翻译
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        public async Task<List<PvfComment>> GetTheSamePvfComments(PvfComment comment)
        {
            //var re = await base.Context.Queryable<PvfComment>()
            //    .Where(it => it.FileType == comment.FileType && it.Section == comment.Section && it.PvfCommentType == comment.PvfCommentType).ToListAsync();
            var re = await base.Context.Queryable<PvfComment>()
             .Where(it => it.Section == comment.Section && it.FileType == null).ToListAsync();

            var re2 = await base.Context.Queryable<PvfComment>()
                .Where(it => it.FileType == comment.FileType && it.Section == comment.Section && it.PvfCommentType == comment.PvfCommentType).ToListAsync();
            List<PvfComment> result = new List<PvfComment>();
            if (re != null)
            {
                result.AddRange(re);
            }
            if (re2 != null)
            {
                result.AddRange(re2);
            }

            return result;
        }

        public async Task<ResultData> CopyOlComment()
        {
            //this.CreateTables();
            //var olList = await base.Context.Queryable<OlPvfComment>().ToListAsync();
            //List<PvfComment> newList = new List<PvfComment>();
            //foreach (var item in olList)
            //{
            //    newList.Add(new PvfComment
            //    {
            //        AdminIsRead = true,
            //        Authors = item.By,
            //        Comment = item.CH,
            //        Section = item.EN,
            //        Create = item.DataTime,
            //        FileType = StringToFileType(item.Extension),
            //        IsShare = true,
            //    });
            //}
            //await this.Context.Insertable(newList).ExecuteCommandAsync();
            return null;
        }

        private PvfFileType? StringToFileType(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }
            text = text.Replace(".", "").ToLower();
            try
            {
                return (PvfFileType)Enum.Parse(typeof(PvfFileType), text);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 获取所有智能提示数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<CodeCompletionData>> GetCodeCompletionDatas()
        {
            return await base.Context.Queryable<CodeCompletionData>().Where(it => it.IsShare).ToListAsync();
        }

        /// <summary>
        /// 客户端获取所有智能提示数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<CodeCompletionDataDto>> ClientGetAllCodeCompletionDatas()
        {
            var list = await base.Context.Queryable<CodeCompletionData>().Where(it => it.IsShare).ToListAsync();

            return this.Mapper.Map<List<CodeCompletionDataDto>>(list);
        }

        /// <summary>
        /// 添加智能提示 数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> AddCodeCompletionData(CodeCompletionDataDto res, int userId)
        {
            ResultData re = new();
            try
            {
                CodeCompletionData data = this.Mapper.Map<CodeCompletionData>(res);
                data.Create = DateTime.Now;
                data.UserId = userId;
                data.IsShare = true;
                await this.Context.Insertable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 获取待审核的智能提示
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<CodeCompletionData>> GetNotShareCodeCompletionDataS()
        {
            var re = await base.Context.Queryable<CodeCompletionData>().Where(it => it.IsShare == false).ToListAsync();
            if (re == null)
            {
                re = new List<CodeCompletionData>();
            }
            return re;
        }

        public async Task<bool> DeleteCodeCompletionData(IEnumerable<CodeCompletionData> items)
        {
            return await base.Context.Deleteable(items.ToList()).ExecuteCommandHasChangeAsync();
        }

        public async Task<bool> DeleteCodeCompletionData(CodeCompletionData item)
        {
            return await base.Context.Deleteable(item).ExecuteCommandHasChangeAsync();
        }

        /// <summary>
        /// 共享宏
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResultData> ShareMacroData(MacroDataRes dto, int userId)
        {
            ResultData re = new();
            try
            {
                var data = this.Mapper.Map<MacroData>(dto);
                data.UserId = userId;
                data.Create = DateTime.Now;
                data.IsShare = true;
                await base.Context.Insertable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 删除宏
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public async Task<ResultData> DeleteMacroData(IEnumerable<MacroData> items)
        {
            ResultData re = new();
            try
            {
                await base.Context.Deleteable(items.ToList()).ExecuteCommandHasChangeAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 宏商店获取数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<IEnumerable<MacroDataDto>>> MacroStoreGetList(string baseUri, SearchMacroRes searchRes)
        {
            ResultData<IEnumerable<MacroDataDto>> re = new ResultData<IEnumerable<MacroDataDto>>();
            try
            {
                var data = await base.Context.Queryable<MacroData>().LeftJoin<Accounts>((A, B) => A.UserId == B.Uid)
                    .WhereIF(searchRes.MacroType != MacroType.所有宏, A => A.MacroType == searchRes.MacroType)
                    .WhereIF(!string.IsNullOrEmpty(searchRes.Keyword), A => A.Title.Contains(searchRes.Keyword) || A.Instructions.Contains(searchRes.Keyword))
                    .Where(A => A.IsShare)
                    .Select((A, B) => new MacroDataDto
                    {
                        Id = A.Id,
                        DetailedInstructions = A.DetailedInstructions,
                        Instructions = A.Instructions,
                        DownLoadNumber = A.DownLoadNumber,
                        MacroType = A.MacroType,
                        NickName = B.NickName,
                        Title = A.Title,
                        Avatar = B.InfoId.ToString(),
                        Create = A.Create,
                        IsShare = A.IsShare,
                    }).ToListAsync();

                if (data == null)
                {
                    data = new List<MacroDataDto>();
                }
                foreach (var item in data)
                {
                    item.Avatar = Appsetting.Instance.GetAvatar(baseUri, item.Avatar);
                }
                re.Data = data;
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 下载宏
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<MacroDataDto>> DownLoadMacroDataDto(int id)
        {
            //await Task.Delay(3000);
            ResultData<MacroDataDto> re = new ResultData<MacroDataDto>();
            var data = await base.Context.Queryable<MacroData>()
            .Where(A => A.IsShare)
            .Where(A => A.Id == id)
            .Select(A => new MacroDataDto
            {
                Id = A.Id,
                DetailedInstructions = A.DetailedInstructions,
                Instructions = A.Instructions,
                DownLoadNumber = A.DownLoadNumber,
                MacroType = A.MacroType,
                Data = A.Data,
                Title = A.Title,

                Create = A.Create,
                IsShare = A.IsShare,
            }).FirstAsync();
            if (data == null)
            {
                re.Msg = "下载失败，当前宏已删除！";
            }
            else
            {
                await base.Context.Updateable<MacroData>().SetColumns(it => new MacroData { DownLoadNumber = it.DownLoadNumber + 1 })
                    .Where(it => it.Id == id)
                    .ExecuteCommandAsync();
                re.Data = data;
            }
            return re;
        }

        /// <summary>
        /// 记录错误
        /// </summary>
        /// <param name="res"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResultData> DesktopErrorMessage(DesktopErrorMessageRes res, int userId)
        {
            try
            {
                await base.Context.Insertable(new DesktopErrorMessage
                {
                    Create = DateTime.Now,
                    Message = res.Message,
                    UserId = userId,
                    Version = res.Version,
                }).ExecuteCommandAsync();
            }
            catch (Exception)
            {
            }
            return new ResultData();
        }

        /// <summary>
        /// 添加书签
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResultData> AddBookMarkGroup(BookMarkGroupDto dto, int userId)
        {
            var data = this.Mapper.Map<BookMarkGroup>(dto);
            data.UserId = userId;
            return await this.AddStoreData(userId, new StoreListRes
            {
                Data = dto.Trees,
                Description = dto.Instructions,
                DetailedInstructions = dto.DetailedInstructions,
                Title = dto.Title,
                Type = StoreType.书签
                 ,
            });
            var olData = await base.Context.Queryable<BookMarkGroup>().Where(it => it.UserId == userId).FirstAsync();
            if (olData != null)
            {
                data.UpdateTime = DateTime.Now;
                data.Id = olData.Id;
                data.Create = olData.Create;
                data.UpdateTime = DateTime.Now;
                await base.Context.Updateable(data).IgnoreColumns(it => new { it.Create, it.DownLoadNumber }).ExecuteCommandAsync();
            }
            else
            {
                data.Create = DateTime.Now;
                await base.Context.Insertable(data).ExecuteCommandAsync();
            }
            return new ResultData();
        }

        public async Task<string> TestBookMark()
        {
            try
            {
                await base.Context.Deleteable<StoreList>().Where(it => it.Type == StoreType.书签).ExecuteCommandAsync();
                var olBookMarkGroups = await base.Context.Queryable<BookMarkGroup>().ToListAsync();
                foreach (var item in olBookMarkGroups)
                {
                    await this.AddBookMarkStoreData(new StoreList
                    {
                        Create = item.Create,
                        Data = item.Trees,
                        Description = item.Instructions,
                        DetailedInstructions = item.DetailedInstructions,
                        DownLoadNumber = item.DownLoadNumber,
                        Title = item.Title,
                        UpdateTime = item.UpdateTime,
                        UserId = item.UserId,
                        Type = StoreType.书签
                    });
                }
                return "Ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 书签商店获取数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<IEnumerable<BookMarkGroupDto>>> BookMarkStoreGetList(string keyWord, string baseUri)
        {
            ResultData<IEnumerable<BookMarkGroupDto>> re = new ResultData<IEnumerable<BookMarkGroupDto>>();
            var list = await base.Context.Queryable<BookMarkGroup>().LeftJoin<Accounts>((A, B) => A.UserId == B.Uid)
                  .WhereIF(!string.IsNullOrEmpty(keyWord), A => A.Title.Contains(keyWord) || A.Instructions.Contains(keyWord) || A.DetailedInstructions.Contains(keyWord))
               .OrderBy(A => A.DownLoadNumber, SqlSugar.OrderByType.Desc)
                  .Select((A, B) => new BookMarkGroupDto
                  {
                      Create = A.Create,
                      DetailedInstructions = A.Instructions,
                      DownLoadNumber = A.DownLoadNumber,
                      Id = A.Id,
                      Instructions = A.Instructions,
                      IsShare = A.IsShare,
                      Money = A.Money,
                      Title = A.Title,
                      //Trees = A.Trees,
                      UpdateTime = A.UpdateTime,
                      Avatar = B.InfoId.ToString(),
                      NickName = B.NickName,
                  })

                  .ToListAsync();
            if (list == null)
            {
                list = new();
            }
            foreach (var item in list)
            {
                item.Avatar = Appsetting.Instance.GetAvatar(baseUri, item.Avatar);
            }
            re.Data = list;
            return re;
        }

        /// <summary>
        /// 获取书签预览信息
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<BookMarkGroupDto>> GetPreviewBookMarkData(int id)
        {
            ResultData<BookMarkGroupDto> re = new ResultData<BookMarkGroupDto>();
            var data = await base.Context.Queryable<BookMarkGroup>().Where(it => it.Id == id).FirstAsync();
            if (data == null)
            {
                re.Msg = "找不到此书签！";
            }
            else
            {
                //清除路径信息
                foreach (var item in data.Trees.Values)
                {
                    if (item.IsFile)
                    {
                        item.FilePath = null;
                    }
                    else
                    {
                        if (item.HaveChildren())
                        {
                            ClearBookMarkFilePath(item.Children.Values);
                        }
                    }
                }

                re.Data = this.Mapper.Map<BookMarkGroupDto>(data);
            }
            return re;
        }

        private void ClearBookMarkFilePath(IEnumerable<BookMarkDto> values)
        {
            foreach (var item in values)
            {
                if (item.IsFile)
                {
                    item.FilePath = null;
                }
                else
                {
                    if (item.HaveChildren())
                    {
                        ClearBookMarkFilePath(item.Children.Values);
                    }
                }
            }
        }

        /// <summary>
        /// 下载书签
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<BookMarkGroupDto>> DownLoadBookMark(int id)
        {
            ResultData<BookMarkGroupDto> re = new ResultData<BookMarkGroupDto>();
            var data = await base.Context.Queryable<BookMarkGroup>().Where(it => it.Id == id).FirstAsync();
            if (data == null)
            {
                re.Msg = "找不到此书签！";
            }
            else
            {
                base.Context.Updateable<BookMarkGroup>().SetColumns(it => new BookMarkGroup() { DownLoadNumber = it.DownLoadNumber + 1 })
                    .Where(it => it.Id == id)
                    .ExecuteCommand();
                re.Data = this.Mapper.Map<BookMarkGroupDto>(data);
            }
            return re;
        }

        public async Task<ResultData> UploadScriptFileContentFormatting(ScriptFileContentFormattingRes res, int userId)
        {
            try
            {
                var data = this.Mapper.Map<ScriptFileContentFormatting>(res);
                await base.Context.Deleteable<ScriptFileContentFormatting>().Where(it => it.UserId == userId).ExecuteCommandAsync();
                data.UploadTime = DateTime.Now;
                data.UserId = userId;
                await base.Context.Insertable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                return new ResultData() { Msg = ex.Message };
            }
            return new ResultData();
        }

        #region 新版商店

        /// <summary>
        /// 获取商店数据列表
        /// </summary>
        /// <param name="queryData"></param>
        /// <returns></returns>
        public async Task<ResultData<List<StoreListDto>>> GetStoreListData(GetStoreListQueryData queryData, string baseUri)
        {
            ResultData<List<StoreListDto>> re = new();
            re.Data = await base.Context.Queryable<StoreList>().LeftJoin<Accounts>((A, B) => A.UserId == B.Uid)
                     .WhereIF(!string.IsNullOrEmpty(queryData.Keyword), A => A.Title.Contains(queryData.Keyword) || A.Description.Contains(queryData.Keyword) || A.DetailedInstructions.Contains(queryData.Keyword))
                     .Where(A => A.Type == queryData.Type)
                     .OrderBy(A => A.DownLoadNumber, SqlSugar.OrderByType.Desc)
                       .Select((A, B) => new StoreListDto
                       {
                           Create = A.Create,
                           DetailedInstructions = A.DetailedInstructions,
                           DownLoadNumber = A.DownLoadNumber,
                           Id = A.Id,
                           Description = A.Description,
                           Title = A.Title,
                           //Data = A.Data,
                           UpdateTime = A.UpdateTime,
                           Avatar = B.InfoId.ToString(),
                           NickName = B.NickName,
                           MacroType = A.MacroType,
                           Type = A.Type,
                           UserId = A.UserId
                       })
                       .ToListAsync();

            if (re.Data == null)
            {
                re.Data = new();
            }
            foreach (var item in re.Data)
            {
                item.Avatar = Appsetting.Instance.GetAvatar(baseUri, item.Avatar);
            }
            return re;
        }

        /// <summary>
        /// 获取单个的商店数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<StoreListDto>> GetStoreData(int id)
        {
            ResultData<StoreListDto> re = new ResultData<StoreListDto>();
            var data = await base.Context.Queryable<StoreList>().Where(it => it.Id == id).FirstAsync();
            if (data != null)
            {
                //修复下载次数不增加的问题
                await base.Context.Updateable<StoreList>().SetColumns(it => new StoreList() { DownLoadNumber = it.DownLoadNumber + 1 }).Where(it => it.Id == data.Id).ExecuteCommandAsync();
                re.Data = this.Mapper.Map<StoreListDto>(data);
            }
            return re;
        }

        /// <summary>
        /// 获取商店预览数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<StoreListDto>> GetPreviewStoreData(int id)
        {
            ResultData<StoreListDto> re = new ResultData<StoreListDto>();
            var data = await base.Context.Queryable<StoreList>().Where(it => it.Id == id).FirstAsync();
            if (data != null)
            {
                re.Data = this.Mapper.Map<StoreListDto>(data);
            }
            ///要如何处理数据这里处理后再返回
            return re;
        }

        /// <summary>
        /// 添加商店数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> AddStoreData(int userId, StoreListRes res)
        {
            ResultData re = new();
            try
            {
                var data = this.Mapper.Map<StoreList>(res);
                data.Create = DateTime.Now;
                data.UserId = userId;
                base.Context.Insertable(data);
                switch (res.Type)
                {
                    case StoreType.书签:
                        return await AddBookMarkStoreData(data);

                    case StoreType.宏:
                        return await AddMacroStoreDatas(data);

                    case StoreType.文件资源管理器注释:
                        break;

                    case StoreType.脚本文件标签翻译:
                        break;
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 批量保存 单个用户的 商店共享数据
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="storeListRes"></param>
        /// <returns></returns>
        public async Task<ResultData> UploadStoreDataList(int userId, List<StoreListRes> storeListRes)
        {
            ResultData re = new ResultData();
            re.Msg = userId.ToString();

            try
            {
                var datas = this.Mapper.Map<List<StoreList>>(storeListRes);
                foreach (var item in datas)
                {
                    item.UserId = userId;
                    item.UpdateTime = DateTime.Now;
                    item.Create = DateTime.Now;
                }
                List<StoreType> types = storeListRes.Select(it => it.Type).ToList();

                var olDatas = await base.Context.Queryable<StoreList>().Where(it => it.UserId == userId)
                      .Where(it => types.Contains(it.Type)).ToListAsync();

                foreach (var item in olDatas)
                {
                    var dt = datas.Find(it => it.Type == item.Type);
                    if (dt != null)
                    {
                        dt.DownLoadNumber = item.DownLoadNumber;
                        dt.Create = item.Create;
                        dt.UserId = userId;
                        dt.UpdateTime = DateTime.Now;
                    }
                }

                await base.Context.Deleteable(olDatas).ExecuteCommandAsync();
                await base.Context.Insertable(datas).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 添加商店数据
        /// </summary>
        /// <param name="storeList"></param>
        /// <returns></returns>
        private async Task<ResultData> AddBookMarkStoreData(StoreList storeList)
        {
            var data = await base.Context.Queryable<StoreList>().Where(it => it.UserId == storeList.UserId).FirstAsync();
            if (data != null)
            {
                //删除旧数据
                await base.Context.Deleteable<StoreList>().Where(it => it.UserId == storeList.UserId && it.Type == StoreType.书签).ExecuteCommandAsync();
                storeList.Create = data.Create;
            }
            await base.Context.Insertable(storeList).ExecuteCommandAsync();
            return new ResultData();
        }

        private async Task<ResultData> AddMacroStoreDatas(StoreList storeList)
        {
            storeList.UpdateTime = DateTime.Now;
            await base.Context.Insertable(storeList).ExecuteCommandAsync();
            return new ResultData();
        }

        /// <summary>
        /// 删除商店数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData> DeleteStoreData(int id)
        {
            ResultData re = new ResultData();
            try
            {
                if (!await base.Context.Deleteable<StoreList>().Where(it => it.Id == id).ExecuteCommandHasChangeAsync())
                {
                    re.Msg = "删除失败，请重试！";
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        #endregion 新版商店

        #region 账户云备份

        //上传账户云备份
        public async Task<ResultData> UploadAccountCloudBackup(int userId, AccountCloudBackupDto res)
        {
            ResultData re = new ResultData();
            try
            {
                var data = this.Mapper.Map<AccountCloudBackup>(res);
                data.UserId = userId;

                data.UpdateTime = DateTime.Now;
                var olData = await base.Context.Queryable<AccountCloudBackup>().Where(it => it.UserId == userId).FirstAsync();
                if (olData != null)
                {
                    if (data.TreeListComment.AllowBackUp) data.TreeListComment.BackUpTime = DateTime.Now; else olData.TreeListComment.AllowBackUp = false;
                    if (data.SectionComment.AllowBackUp) data.SectionComment.BackUpTime = DateTime.Now; else olData.SectionComment.AllowBackUp = false;
                    if (data.BookMark.AllowBackUp) data.BookMark.BackUpTime = DateTime.Now; else olData.BookMark.AllowBackUp = false;
                    if (data.ItemCodeHoverConfig.AllowBackUp) data.ItemCodeHoverConfig.BackUpTime = DateTime.Now; else olData.ItemCodeHoverConfig.AllowBackUp = false;
                    if (data.AppSetting.AllowBackUp) data.AppSetting.BackUpTime = DateTime.Now; else olData.AppSetting.AllowBackUp = false;

                    data.Id = olData.Id;

                    //等待 sqlsugar官方更新
                    await base.Context.Updateable<AccountCloudBackup>()
                        .SetColumnsIF(data.TreeListComment.AllowBackUp, it => it.TreeListComment == data.TreeListComment)
                         .SetColumnsIF(!data.TreeListComment.AllowBackUp, it => it.TreeListComment == olData.TreeListComment)
                        .SetColumnsIF(data.SectionComment.AllowBackUp, it => it.SectionComment == data.SectionComment)
                        .SetColumnsIF(!data.SectionComment.AllowBackUp, it => it.SectionComment == olData.SectionComment)

                        .SetColumnsIF(data.BookMark.AllowBackUp, it => it.BookMark == data.BookMark)
                        .SetColumnsIF(!data.BookMark.AllowBackUp, it => it.BookMark == olData.BookMark)

                        .SetColumnsIF(data.ItemCodeHoverConfig.AllowBackUp, it => it.ItemCodeHoverConfig == data.ItemCodeHoverConfig)
                        .SetColumnsIF(!data.ItemCodeHoverConfig.AllowBackUp, it => it.ItemCodeHoverConfig == olData.ItemCodeHoverConfig)

                        .SetColumnsIF(data.AppSetting.AllowBackUp, it => it.AppSetting == data.AppSetting)
                        .SetColumnsIF(!data.AppSetting.AllowBackUp, it => it.AppSetting == olData.AppSetting)

                  .SetColumns(it => it.UpdateTime == DateTime.Now)
                        .Where(it => it.Id == olData.Id)
                    .ExecuteCommandAsync();

                    //await base.Context.Updateable(data).IgnoreColumns(ignoreAllNullColumns: true, ignoreAllDefaultValue: true).ExecuteCommandAsync();
                }
                else
                {
                    await base.Context.Insertable(data).ExecuteCommandAsync();
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        public async Task<ResultData<AccountCloudBackupDto>> GetAccountCloudBackup(int userId)
        {
            //获取账户云备份
            ResultData<AccountCloudBackupDto> re = new ResultData<AccountCloudBackupDto>();
            try
            {
                var data = await base.Context.Queryable<AccountCloudBackup>().Where(it => it.UserId == userId).FirstAsync();
                if (data != null)
                {
                    re.Data = this.Mapper.Map<AccountCloudBackupDto>(data);
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        #endregion 账户云备份

        #region 广告

        //添加广告
        public async Task<ResultData> AddAdvert(AdvertisingPositionInfoDto res)
        {
            ResultData re = new ResultData();
            try
            {
                //添加广告
                var data = this.Mapper.Map<AdvertisingPositionInfo>(res);
                data.Create = DateTime.Now;
                data.ReleaseDate = DateTime.Now;
                await base.Context.Insertable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 获取广告
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData<AdvertisingPositionInfoDto>> GetAdvert(int id)
        {
            ResultData<AdvertisingPositionInfoDto> re = new ResultData<AdvertisingPositionInfoDto>();
            try
            {
                var data = await base.Context.Queryable<AdvertisingPositionInfo>().Where(it => it.Id == id).FirstAsync();
                if (data != null)
                {
                    re.Data = this.Mapper.Map<AdvertisingPositionInfoDto>(data);
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 获取广告列表
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<List<AdvertisingPositionInfoDto>>> GetAdvertList()
        {
            ResultData<List<AdvertisingPositionInfoDto>> re = new ResultData<List<AdvertisingPositionInfoDto>>();
            try
            {
                var data = await base.Context.Queryable<AdvertisingPositionInfo>()
                    .Where(it => it.OverTime > DateTime.Now)
                    .OrderBy(it => it.Sort, OrderByType.Desc)
                    .OrderBy(it => it.Create, OrderByType.Asc)
                    .ToListAsync();

                if (data != null)
                {
                    Random rng = new Random();
                    data = data.OrderBy(x => rng.Next()).ToList(); // 打乱列表

                    re.Data = this.Mapper.Map<List<AdvertisingPositionInfoDto>>(data);
                }

                if (re.Data == null || !re.Data.Any())
                {
                    re.Data = new List<PvfCode.Dot.Desktop.AdvertisingPosition.AdvertisingPositionInfoDto>();

                    for (int i = 0; i < 6; i++)
                    {
                        re.Data.Add(new PvfCode.Dot.Desktop.AdvertisingPosition.AdvertisingPositionInfoDto()
                        {
                            Title = "广告位招租 联系QQ：812143836",
                            Url = "tencent://message/?uin=812143836&Site=&Menu=yes"
                        });
                    }
                }
                else
                {
                    if (6 - re.Data.Count > 0)
                    {
                        var len = re.Data.Count;
                        for (int i = 0; i < 6 - len; i++)
                        {
                            re.Data.Add(new PvfCode.Dot.Desktop.AdvertisingPosition.AdvertisingPositionInfoDto()
                            {
                                Title = "广告位招租 联系QQ：812143836",
                                Url = "tencent://message/?uin=812143836&Site=&Menu=yes"
                            });
                        }
                    }
                    else
                    {
                        re.Data.Add(new PvfCode.Dot.Desktop.AdvertisingPosition.AdvertisingPositionInfoDto()
                        {
                            Title = "广告位招租 联系QQ：812143836",
                            Url = "tencent://message/?uin=812143836&Site=&Menu=yes"
                        });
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
        /// 删除广告
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResultData> DeleteAdvert(int id)
        {
            ResultData re = new ResultData();
            try
            {
                await base.Context.Deleteable<AdvertisingPositionInfo>().Where(it => it.Id == id).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 修改广告
        /// </summary>
        /// <param name="res"></param>
        /// <returns></returns>
        public async Task<ResultData> UpdateAdvert(AdvertisingPositionInfoDto res)
        {
            ResultData re = new ResultData();
            try
            {
                var data = this.Mapper.Map<AdvertisingPositionInfo>(res);
                await base.Context.Updateable(data).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        #endregion 广告

        #region pvfUtility桌面端访问记录

        //添加pvfUtility桌面端访问记录
        public async Task<ResultData> AddPvfUtilityDeskTopAccessRecord(string? ip, string? mac, int userId)
        {
            ResultData re = new ResultData();
            try
            {
                DeskTopAccessRecord res = new DeskTopAccessRecord()
                {
                    IP = ip,
                    Mac = mac,
                    UseId = userId,
                    Create = DateTime.Now
                };
                //添加pvfUtility桌面端访问记录

                await base.Context.Insertable(res).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return re;
        }

        #endregion pvfUtility桌面端访问记录

        #region 贡献列表

        //获取贡献列表
        public async Task<ResultData<List<ContributeInfoDto>>> GetContributionList()
        {
            ResultData<List<ContributeInfoDto>> re = new ResultData<List<ContributeInfoDto>>();
            try
            {
                var data = await base.Context.Queryable<ContributeInfo>().ToListAsync();
                if (data != null)
                {
                    re.Data = this.Mapper.Map<List<ContributeInfoDto>>(data);
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return re;
        }

        //获取赞助列表
        public async Task<ResultData<List<SponsorInfoDto>>> GetSponsorList()
        {
            ResultData<List<SponsorInfoDto>> re = new ResultData<List<SponsorInfoDto>>();
            try
            {
                var data = await base.Context.Queryable<SponsorInfo>().ToListAsync();
                if (data != null)
                {
                    re.Data = this.Mapper.Map<List<SponsorInfoDto>>(data);
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return re;
        }

        #endregion 贡献列表

        //获取今日访问总数
        public async Task<ResultData<int>> GetTodayAccessCount(DateTime date)
        {
            ResultData<int> re = new ResultData<int>();
            try
            {
                var data = await base.Context.Queryable<DeskTopAccessRecord>().Where(it => it.Create.Date == date).CountAsync();
                re.Data = data;
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return re;
        }
    }
}