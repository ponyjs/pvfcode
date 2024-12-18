namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 编辑账户资料请求数据
    /// </summary>
    public class EditUserInfoRes : ModelBase
    {
        private string _NickName;

        public string NickName
        {
            get { return _NickName; }
            set { _NickName = value; this.DoNotify(nameof(NickName)); }
        }

        private byte[] _AvatarBytes;

        public byte[] AvatarBytes
        {
            get
            {
                return _AvatarBytes;
            }
            set { _AvatarBytes = value; this.DoNotify(nameof(AvatarBytes)); }
        }

        private long _Phone;

        public long Phone
        {
            get { return _Phone; }
            set { _Phone = value; this.DoNotify(nameof(Phone)); }
        }
    }
}