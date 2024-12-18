namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 注册模型
    /// </summary>
    public class RegIsteredAccountRes : ModelBase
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

        private string _Password2;

        public string Password2
        {
            get
            {
                if (string.IsNullOrEmpty(_Password2))
                {
                    _Password2 = string.Empty;
                }
                return _Password2;
            }

            set
            {
                _Password2 = value;
                this.DoNotify(nameof(Password2));
            }
        }

        private string _NickName;

        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_NickName))
                {
                    _NickName = string.Empty;
                }
                return _NickName;
            }

            set
            {
                _NickName = value;
                this.DoNotify(nameof(NickName));
            }
        }

        private long _Phone;

        public long Phone
        {
            get { return _Phone; }
            set { _Phone = value; this.DoNotify(nameof(Phone)); }
        }
    }
}