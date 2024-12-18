using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using SqlSugar;
using Microsoft.Data.Sqlite;

namespace PvfCode
{
    /// <summary>
    /// PVF标签翻译服务
    /// </summary>
    public class ServicePvfTabComment
    {
        public static string DbPath = AppSetting.AppBasePath + @"\PvfTabComments.bin";
        private static ServicePvfTabComment _Instance;

        public static ServicePvfTabComment Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new();
                    _Instance.CreateTab();
                }

                return _Instance;
            }
        }

        private SqlSugarClient Db
        {
            get
            {
                string ConnectionString = @"DataSource=" + DbPath;
                //创建数据库对象
                return new SqlSugarClient(new ConnectionConfig()
                {
                    ConnectionString = ConnectionString,
                    DbType = DbType.Sqlite,
                    IsAutoCloseConnection = true
                });
            }
        }

        public void CreateTab()
        {
            try
            {
                var db = this.Db;
                db.CodeFirst.InitTables(typeof(PvfCommentDto));
            }
            catch (Exception ex)
            {
                AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CreatePvfError"), ex.Message));
            }
        }

        public bool TabAny()
        {
            return Db.DbMaintenance.IsAnyTable("pvf_comment", false);//验证表名是否缓存不走缓存
        }

        public async Task AddRagned(List<PvfCommentDto> list)
        {
            await this.Db.Insertable(list).ExecuteCommandAsync();
        }

        public async Task<int> Count()
        {
            return await this.Db.Queryable<PvfCommentDto>().CountAsync();
        }

        public async Task<ResultData<List<PvfCommentDto>>> GetList()
        {
            try
            {
                return new ResultData<List<PvfCommentDto>>
                {
                    Data = await this.Db.Queryable<PvfCommentDto>().ToListAsync()
                };
            }
            catch (Exception ex)
            {
                return new ResultData<List<PvfCommentDto>>
                {
                    Msg = ex.Message,
                };
            }
        }

        public async Task<ResultData<PvfCommentDto>> GetPvfComment(PvfCommentDtoRes res)
        {
            ResultData<PvfCommentDto> re = new();
            try
            {
                var sql = this.Db.Queryable<PvfCommentDto>();
                res.Section = res.Section.Replace("/", "").Replace("[", "").Replace("]", "").Replace("`", "");
                var data = await sql.Clone()
                 .Where(it => it.FileType == res.FileType && it.Section == res.Section && it.PvfCommentType == res.PvfCommentType).FirstAsync();
                if (data == null)
                {
                    data = await sql.Clone()
                          .Where(it => it.PvfCommentType == res.PvfCommentType && it.Section == res.Section).FirstAsync();
                    if (data == null)
                    {
                        data = await sql.Clone()
.Where(it => it.FileType == res.FileType && it.Section == res.Section).FirstAsync();
                        if (data == null)
                        {
                            data = await sql.Clone().Where(it => it.Section == res.Section).FirstAsync();
                        }
                    }
                }
                if (data == null)
                {
                    re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_ToTranslate");
                    return re;
                }

                re.Data = data;
                //}
            }
            catch (Exception ex)
            {
                re.Msg = "Err:" + ex.Message;
            }
            return re;
        }

        public async Task<ResultData> AddComment(PvfCommentDto dto)
        {
            ResultData re = new();
            try
            {
                var db = this.Db;

                //确认没有重复
                var olData = await db.Queryable<PvfCommentDto>().Where(it => dto.PvfCommentType == dto.PvfCommentType
                && it.Section == dto.Section && dto.FileType == dto.FileType).FirstAsync();

                if (olData != null)
                {
                    dto.Create = olData.Create;

                    await db.Deleteable<PvfCommentDto>().Where(it => dto.PvfCommentType == dto.PvfCommentType
                && it.Section == dto.Section && dto.FileType == dto.FileType).ExecuteCommandAsync();
                }
                dto.Id = 0;
                dto.UpdateTime = DateTime.Now;
                var status = await db.Insertable(dto).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 清空数据后再插入
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async Task<ResultData> ClearAddRanged(List<PvfCommentDto> list)
        {
            ResultData re = new ResultData();
            try
            {
                var db = this.Db;
                db.DbMaintenance.TruncateTable("pvf_comment");//清空表
                if (list.Count > 0)
                {
                    await db.Insertable(list).ExecuteCommandAsync();
                }
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveTranslationCommentFailed"), ex.Message);
            }
            return re;
        }
    }
}