using PvfCode.Models.GameSqlModel;
using SqlSugar;
using System.Linq.Expressions;

namespace PvfCode.Services.GMTool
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

        public Repository(ISqlSugarClient context = null) : base(context)//注意这里要有默认值等于null
        {
            if (context == null)
            {
                try
                {
                    var conf = AppSetting.Instance.GameOptions.GameServerOptions;
                    string connstr = "Server=" + conf.IP + $";Port=3306;Database=d_taiwan;Uid={conf.SqlUserName};Pwd={conf.SqlPassword};Charset=utf8;Convert Zero Datetime=True;Allow Zero Datetime=True;SslMode=none;";
                    base.Context = new SqlSugarClient(new ConnectionConfig()
                    {
                        DbType = SqlSugar.DbType.MySql,
                        InitKeyType = InitKeyType.Attribute,
                        IsAutoCloseConnection = true,
                        ConnectionString = connstr
                    });

                    base.Context.Aop.OnLogExecuting = (s, p) =>
                    {
                        Console.WriteLine(s);
                        Console.WriteLine(p);
                    };
                }
                catch (Exception ex)
                {
                    AppSetting.Instance.GetIlogger()?.ShowMsg("游戏数据库链接失败", true);
                }
            }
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

        public async Task<Accounts> UserIdToUser(int uid)
        {
            return await base.Context.Queryable<Accounts>().Where(x => x.UID == uid).FirstAsync();
        }
    }
}