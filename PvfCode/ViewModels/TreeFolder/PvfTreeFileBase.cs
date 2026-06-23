using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.ViewModels.TreeFolder;
using PvfCode.ViewModels.TreeFolder.Enums;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Utools;

namespace PvfCode
{
    public abstract class PvfTreeFileBase : ModelBase
    {
        /// <summary>
        /// ANI预览数据缓存
        /// </summary>
        private ViewModels.Preview.FilePreviewData_Ani _aniPreviewDataCache;

        /// <summary>
        /// ALS预览数据缓存
        /// </summary>
        private ViewModels.Preview.FilePreviewData_Ani _alsPreviewDataCache;

        /// <summary>
        /// OBJ预览数据缓存
        /// </summary>
        private ViewModels.Preview.FilePreviewData_Obj _objPreviewDataCache;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="fullPath"></param>
        /// <param name="fileName"></param>
        /// <param name="isFile"></param>
        /// <param name="level"></param>
        public PvfTreeFileBase(PvfGroup pvf, string fullPath, string fileName, bool isFile, short level)
        {
            this.Pvf = pvf;
            //TreeType = TreeViewType.FileList;
            this.IsFile = isFile;
            this.FullPath = fullPath;
            this.FileName = fileName;
            this.Level = level;
            if (isFile)
            {
                if (pvf != null && pvf.PvfIsOpen)
                {
                    if (pvf.FileList.TryGetValue(fullPath, out var file))
                    {
                        this.File = file;
                    }
                }
            }
        }

        internal readonly PvfGroup Pvf;

        public TreeViewType TreeType { get; set; }

        /// <summary>
        /// root=0
        /// </summary>
        public readonly short Level;

        public PvfFile? File { get; private set; }

        /// <summary>
        /// 是剪切状态
        /// </summary>
        public bool? IsShearStatus { get; set; }

        public void DoNotifyStatus()
        {
            this.DoNotify(nameof(IsShearStatus));
        }

        public bool IsFile { get; private set; }

        public void SetIsFile(bool val)
        {
            IsFile = val;
        }

        public bool FileIsNull()
        {
            return File == null;
        }

        private string _FullPath;

        public string FullPath
        {
            get { return _FullPath; }
            private set { _FullPath = value; }
        }

        private string _FileName;

        public string FileName
        {
            get { return _FileName; }
            private set { _FileName = value; }
        }

        public string? ItemName
        {
            get
            {
                if (!this.IsFile || this.File == null)
                {
                    return null;
                }

                return this.Pvf.GetItemName(this.File);
            }
        }

        public string ItemCodeStr
        {
            get
            {
                if (!this.IsFile || this.File == null) return null;
                int? code = this.File.ItemCode;
                if (code == null) return null;
                return $"<{code}>";
            }
        }

        private TreeImageType _ImageType;

        /// <summary>
        /// 文件资源管理器的 图标类型 触发器依据此字段 来设定 Margin ImageSize等属性
        /// </summary>
        public TreeImageType ImageType
        {
            get
            {
                return _ImageType;
            }
            set
            {
                if (value != _ImageType)
                {
                    _ImageType = value;
                    this.DoNotify(nameof(ImageType));
                }
            }
        }

        public ImageSource Image
        {
            get
            {
                if (this.IsFile)
                {
                    var fileType = AppSetting.Instance.PvfConfig.GetPvfFileType(System.IO.Path.GetExtension(this.FileName));
                    switch (fileType)
                    {
                        case PvfFileType.lst:
                            ImageType = TreeImageType.DefaultFileIcon;
                            return Res.Instance.TreeFiles.Lst;

                        case PvfFileType.str:
                            ImageType = TreeImageType.DefaultFileIcon;

                            return Res.Instance.TreeFiles.Str;

                        case PvfFileType.ani:
                            ImageType = TreeImageType.DefaultFileIcon;

                            return Res.Instance.TreeFiles.Ani;

                        case PvfFileType.ui:
                            ImageType = TreeImageType.DefaultFileIcon;

                            return Res.Instance.TreeFiles.Ui;

                        default:
                            if (this.File != null && this.Pvf != null && ImagePack2Service.Instance.TreeGetIcon(this.Pvf, this.File, out var imageSource) && imageSource != null)
                            {
                                if (fileType == PvfFileType.qst)
                                {
                                    ImageType = TreeImageType.QstIcon;
                                }
                                else
                                {
                                    ImageType = TreeImageType.FileIcon;
                                }
                                return imageSource;
                            }
                            ImageType = TreeImageType.DefaultFileIcon;

                            return Res.Instance.TreeFiles.Script_16x;
                    }
                }
                else
                {
                    ImageType = TreeImageType.Folder;
                    return Res.Instance.TreeFiles.FolderClosed;
                }
            }
        }

        /// <summary>
        /// 品级
        /// </summary>
        public int? Rarity
        {
            get
            {
                if (!this.IsFile || this.File == null || this.Pvf == null || !this.File.IsScriptFile) return null;
                return this.File.GetRarity(this.Pvf, out int val) ? val : null;
            }
        }

        /// <summary>
        /// 交易类型 仅装备拥有
        /// </summary>
        public AttachType? AttachType
        {
            get
            {
                var fileType = this.GetFileType();
                if (fileType == null || fileType != PvfFileType.equ) return null;
                if (this.File?.GetAttachType(this.Pvf, out var attachType) == true)
                {
                    return attachType;
                }
                return null;
            }
        }

