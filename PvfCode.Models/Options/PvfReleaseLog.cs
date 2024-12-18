using DevExpress.Mvvm;
using Newtonsoft.Json;
using PvfCode.Models.Pvf.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PvfCode.Models.Options
{
    /// <summary>
    /// PVF发布日志
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class PvfReleaseLog : ViewModelBase
    {
        private PvfReleaseClientOptions _ClientReleaseOptions;

        public PvfReleaseClientOptions ClientReleaseOptions
        {
            get
            {
                if (_ClientReleaseOptions == null)
                {
                    _ClientReleaseOptions = new PvfReleaseClientOptions();
                }
                return _ClientReleaseOptions;
            }
            set
            {
                _ClientReleaseOptions = value;
            }
        }

        /// <summary>
        /// 上一次发布类型
        /// </summary>
        public PvfReleaseType? LastReleaseType
        {
            get { return GetProperty(() => LastReleaseType); }
            set { SetProperty(() => LastReleaseType, value); this.RaisePropertyChanged(nameof(LastLog)); }
        }

        /// <summary>
        /// 上一次发布日志
        /// </summary>
        [JsonIgnore]
        public PvfReleaseData LastLog
        {
            get
            {
                if (LastReleaseType == null)
                {
                    return null;
                }
                switch (LastReleaseType)
                {
                    case PvfReleaseType.客户端:
                        return ClientLog;

                    case PvfReleaseType.服务端:
                        return ServerLog;
                }
                return null;
            }
        }

        private PvfReleaseData _ServerLog;

        /// <summary>
        /// 服务端发布日志
        /// </summary>
        public PvfReleaseData ServerLog
        {
            get
            {
                if (_ServerLog == null)
                {
                    _ServerLog = new PvfReleaseData();
                }
                return _ServerLog;
            }
            set
            {
                _ServerLog = value;
            }
        }

        private PvfReleaseData _ClientLog;

        /// <summary>
        /// 客户端发布日志
        /// </summary>
        public PvfReleaseData ClientLog
        {
            get
            {
                if (_ClientLog == null)
                {
                    _ClientLog = new PvfReleaseData();
                }
                return _ClientLog;
            }
            set
            {
                _ClientLog = value;
            }
        }

        [JsonObject(MemberSerialization.OptOut)]
        public class PvfReleaseData : ViewModelBase
        {
            /// <summary>
            /// 目标路径
            /// </summary>
            public string TargetPath
            {
                get { return GetProperty(() => TargetPath); }
                set { SetProperty(() => TargetPath, value); }
            }

            /// <summary>
            /// 发布时间
            /// </summary>
            public DateTime? Time
            {
                get { return GetProperty(() => Time); }
                set { SetProperty(() => Time, value); }
            }

            /// <summary>
            /// 错误信息
            /// </summary>
            public string Error
            {
                get { return GetProperty(() => Error); }
                set { SetProperty(() => Error, value); }
            }

            /// <summary>
            /// 是否发布成功
            /// </summary>
            public bool IsSuccess
            {
                get { return GetProperty(() => IsSuccess); }
                set { SetProperty(() => IsSuccess, value); }
            }
        }
    }
}