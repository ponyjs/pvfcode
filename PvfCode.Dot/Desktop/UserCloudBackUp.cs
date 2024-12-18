using PvfCode.Dot.Desktop.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 账户云备份
    /// </summary>
    public class AccountCloudBackupDto : ModelBase, IAccountCloudBackup
    {
        private UserCloudBackUpData? _BookMark;

        public UserCloudBackUpData? BookMark
        {
            get { return _BookMark; }
            set { _BookMark = value; this.DoNotify(nameof(BookMark)); }
        }

        private UserCloudBackUpData _AppSetting;

        public UserCloudBackUpData AppSetting
        {
            get { return _AppSetting; }
            set { _AppSetting = value; this.DoNotify(nameof(AppSetting)); }
        }

        private UserCloudBackUpData _ItemCodeHoverConfig;

        public UserCloudBackUpData ItemCodeHoverConfig
        {
            get { return _ItemCodeHoverConfig; }
            set { _ItemCodeHoverConfig = value; this.DoNotify(nameof(ItemCodeHoverConfig)); }
        }

        private UserCloudBackUpData _TreeListComment;

        public UserCloudBackUpData TreeListComment
        {
            get { return _TreeListComment; }
            set { _TreeListComment = value; this.DoNotify(nameof(TreeListComment)); }
        }

        private UserCloudBackUpData _SectionComment;

        public UserCloudBackUpData SectionComment
        {
            get { return _SectionComment; }
            set { _SectionComment = value; this.DoNotify(nameof(SectionComment)); }
        }
    }

    /// <summary>
    /// 备份信息
    /// </summary>
    public class UserCloudBackUpData : ModelBase
    {
        public string? Data { get; set; }

        private DateTime? _BackUpTime;

        public DateTime? BackUpTime
        {
            get { return _BackUpTime; }
            set { _BackUpTime = value; this.DoNotify(nameof(BackUpTime)); }
        }

        private bool _AllowBackUp;

        public bool AllowBackUp
        {
            get { return _AllowBackUp; }
            set
            {
                _AllowBackUp = value;
                this.DoNotify(nameof(AllowBackUp));
            }
        }
    }
}