using GMTool.Dot;
using GMTool.Dot.QueryModel;
using GMTool.SqlModel.d_taiwan;
using GMTool.SqlModel.taiwan_cain;
using GMTool.SqlModel.taiwan_game_event;
using GMTool.SqlModel.taiwan_login;
using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.Services
{
    public class Repository<T> : SimpleClient<T> where T : class, new()
    {
        public ISqlSugarClient Db
        {
            get
            {
                return base.Context;
            }
        }

        public Repository(ISqlSugarClient context) : base(context)//注意这里要有默认值等于null
        {
        }

        public SqlSugarClient NewDb()
        {
            var context = new SqlSugarClient(new ConnectionConfig()
            {
                DbType = SqlSugar.DbType.MySql,
                InitKeyType = InitKeyType.Attribute,
                IsAutoCloseConnection = true,
                ConnectionString = this.Db.CurrentConnectionConfig.ConnectionString
            });

            context.Aop.OnLogExecuting = (s, p) =>
            {
                Console.WriteLine(s);
                Console.WriteLine(p);
            };
            return context;
        }

        /// <summary>
        /// 创建表
        /// </summary>
        /// <returns>
        /// </returns>
        public string CreateTables()
        {
            try
            {
                var db = this.Db;

                return "ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="list">
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<bool> Adds(List<T> list)
        {
            return await base.Context.Insertable(list).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> Add(T dto)
        {
            return await base.Context.Insertable(dto).ExecuteCommandIdentityIntoEntityAsync();
        }

        /// <summary>
        /// 批量插入并返回数量
        /// </summary>
        /// <param name="list">
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<int> AddsReturnNumber(List<T> list)
        {
            return await base.Context.Insertable(list).ExecuteCommandAsync();
        }

        /// <summary>
        /// 获取LIST没有NULL
        /// </summary>
        /// <returns>
        /// </returns>
        public async Task<List<T>> GetListNotNull()
        {
            var result = await base.GetListAsync();
            return result ?? (new());
        }

        /// <summary>
        /// 获取LIST没有NULL
        /// </summary>
        /// <returns>
        /// </returns>
        public async Task<List<T>> GetListNotNull(Expression<Func<T, bool>> func)
        {
            var result = await base.Context.Queryable<T>().Where(func).ToListAsync();
            return result ?? (new());
        }

        /// <summary>
        /// 插入并返回实体
        /// </summary>
        /// <param name="t">
        /// </param>
        /// <returns>
        /// </returns>
        public T AddReturnEntity(T t)
        {
            return base.Context.Insertable(t).ExecuteReturnEntity();
        }

        /// <summary>
        /// 插入并返回实体
        /// </summary>
        /// <param name="t">
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<T> AddReturnEntityAsync(T t)
        {
            return await base.Context.Insertable(t).ExecuteReturnEntityAsync();
        }

        /// <summary>
        /// 查询第一个 为空返回NULL
        /// </summary>
        /// <param name="func">
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<T> FindAsync(Expression<Func<T, bool>> func)
        {
            return await base.Context.Queryable<T>().Where(func).FirstAsync();
        }

        public T Find(Expression<Func<T, bool>> func)
        {
            return base.Context.Queryable<T>().Where(func).First();
        }

        public override async Task<bool> DeleteAsync(Expression<Func<T, bool>> func)
        {
            return await base.Context.Deleteable(func).ExecuteCommandAsync() > 0;
        }

        public override async Task<bool> DeleteAsync(T t)
        {
            return await base.Context.Deleteable(t).ExecuteCommandAsync() == 0;
        }

        public async Task<bool> DeletesAsync(List<T> ts)
        {
            return await base.Context.Deleteable(ts).ExecuteCommandHasChangeAsync();
        }

        public async Task<List<T>> QueryAsnyc(Expression<Func<T, bool>> func)
        {
            var list = await base.GetListAsync(func);
            return list ?? (new());
        }

        public async Task<List<T>> ToListAsync()
        {
            return await base.Context.Queryable<T>().ToListAsync();
        }

        public async Task<List<T>> QueryPageAsync(Expression<Func<T, bool>> func, int pageIndex, int pageSize, RefAsync<int> total)
        {
            var list = await base.Context.Queryable<T>().Where(func).ToPageListAsync(pageIndex, pageSize, total);
            if (list == null)
            {
                list = new List<T>();
            }
            return list;
        }

        /// <summary>
        /// 按条件批量删除
        /// </summary>
        /// <param name="func">
        /// </param>
        /// <param name="list">
        /// </param>
        /// <returns>
        /// </returns>
        public async Task<bool> DeleteAsync(Expression<Func<T, bool>> func, List<T> list)
        {
            return await base.Context.Deleteable(list).Where(func).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> UpdateAsync(Expression<Func<T, bool>> func)
        {
            return await base.Context.Updateable(func).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> func)
        {
            return await base.Context.Queryable<T>().Where(func).AnyAsync();
        }

        public async Task<List<AccountDto>> FindUserFromUserName(FindUserDto dto)
        {
            this.Db.Ado.ExecuteCommand("set names latin1;");
            var sql = Db.Queryable<accounts>()
                .LeftJoin<member_info>((A, B) => B.m_id == A.UID)
                .LeftJoin<login_account_3>((A, B, C) => C.m_id == A.UID)
                ;
            switch (dto.FindUserType)
            {
                case Dot.QueryModel.Enums.FindUserType.UserName:
                    if (dto.WholeWordMatch)
                    {
                        sql = sql.Where(A => A.accountname == dto.Keyword);
                    }
                    else if (dto.IsStartMatch)
                    {
                        sql = sql
                            .Where(A => A.accountname.StartsWith(dto.Keyword));
                    }
                    else
                    {
                        sql = sql.Where(A => A.accountname.Contains(dto.Keyword));
                    }
                    break;

                case Dot.QueryModel.Enums.FindUserType.UID:
                    if (dto.WholeWordMatch)
                    {
                        sql = sql.Where(A => A.UID == dto.Keyword.ObjToInt());
                    }
                    else if (dto.IsStartMatch)
                    {
                        sql = sql.Where(A => A.UID.ToString().StartsWith(dto.Keyword));
                    }
                    else
                    {
                        sql = sql.Where(A => A.UID.ToString().Contains(dto.Keyword));
                    }
                    break;

                case Dot.QueryModel.Enums.FindUserType.IP:
                    if (dto.WholeWordMatch)
                    {
                        sql = sql.Where((A, B, C) => C.login_ip == dto.Keyword);
                    }
                    else if (dto.IsStartMatch)
                    {
                        sql = sql.Where((A, B, C) => C.login_ip.ToString().StartsWith(dto.Keyword));
                    }
                    else
                    {
                        sql = sql.Where((A, B, C) => C.login_ip.ToString().Contains(dto.Keyword));
                    }
                    break;

                case Dot.QueryModel.Enums.FindUserType.RegTime:
                    sql = sql.Where((A, B) => B.updt_date.Day == DateTime.Now.Day);
                    break;

                case Dot.QueryModel.Enums.FindUserType.OnLineUser:
                    sql = sql.Where((A, B, C) => C.login_status == 1)
                          .WhereIF(dto.FilterDummies, (A, B, C) => C.login_ip != "10.0.0.1");

                    break;

                default:
                    break;
            }
            var list = await sql.Select((A, B, C) => new AccountDto
            {
                login_ip = C.login_ip,
                accountname = A.accountname,
                login_status = C.login_status == 1,
                password = A.password,
                UID = A.UID,
                updt_date = B.updt_date
            }).ToListAsync();
            if (list == null)
            {
                list = new List<AccountDto>();
            }
            return list;
        }

        public async Task<List<CharacInfoDto>> FindCharac(FindUserDto dto)
        {
            this.Db.Ado.ExecuteCommand("set names latin1;");

            var sql = this.Db.Queryable<charac_info>().LeftJoin<login_account_3>((A, B) => B.m_id == A.m_id && B.login_status == 1)
                .LeftJoin<event_1306_account_reward>((A, B, C) => B.m_id == C.m_id && A.charac_no == C.charac_no)
                .LeftJoin<accounts>((A, B, C, D) => D.UID == A.m_id)
                .LeftJoin<charac_stat>((A, B, C, D, E) => E.charac_no == A.charac_no);
            switch (dto.FindUserType)
            {
                case Dot.QueryModel.Enums.FindUserType.CharacName:
                    if (dto.WholeWordMatch)
                    {
                        sql = sql.Where(A => A.charac_name == dto.Keyword);
                    }
                    else if (dto.IsStartMatch)
                    {
                        sql = sql.Where(A => A.charac_name.StartsWith(dto.Keyword));
                    }
                    else
                    {
                        sql = sql.Where(A => A.charac_name.Contains(dto.Keyword));
                    }
                    break;

                case Dot.QueryModel.Enums.FindUserType.CharacId:
                    if (dto.WholeWordMatch)
                    {
                        sql = sql.Where(A => A.charac_no == dto.Keyword.ObjToInt());
                    }
                    else if (dto.IsStartMatch)
                    {
                        sql = sql.Where(A => A.charac_no.ToString().StartsWith(dto.Keyword));
                    }
                    else
                    {
                        sql = sql.Where(A => A.charac_no.ToString().Contains(dto.Keyword));
                    }
                    break;

                case Dot.QueryModel.Enums.FindUserType.OnLineCharac:
                    sql = sql.Where((A, B, C) => B.login_status == 1 && C.charac_no == A.charac_no)
                        .WhereIF(dto.FilterDummies, (A, B, C) => B.login_ip != "10.0.0.1");
                    break;

                case Dot.QueryModel.Enums.FindUserType.UidFindCharacs:
                    sql = sql.Where(A => A.m_id == dto.Keyword.ObjToInt());
                    break;

                default:
                    break;
            }

            var list = await sql.Select((A, B, C, D, E) => new CharacInfoDto
            {
                accountname = D.accountname,
                CharacOnLine = C.m_id != 0,
                grow_type = A.grow_type,
                charac_name = A.charac_name,
                charac_no = A.charac_no,
                CharName = A.charac_name,
                delete_flag = A.delete_flag == 1,
                job = A.job,
                last_play_time = E.last_play_time,
                lev = A.lev,
                UID = A.m_id,
                UserOnLine = B.login_status == 1,
            }).ToListAsync();
            return list;
        }
    }
}