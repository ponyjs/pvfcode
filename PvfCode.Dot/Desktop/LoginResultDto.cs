using Newtonsoft.Json;

namespace PvfCode.Dot.Desktop
{
    [JsonObject(MemberSerialization.OptOut)]
    public class LoginResultDto : ModelBase
    {
        public string UserName { get; set; }

        //[JsonIgnore]
        public int UserId { get; set; }

        private string _NickName;

        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_NickName))
                {
                    _NickName = UserName;
                }
                return _NickName;
            }
            set
            {
                _NickName = value;
                this.DoNotify(nameof(NickName));
            }
        }

        private string _Avatar;

        public string Avatar
        {
            get
            {
                return _Avatar;
            }
            set { _Avatar = value; this.DoNotify(nameof(Avatar)); }
        }

        private bool isAdmin;

        public bool IsAdmin
        {
            get { return isAdmin; }
            set { isAdmin = value; this.DoNotify(nameof(IsAdmin)); }
        }
        private long _Phone;
        public long Phone {
            get { return _Phone; }
            set { _Phone = value;this.DoNotify(nameof(Phone)); }
        }

        public TokenResultDot TokenData { get; set; }
    }
}