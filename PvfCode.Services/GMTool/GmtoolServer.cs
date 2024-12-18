using PvfCode.Dot;
using PvfCode.Models.GameSqlModel;

namespace PvfCode.Services.GMTool
{
    public class GmtoolService : Repository<Accounts>
    {
        /// <summary>
        /// 游戏登录
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        public async Task<ResultData<Accounts>> GameLogin(string userName, string password)
        {
            ResultData<Accounts> re = new ResultData<Accounts>();
            try
            {
                var user = await base.FindAsync(it => it.UserName == userName && it.Password == Utools.PwdHelper.GetMD5(password));
                if (user == null)
                {
                    re.Msg = "账号或密码不正确";
                }
                else
                {
                    re.Data = user;
                }
            }
            catch (Exception ex)
            {
                re.Msg = "数据库错误：" + ex.Message.Replace("中文提示 :  连接数据库过程中发生错误，检查服务器是否正常连接字符串是否正确，错误信息：", "");
            }
            return re;
        }
        public List<Accounts> Test()
        {
        return    base.Db.Queryable<Accounts>().ToList();
        }
    }
}