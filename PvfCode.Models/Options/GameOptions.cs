using DevExpress.Mvvm;
using Newtonsoft.Json;
using Npgsql.Replication.PgOutput;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options
{
    [JsonObject(MemberSerialization.OptOut)]
    public class GameOptions : ViewModelBase
    {
        #region 游戏账户

        private GameLoginAccountInfo _GameUserA;

        /// <summary>
        /// 游戏登录账户A
        /// </summary>
        public GameLoginAccountInfo GameUserA
        {
            get
            {
                if (_GameUserA == null)
                {
                    _GameUserA = new GameLoginAccountInfo();
                }
                return _GameUserA;
            }
            set
            {
                _GameUserA = value;
            }
        }

        private GameLoginAccountInfo _GameUserB;

        /// <summary>
        /// 游戏登录账户B 双开时用
        /// </summary>
        public GameLoginAccountInfo GameUserB
        {
            get
            {
                if (_GameUserB == null)
                {
                    _GameUserB = new GameLoginAccountInfo();
                }
                return _GameUserB;
            }
            set
            {
                _GameUserB = value;
            }
        }

        #endregion 游戏账户

        /// <summary>
        /// 游戏客户端路径
        /// </summary>
        public string GameClientPath
        {
            get { return GetProperty(() => GameClientPath); }
            set { SetProperty(() => GameClientPath, value); }
        }

        private GameServerOptions _GameServerOptions;

        public GameServerOptions GameServerOptions
        {
            get
            {
                if (_GameServerOptions == null)
                {
                    _GameServerOptions = new GameServerOptions();
                }
                return _GameServerOptions;
            }
            set { _GameServerOptions = value; }
        }
    }

    /// <summary>
    /// 游戏登录账户信息
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class GameLoginAccountInfo : ViewModelBase
    {
        public string UID
        {
            get { return GetProperty(() => UID); }
            set { SetProperty(() => UID, value); }
        }

        public string UserName
        {
            get { return GetProperty(() => UserName); }
            set { SetProperty(() => UserName, value); }
        }

        public string Password
        {
            get { return GetProperty(() => Password); }
            set { SetProperty(() => Password, value); }
        }

        /// <summary>
        /// 是否使用UID来登录
        /// </summary>
        public bool UseUIDLogin
        {
            get { return GetProperty(() => UseUIDLogin); }
            set { SetProperty(() => UseUIDLogin, value); }
        }

        /// <summary>
        /// 账户是否为NULL未设定！
        /// </summary>
        [JsonIgnore]
        public bool UserIsNull
        {
            get
            {
                if (UseUIDLogin)
                {
                    return string.IsNullOrEmpty(this.UID);
                }
                return string.IsNullOrEmpty(this.UserName) || string.IsNullOrEmpty(this.Password);
            }
        }

        /// <summary>
        /// 游戏进程ID
        /// </summary>
        public int ProcessId { get; set; }

        /// <summary>
        /// 游戏是否终结
        /// </summary>
        public bool GameIsStop
        {
            get { return GetProperty(() => GameIsStop); }
            set { SetProperty(() => GameIsStop, value); }
        }
        /// <summary>
        /// 客户端专属路径 留空使用默认客户端路径
        /// </summary>
        public string ClientPath { get; set; }

    }

    /// <summary>
    /// 游戏数据库配置
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class GameServerOptions : ViewModelBase
    {
        private string _IP;

        public string IP
        {
            get
            {
                if (string.IsNullOrEmpty(_IP))
                {
                    _IP = "192.168.200.131";
                }
                return _IP;
            }
            set { _IP = value; this.RaisePropertyChanged(nameof(IP)); }
        }

        private string _SqlUserName;

        public string SqlUserName
        {
            get
            {
                if (string.IsNullOrEmpty(_SqlUserName))
                {
                    _SqlUserName = "game";
                }
                return _SqlUserName;
            }
            set { _SqlUserName = value; this.RaisePropertyChanged(nameof(SqlUserName)); }
        }

        private string _SqlPassword;

        public string SqlPassword
        {
            get
            {
                if (string.IsNullOrEmpty(_SqlPassword))
                {
                    _SqlPassword = "uu5!^%jg";
                }
                return _SqlPassword;
            }
            set { _SqlPassword = value; this.RaisePropertyChanged(nameof(SqlPassword)); }
        }

        private int? sqlPort;

        public int SqlPort
        {
            get
            {
                if (sqlPort == null)
                {
                    sqlPort = 3306;
                }
                return sqlPort.Value;
            }
            set
            {
                sqlPort = value;
                this.RaisePropertyChanged(nameof(SqlPort));
            }
        }

        /// <summary>
        /// 私钥
        /// </summary>
        public string PemPrivateKey
        {
            get { return GetProperty(() => PemPrivateKey); }
            set { SetProperty(() => PemPrivateKey, value); }
        }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PemPublicKey { get; set; }

        public ISqlSugarClient GetDb()
        {
            try
            {
                var conf = AppSetting.Instance.GameOptions.GameServerOptions;
                string connstr = "Server=" + conf.IP + $";Port=3306;Database=d_taiwan;Uid={conf.SqlUserName};Pwd={conf.SqlPassword};Charset=utf8;Convert Zero Datetime=True;Allow Zero Datetime=True;SslMode=none;";
                var context = new SqlSugarClient(new ConnectionConfig()
                {
                    DbType = SqlSugar.DbType.MySql,
                    InitKeyType = InitKeyType.Attribute,
                    IsAutoCloseConnection = true,
                    ConnectionString = connstr
                });

                context.Aop.OnLogExecuting = (s, p) =>
                {
                    Console.WriteLine(s);
                    Console.WriteLine(p);
                };
                return context;
            }
            catch (Exception ex)
            {
                AppSetting.Instance.GetIlogger()?.ShowMsg("游戏数据库链接失败", true);
            }
            return null;
        }
    }
}