        public FilePreviewDataBase? ItemPreviewData
        {
            get
            {
                if (AppSetting.Instance.PvfFilePreviewOptions.ForbidShowToolTip)
                {
                    return null;
                }
                if (this.IsFile && this.File != null && this.Pvf != null)
                {
                    // ANI文件使用专用的预览类，并缓存实例
                    if (this.File.FileType == PvfFileType.ani)
                    {
                        if (!AppSetting.Instance.PvfFilePreviewOptions.EnableAniHoverPreview)
                        {
                            return null;
                        }
                        if (_aniPreviewDataCache == null)
                        {
                            _aniPreviewDataCache = new ViewModels.Preview.FilePreviewData_Ani(this.Pvf, this.File, this.Image);
                        }
                        return _aniPreviewDataCache;
                    }
                    // ALS文件（动画层脚本）使用ANI预览类，支持合成动画
                    if (this.File.FileType == PvfFileType.als)
                    {
                        if (!AppSetting.Instance.PvfFilePreviewOptions.EnableAlsHoverPreview)
                        {
                            return null;
                        }
                        if (_alsPreviewDataCache == null)
                        {
                            _alsPreviewDataCache = new ViewModels.Preview.FilePreviewData_Ani(this.Pvf, this.File, this.Image, isAlsFile: true);
                        }
                        return _alsPreviewDataCache;
                    }
                    // OBJ文件（被动对象脚本）预览：解析并播放引用的ANI
                    if (this.File.FileType == PvfFileType.obj)
                    {
                        if (!AppSetting.Instance.PvfFilePreviewOptions.EnableObjHoverPreview)
                        {
                            return null;
                        }
                        if (_objPreviewDataCache == null)
                        {
                            _objPreviewDataCache = new ViewModels.Preview.FilePreviewData_Obj(this.Pvf, this.File, this.Image);
                        }
                        return _objPreviewDataCache;
                    }
                    return FilePreviewDataBase.Create(this.Pvf, this.File, this.Image);
                }
                return null;
            }
        }

        public bool PreviewItemVisibility
        {
            get
            {
                if (this.IsFile && this.File != null && this.Pvf != null)
                {
                    switch (this.File.FileType)
                    {
                        case PvfFileType.equ:

                            return this.File.IsScriptFile ? true : false;

                        case PvfFileType.stk:

                            return this.File.IsScriptFile ? true : false;

                        case PvfFileType.shp:
                            return this.File.IsScriptFile;

                        case PvfFileType.ani:
                            return true;

                        case PvfFileType.als:
                            return true;

                        case PvfFileType.obj:
                            return true;

                        default:
                            break;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// 获取详细注释
        /// </summary>
        public abstract string? DetailedComment
        {
            get;
        }

        public abstract string? Comment { get; }

        /// <summary>
        /// 通知注释属性更改
        /// </summary>
        public void CommentDoNotify()
        {
            this.DoNotify(nameof(Comment));
            this.DoNotify(nameof(DetailedComment));
            //this.DoNotify(nameof(FileName));
        }

        public void FileNameDoNotify()
        {
            this.DoNotify(nameof(this.ItemName));
            this.DoNotify(nameof(this.ItemCodeStr));
            this.DoNotify(nameof(Rarity));
            this.DoNotify(nameof(this.Image));
            this.DoNotify(nameof(this.ItemPreviewData));
            this.DoNotify(nameof(this.AttachType));
        }

        private ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> _Children;

        /// <summary>
        /// 子节点
        /// </summary>
        public ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> Children
        {
            get
            {
                if (_Children == null) _Children = new();
                return _Children;
            }
            set
            {
                _Children = value;
            }
        }

        /// <summary>
        /// 有子节点
        /// </summary>
        /// <returns></returns>
        public bool HaveChildren()
        {
            if (_Children == null) return false;
            return _Children.Any();
        }

        /// <summary>
        /// 子节点数量
        /// </summary>
        /// <returns></returns>
        public int ChildrenCount()
        {
            if (_Children == null) return 0;
            return _Children.Count();
        }

        /// <summary>
        /// 是否为文件
        /// </summary>
        /// <returns></returns>
        public virtual bool IsFileMethon()
        {
            return this.IsFile || !this.HaveChildren();
        }

        public async Task<ImageSource> GetIcon()
        {
            if (this.IsFile && File != null)
            {
                var result = await Task.Run(() => AppCore.ViewModelBase.PVF.GetScriptIconSource(this.File));
                if (result != null && result.Data != null)
                {
                    return result.Data;
                }
            }
            return Res.Instance.TreeFiles.GetFileIcon(this.IsFile, this.File == null ? null : this.File.FileType);
        }

        public PvfFileType? GetFileType()
        {
            if (!this.IsFile) return null;
            var ex = System.IO.Path.GetExtension(this.FileName);
            if (string.IsNullOrEmpty(ex)) return null;
            return AppSetting.Instance.PvfConfig.GetPvfFileType(ex);
        }

        [Command]
        public void OnSwitchExplain()
        {
            AppCore.ShowMsg("asdf");
        }

        /// <summary>
        /// 给子二级节点进行排序
        /// </summary>
        public void Order()
        {
            if (this.HaveChildren())
            {
                ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source2 = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();

                source2.AddRange(this._Children.OrderBy(it => it.Key).OrderByDescending(it => it.Value.IsFile));
                this._Children = source2;
            }
        }
    }
}
