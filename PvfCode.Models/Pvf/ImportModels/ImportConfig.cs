using Newtonsoft.Json;
using PvfCode.Models.Pvf.Enums;
using System.Collections.Concurrent;

namespace PvfCode.Models.Pvf.ImportModels
{
    [JsonObject(MemberSerialization.OptOut)]
    public class ImportConfig : ModelBase
    {
        private bool _CompileChinaPvfScriptFile;
        /// <summary>
        /// 编译国服脚本文件
        /// </summary>
        public bool CompileChinaPvfScriptFile
        {
            get { return _CompileChinaPvfScriptFile; }
            set { _CompileChinaPvfScriptFile = value; this.DoNotify(nameof(CompileChinaPvfScriptFile)); }
        }

        private bool _CompileChinaAni;
        /// <summary>
        /// 编译国服ANI文件
        /// </summary>
        public bool CompileChinaAni
        {
            get { return _CompileChinaAni; }
            set { _CompileChinaAni = value; this.DoNotify(nameof(CompileChinaAni)); }
        }


        private bool _ImportSuccessFilePathListAddToSearchPanel;
        /// <summary>
        /// 导入成功后文件列表添加到查找视图
        /// </summary>
        public bool ImportSuccessFilePathListAddToSearchPanel
        {
            get { return _ImportSuccessFilePathListAddToSearchPanel; }
            set { _ImportSuccessFilePathListAddToSearchPanel = value; this.DoNotify(nameof(ImportSuccessFilePathListAddToSearchPanel)); }
        }


        public ImportConfig()
        {
            ResSet();
        }

        /// <summary>
        /// 要导入的文件集合
        /// </summary>
        [JsonIgnore]
        public HashSet<ImportFileItem> SourceFiles { get; set; }

        private string _TargetPath;

        /// <summary>
        /// 导入目标目录
        /// </summary>
        public string TargetPath
        {
            get
            {
                if (_TargetPath == null) _TargetPath = string.Empty;

                return _TargetPath;
            }
            set { _TargetPath = value; this.DoNotify(nameof(TargetPath)); }
        }

        private bool _CompileScript;

        /// <summary>
        ///     编译脚本文件
        /// </summary>
        public bool CompileScript
        {
            get { return _CompileScript; }
            set { _CompileScript = value; this.DoNotify(nameof(CompileScript)); }
        }

        private bool _CompileBinaryAni;

        /// <summary>
        ///     编译二进制ani
        /// </summary>
        public bool CompileBinaryAni
        {
            get { return _CompileBinaryAni; }
            set { _CompileBinaryAni = value; this.DoNotify(nameof(CompileBinaryAni)); }
        }

        private bool _ConvertToTraditionalChinese;

        /// <summary>
        ///     转换繁体
        /// </summary>
        public bool ConvertToTraditionalChinese
        {
            get { return _ConvertToTraditionalChinese; }
            set { _ConvertToTraditionalChinese = value; this.DoNotify(nameof(ConvertToTraditionalChinese)); }
        }

        public void ResSet()
        {
            Operation = FileOperation.Cover;
            TargetPath = null;
            CompileScript = true;
            CompileBinaryAni = true;
            ConvertToTraditionalChinese = false;
            FileTypes = null;
            RemoveOrKeepFileType = RemoveOrKeepFileType.排除;
            SourceFiles = null;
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

        /// <summary>
        /// 要导入的本次磁盘文件路径转换
        /// </summary>
        /// <param name="diskFiles"></param>
        public async Task DiskFileListToImportItems(List<string> diskFiles)
        {
            string dir = diskFiles[0].Remove(diskFiles[0].LastIndexOf('\\'));
            ConcurrentDictionary<string, ImportFileItem> newFiles = new();

            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 200,
            };

            await Parallel.ForEachAsync(diskFiles, options, async (path, ct) =>
            {
                if (Directory.Exists(path))//是目录
                {
                    var directoryInfo = new DirectoryInfo(path);
                    var files = directoryInfo.GetFiles("*.*", SearchOption.AllDirectories);
                    await Parallel.ForEachAsync(files, options, async (t, ct2) =>
                    {
                        AddDiskFilesDic(t.FullName, dir, newFiles);
                    });
                }
                else if (File.Exists(path))
                {
                    AddDiskFilesDic(path, dir, newFiles);
                }
            });
            this.SourceFiles = newFiles.Values.ToHashSet();
        }

        private void AddDiskFilesDic(string filePath, string dir, ConcurrentDictionary<string, ImportFileItem> newFIles)
        {
            if (!newFIles.ContainsKey(filePath))
            {
                var item = new ImportFileItem(filePath, dir);
                if (!string.IsNullOrEmpty(this.TargetPath))
                {
                    item.TreeFullPath = TargetPath + item.FilePath.Replace('\\', '/').ToLower();
                }
                else
                {
                    item.TreeFullPath = item.FilePath.Replace('\\', '/').ToLower(); ;
                    if (item.TreeFullPath[0] == '/')
                    {
                        item.TreeFullPath = item.TreeFullPath.Remove(0, 1);
                    }
                }

                newFIles.TryAdd(filePath, item);
            }
        }
    }
}