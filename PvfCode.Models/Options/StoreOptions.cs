using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options
{
    /// <summary>
    /// 我的商店共享信息设定
    /// </summary>
    public class StoreOptions:ModelBase
    {
        private StoreListRes _FileListComment;
        /// <summary>
        /// 文件资源管理器 商店共享信息
        /// </summary>
        public StoreListRes FileListComment
        {
            get
            {
                if (_FileListComment == null)
                {
                    _FileListComment = new StoreListRes()
                    {
                        Type = StoreType.文件资源管理器注释
                    };
                }
                return _FileListComment;
            }
            set { _FileListComment = value; }
        }

        private bool _UploadFileListComment;
        /// <summary>
        /// 上传文件资源管理器注释到商店
        /// </summary>
        public bool UploadFileListComment
        {
            get { return _UploadFileListComment; }
            set { _UploadFileListComment = value; this.DoNotify(nameof(UploadFileListComment)); }
        }

        private bool _UploadTabComment;
        /// <summary>
        /// 上传翻译到商店
        /// </summary>
        public bool UploadTabComment
        {
            get { return _UploadTabComment; }
            set { _UploadTabComment = value;this.DoNotify(nameof(UploadTabComment)); }
        }

        private StoreListRes _TabComment;
        /// <summary>
        /// 标签翻译 商店共享信息
        /// </summary>
        public StoreListRes TabComment
        {
            get {
                if (_TabComment == null)
                {
                    _TabComment = new StoreListRes()
                    {
                         Type = StoreType.脚本文件标签翻译
                    };
                }
                return _TabComment; }
            set { _TabComment = value; }
        }

        private bool _UploadItemCodeHoverConfig;
        /// <summary>
        /// 共享我的 代码智能提示配置
        /// </summary>
        public bool UploadItemCodeHoverConfig
        {
            get { return _UploadItemCodeHoverConfig; }
            set { _UploadItemCodeHoverConfig = value; this.DoNotify(nameof(UploadItemCodeHoverConfig)); }
        }

        private StoreListRes _ItemCodeHoverConfig;
        /// <summary>
        /// 代码智能提示 商店共享信息
        /// </summary>
        public StoreListRes ItemCodeHoverConfig
        {
            get
            {
                if (_ItemCodeHoverConfig == null)
                {
                    _ItemCodeHoverConfig = new StoreListRes()
                    {
                        Type = StoreType.代码智能提示
                    };
                }
                return _ItemCodeHoverConfig;
            }
            set { _ItemCodeHoverConfig = value; }
        }
    }


}
