namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 登录模型
    /// </summary>
    public class LoginAccountRes : ModelBase
    {
        private string _UserName;

        public string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(_UserName))
                {
                    _UserName = string.Empty;
                }
                return _UserName;
            }

            set
            {
                _UserName = value;
                this.DoNotify(nameof(UserName));
            }
        }

        private string _Password;

        public string Password
        {
            get
            {
                if (string.IsNullOrEmpty(_Password))
                {
                    _Password = string.Empty;
                }
                return _Password;
            }

            set
            {
                _Password = value;
                this.DoNotify(nameof(Password));
            }
        }
    }
}