using PvfCode.Models.Pvf.Enums;
using System.Text;
using Utools;

namespace PvfCode.Models.Pvf
{
    public abstract partial class PvfPack : ModelBase
    {
        public delegate void DelegatePvfIsOpenChanged(bool pvfIsOpen);

        /// <summary>
        /// PVF打开状态通知
        /// </summary>
        public event DelegatePvfIsOpenChanged PvfIsOpenChanged;

        private bool _PvfIsOpen;

        /// <summary>
        /// PVF是否打开
        /// </summary>
        public bool PvfIsOpen
        {
            get
            {
                return _PvfIsOpen;
            }
            set
            {
                _PvfIsOpen = value;
                this.DoNotify(nameof(PvfIsOpen));
                if (PvfIsOpenChanged != null)
                {
                    PvfIsOpenChanged(value);
                }
            }
        }

        public uint _fileTreeChecksum { get; set; }

        public int _fileTreeLength { get; set; }
        public int _guidLen { get; set; }

        public int FileVersion { get; set; }
        public byte[] Guid { get; set; }
        private PvfContainerFormat _containerFormat = PvfContainerFormat.Legacy;

        public PvfContainerFormat ContainerFormat
        {
            get
            {
                return _containerFormat;
            }
            set
            {
                _containerFormat = value;
                this.DoNotify(nameof(ContainerFormat));
                this.DoNotify(nameof(IsEncodingSwitchEnabled));
            }
        }

        /// <summary>
        /// 新版 PVF 不使用旧版全局编码切换
        /// </summary>
        public bool IsEncodingSwitchEnabled => ContainerFormat != PvfContainerFormat.NewNkpi;

        public EquipmentPartSetTable EquipmentPartSetTable { get; set; }
        //public bool Working { get; set; }
        public PvfPack()
        {
            Strtable = new Stringtable();
            Strview = new StringView();
            ListFileTable = new ListFileTable();
            EquipmentPartSetTable=new EquipmentPartSetTable();
        }

        private string _PvfPackFilePath;

        /// <summary>
        ///     当前打开的pvf的完整路径
        /// </summary>
        public string PvfPackFilePath
        {
            get
            {
                return _PvfPackFilePath;
            }
            set
            {
                _PvfPackFilePath = value;

                this.DoNotify(nameof(PvfPackFilePath));
                this.DoNotify(nameof(PvfPackDir));
                this.DoNotify(nameof(PvfPackDefaultExtractDir));
            }
        }

        /// <summary>
        /// 当前打开的PVF存放的目录
        /// </summary>
        public string PvfPackDir
        {
            get
            {
                if (string.IsNullOrEmpty(PvfPackFilePath))
                {
                    return null;
                }
                return System.IO.Path.GetDirectoryName(PvfPackFilePath);
            }
        }

        /// <summary>
        /// 默认提取目录
        /// </summary>
        public string PvfPackDefaultExtractDir
        {
            get
            {
                if (string.IsNullOrEmpty(PvfPackFilePath))
                {
                    return null;
                }
                var t = System.IO.Path.GetDirectoryName(PvfPackFilePath);

                return System.IO.Path.Combine(t, "script");
            }
        }

        public Dictionary<string, PvfFile> FileList { get; set; }

        public Stringtable Strtable { get; }
        public StringView Strview { get; }
        public ListFileTable ListFileTable { get; }

        /// <summary>
        ///     封包内置的默认全局编码
        /// </summary>
        public EncodingType OverAllEncodingType
        {
            get
            {
                return AppSetting.Instance.PvfConfig.DefaultEncoding;
            }
            set
            {
                AppSetting.Instance.PvfConfig.DefaultEncoding = value;
                this.DoNotify(nameof(OverAllEncodingType));
                if (!PvfIsOpen)
                {
                    return;
                }
                if (Strtable == null)
                    return;
                if (ContainerFormat == PvfContainerFormat.NewNkpi)
                    return;

                var stringtableFile = GetFile("stringtable.bin");
                if (Strtable.IsStringTableUpdated) //update string table if updated
                    stringtableFile?.WriteFileData(Strtable.CreateStringTable());
                if (stringtableFile != null)
                    Strtable?.Loadstringtable(stringtableFile.Data, value, this);

                var stringViewFile = GetFile("n_string.lst");
                if (stringViewFile != null)
                    Strview?.InitStringData(stringViewFile, this, value);
            }
        }

        /// <summary>
        /// 获取物品代码
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public int? GetItemCode(string filePath)
        {
            this.FileList.TryGetValue(filePath, out var file);
            return GetItemCode(file);
        }

        /// <summary>
        /// 获取物品代码
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public int? GetItemCode(PvfFile? file)
        {
            return file == null ? null : file.ItemCode;
        }

        public HashSet<int> GetItemCodes(IEnumerable<string> fileList)
        {
            HashSet<int> conHas = new();
            foreach (var item in fileList)
            {
                FileList.TryGetValue(item, out PvfFile? file);
                if (file != null && file.ItemCode != null)
                {
                    conHas.Add(file.ItemCode.Value);
                }
            }

            return conHas.ToHashSet();
        }

        public IEnumerable<string> GetFiles(string path, PvfFileType? fileType)
        {
            if (fileType == null)
            {
                return GetFiles(path);
            }
            if (string.IsNullOrEmpty(path))
            {
                return this.FileList.Keys;
            }
            var path1 = Utools.PathsHelper.PathFix(path);
            List<string> fileList = new List<string>();
            foreach (var row in FileList)
            {
                if (row.Value.FileType == fileType.Value && Utools.PathsHelper.IsPathMatch(row.Key, path1))
                {
                    fileList.Add(row.Key);
                }
            }
            return fileList;
        }

        public IEnumerable<string> GetFiles(PvfFileType fileType)
        {
            if (FileList == null) return new List<string>();
            return FileList.Where(it => it.Value.FileType == fileType).Select(it => it.Key);
        }

        public IEnumerable<string> GetFiles(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return this.FileList.Keys;
            }
            var path1 = Utools.PathsHelper.PathFix(path);
            return (from item in FileList
                    where Utools.PathsHelper.IsPathMatch(item.Key, path1)

                    select item.Key);
        }

        public PvfFile[] GetFileObjs(string path)
        {
            var path1 = Utools.PathsHelper.PathFix(path);
            return (from item in FileList
                    where Utools.PathsHelper.IsPathMatch(item.Key, path1)
                    select item.Value).ToArray();
        }

        public PvfFile GetFile(string filePath)
        {
            if (filePath == null) return null;
            return FileList.TryGetValue(filePath.Replace('\\', '/').ToLower(), out var file) ? file : null;
        }

        public List<PvfFile> GetFiles(IEnumerable<string> paths)
        {
            List<PvfFile> files = new();
            foreach (var filePath in paths)
            {
                if (FileList.TryGetValue(filePath, out PvfFile? file))
                {
                    files.Add(file);
                }
            }
            return files;
        }

        public bool FileAny(string filePath)
        {
            return FileList.ContainsKey(filePath);
        }

        public abstract bool SaveFileText(string filePath, string fileText, EncodingType? encoding = null);

        public abstract bool SaveFileText(PvfFile file, string fileText, EncodingType? encoding = null);

        public abstract string GetItemName(string filePath);

        public abstract string GetItemName(PvfFile file);
    }
}
