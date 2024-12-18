using Newtonsoft.Json;
using PvfCode.Models.Pvf.Enums;

namespace PvfCode.Services.ExtractFilesModel
{
    [JsonObject(MemberSerialization.OptOut)]
    public class ExtractConfig : ModelBase, ICloneable
    {
        /// <summary>
        /// 提取选项
        /// </summary>
        public ExtractConfig()
        {
            ResSet();
        }
        /// <summary>
        /// 保持公开 避免重启后就不见了
        /// </summary>
        public string _TargetPath;
        /// <summary>
        /// 保持公开 避免重启后就不见了
        /// </summary>

        public string _TargetPath7z;
      

        /// 提取目标目录
        /// </summary>
        public string TargetPath
        {
            get
            {
                if (ExtractTo7zip)
                {
                    return _TargetPath7z;
                }
                else
                {
                    return GetDiskTargetPath;
                }
            
            }
            set
            {
                if (ExtractTo7zip)
                {
                    if (value != null)
                    {

                        if (System.IO.Path.GetExtension(value).ToLower() != ".7z")
                        {
                            value += ".7z";
                        }
                    }
                    _TargetPath7z = value;

                }
                else
                {
                    _TargetPath = value;
                }
                this.DoNotify(nameof(TargetPath));
                this.DoNotify(nameof(GetDiskTargetPath));

            }
        }
        /// <summary>
        /// 获取提取目标目录 非7Z目标路径
        /// </summary>
        [JsonIgnore]
        public string GetDiskTargetPath
        {
            get
            {
                //如果提取目录为空默认使用PVF所在目录
                if (string.IsNullOrEmpty(_TargetPath))
                {
                    if (AppSetting.Instance.PathConfig.PvfOpenLog != null && AppSetting.Instance.PathConfig.PvfOpenLog.Count > 0)
                    {
                        return System.IO.Path.Combine(Path.GetDirectoryName(AppSetting.Instance.PathConfig.PvfOpenLog.ToList()[0].Key), "script");
                    }

                }
                return _TargetPath;
            }
        }
        /// <summary>
        /// 提取目标文件集
        /// </summary>
        [JsonIgnore]
        public HashSet<string> SourceFiles { get; set; }

        private bool _ExtractSuccessOpenFolder;

        /// <summary>
        /// 提取成功后打开目录
        /// </summary>
        public bool ExtractSuccessOpenFolder
        {
            get { return _ExtractSuccessOpenFolder; }
            set { _ExtractSuccessOpenFolder = value; this.DoNotify(nameof(ExtractSuccessOpenFolder)); }
        }

        private FileOperation? _Operation;

        /// <summary>
        /// 文件冲突处理方式
        /// </summary>
        public FileOperation Operation
        {
            get
            {
                if (_Operation == null)
                {
                    _Operation = FileOperation.Cover;
                }
                return _Operation.Value;
            }
            set { _Operation = value; this.DoNotify(nameof(Operation)); }
        }

        private bool _DecompileScript;

        /// <summary>
        ///     反编译脚本文件
        /// </summary>
        public bool DecompileScript
        {
            get
            {
                return _DecompileScript;
            }
            set { this._DecompileScript = value; this.DoNotify(nameof(DecompileScript)); }
        }

        private bool _DecompileBinaryAni;

        /// <summary>
        ///     反编译二进制ani文件
        /// </summary>
        public bool DecompileBinaryAni
        {
            get { return _DecompileBinaryAni; }
            set { _DecompileBinaryAni = value; this.DoNotify(nameof(DecompileBinaryAni)); }
        }

        private bool _ConvertConvertSimplifiedChinese;

        /// <summary>
        ///     提取结果自动转换为简体中文
        /// </summary>
        public bool ConvertConvertSimplifiedChinese
        {
            get { return _ConvertConvertSimplifiedChinese; }
            set { _ConvertConvertSimplifiedChinese = value; this.DoNotify(nameof(ConvertConvertSimplifiedChinese)); }
        }

        private bool _ExtractTo7zip;

        /// <summary>
        /// 提取为7z
        /// </summary>
        public bool ExtractTo7zip
        {
            get { return _ExtractTo7zip; }
            set
            {
                _ExtractTo7zip = value;
                this.DoNotify(nameof(ExtractTo7zip));
                this.DoNotify(nameof(TargetPath));
            }
        }

        private bool _ExtractToAutoImportFileGroup;

        /// <summary>
        /// 提取为一键导入包
        /// </summary>
        public bool ExtractToAutoImportFileGroup
        {
            get { return _ExtractToAutoImportFileGroup; }
            set
            {
                _ExtractToAutoImportFileGroup = value;
                this.DoNotify(nameof(ExtractToAutoImportFileGroup));
                //当要提取为一键导入包时 强制7zip
                if (value)
                {
                    ExtractTo7zip = true;
                }
            }
        }

        private RemoveOrKeepFileType? _RemoveOrKeepFileType;

        /// <summary>
        /// 过滤文件类型 排除或保留
        /// </summary>
        public RemoveOrKeepFileType RemoveOrKeepFileType
        {
            get
            {
                if (_RemoveOrKeepFileType == null) _RemoveOrKeepFileType = RemoveOrKeepFileType.保留;
                return _RemoveOrKeepFileType.Value;
            }
            set { _RemoveOrKeepFileType = value; this.DoNotify(nameof(RemoveOrKeepFileType)); }
        }

        private List<string> _FileTypes;

        /// <summary>
        /// 要排除或保留的文件类型集合
        /// </summary>
        public List<string> FileTypes
        {
            get { return _FileTypes; }
            set { _FileTypes = value; this.DoNotify(nameof(FileTypes)); }
        }


        private bool _ExtractCorrespondenceFileLst;
        /// <summary>
        /// 提取对应文件的lst
        /// </summary>
        public bool ExtractCorrespondenceFileLst
        {
            get { return _ExtractCorrespondenceFileLst; }
            set { _ExtractCorrespondenceFileLst = value;this.DoNotify(nameof(ExtractCorrespondenceFileLst)); }
        }

        private bool _UseCompatibleDecompiler;
        /// <summary>
        /// 使用兼容性反编译器进行提取
        /// </summary>
        public bool UseCompatibleDecompiler
        {
            get { return _UseCompatibleDecompiler; }
            set { _UseCompatibleDecompiler = value;this.DoNotify(nameof(UseCompatibleDecompiler)); }
        }

        public void ResSet()
        {
            UseCompatibleDecompiler = false;
            this.TargetPath = String.Empty;
            this.SourceFiles = new();
            this.ExtractSuccessOpenFolder = false;
            this.Operation = FileOperation.Cover;
            DecompileScript = true;
            DecompileBinaryAni = true;
            ConvertConvertSimplifiedChinese = false;
            ExtractTo7zip = false;
            ExtractToAutoImportFileGroup = false;
            RemoveOrKeepFileType = RemoveOrKeepFileType.排除;
            FileTypes = null;
            ExtractCorrespondenceFileLst = false;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        /// <summary>
        /// 克隆对象
        /// </summary>
        /// <returns></returns>
        public ExtractConfig CloneData()
        {
            return (ExtractConfig)this.Clone();
        }
    }
}