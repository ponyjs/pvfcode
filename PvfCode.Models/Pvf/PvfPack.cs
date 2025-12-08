using Newtonsoft.Json;
using PvfCode.Models.Pvf.Enums;
using System.Runtime.InteropServices;
using System.Text;
using Utools;


namespace PvfCode.Models.Pvf
{
    internal class PackEventArgs : EventArgs
    {
        public PvfPack Pack;

        public PackEventArgs(PvfPack pack)
        {
            Pack = pack;
        }
    }
    public struct RDARHash
    {
        public int NameOffset;
        public int PathOffset;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RDARHash_unused
    {
        public int PathOffset;
    }
    public class RDAREntity
    {
        public int NameOffset { get; set; }
        public int PathOffset { get; set; }
        public uint GroupIndex { get; set; }
        public uint InnerOffset { get; set; }
        public uint Size { get; set; }
        public int Type { get; set; } // 1: compiled file, 3: .str .lua .xui plaintext

        public byte[] FileDataInGroup;

        public string file_full_path = "";
    }

    public class RDARGroup
    {
        public uint ChunkOffset { get; set; }
        public uint DecSize { get; set; }
    }
    public struct PackHeadCN
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
        public byte[] Magic;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] Checksum;
        public uint EntityCount;
        public uint Unknown2;
        public uint DataSize;
        public uint GroupIndexCount;
        public uint HashSize;
        public uint StrSize;

        public static PackHeadCN FromBytes(byte[] data)
        {
            PackHeadCN head;
            GCHandle handle = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                head = (PackHeadCN)Marshal.PtrToStructure(handle.AddrOfPinnedObject(), typeof(PackHeadCN));
            }
            finally
            {
                handle.Free();
            }
            return head;
        }
    }

    public abstract partial class PvfPack : ModelBase
    {

        public PackHeadCN headCN;

        public List<RDAREntity> PvfEntities = new List<RDAREntity>();

        public List<RDARGroup> pvfGroup = new List<RDARGroup>();

        public List<byte[]> stringA = new List<byte[]>();

        public List<ushort[]> stringW = new List<ushort[]>();

        public Dictionary<uint, byte[]>mapdata = new Dictionary<uint, byte[]>();


        public List<RDARHash> pvfFilePathHash = new List<RDARHash>();

        public Dictionary<string, uint> file_path_map = new Dictionary<string, uint>();

        public Dictionary<string, uint> file_name_map = new Dictionary<string, uint>();

        public Dictionary<string, RDARHash> hash_map = new Dictionary<string, RDARHash>();

        public Dictionary<string, RDARHash_unused> hash_unused_map = new Dictionary<string, RDARHash_unused>();

        public List<RDARHash_unused> pvfAllPathHash = new List<RDARHash_unused>();
        public byte[] pvfDatas { get; set; }

        public byte[] NewPvfDatas { get; set; }

        public List<RDARGroup> new_groups = new List<RDARGroup>();

        public virtual string GetStringByOffset(int tableId)
        {
            // 如果默认实现用不到，可以直接抛异常或返回 null
            throw new NotImplementedException();
            // 或 return null;
        }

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
        public EquipmentPartSetTable EquipmentPartSetTable { get; set; }
        //public bool Working { get; set; }
        public PvfPack()
        {
            Strtable = new Stringtable(this);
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
                if (Strtable.IsStringTableUpdated) //update string table if updated
                    GetFile("stringtable.bin")?.WriteFileData(Strtable.CreateStringTable());
                Strtable?.Loadstringtable(GetFile("stringtable.bin").Data, value, this);
                Strview?.InitStringData(GetFile(AppSetting.Instance.PvfConfig.StringLstFileName), this, value);
            }
        }
        public void ChangeVersion(string encoding)
        {
            lock (this)
            {


                foreach (var config in AppSetting.Instance.pvfPackKeyList)
                {
                    if (config.version == encoding)
                    {
                        AppSetting.Instance.pvfPackKey = config;
                    }
                }
            }
        }
        public PvfVersionType VersionType {
            get
            {
                if (AppSetting.Instance.pvfkeysload == false)
                    InitPvfKeysInfile();
                string v = ((int)AppSetting.Instance.PvfConfig.DefaultVersionType).ToString();
                ChangeVersion(v);
                return AppSetting.Instance.PvfConfig.DefaultVersionType;
            }
            set
            {
                if (AppSetting.Instance.pvfkeysload == false)
                    InitPvfKeysInfile();
                AppSetting.Instance.PvfConfig.DefaultVersionType = value;
                this.DoNotify(nameof(VersionType));
                string v = ((int)AppSetting.Instance.PvfConfig.DefaultVersionType).ToString();
                ChangeVersion(v);
                if (!PvfIsOpen)
                {
                    return;
                }

            }
        }
        private async Task InitPvfKeysInfile()
        {
            string url = "http://114.132.122.223:9797/pvfkeys.json";

            using (HttpClient client = new HttpClient())
            {
                string jsonData = await client.GetStringAsync(url);
                // 后续处理 jsonData
                // 反序列化为对象列表
                AppSetting.Instance.pvfPackKeyList = JsonConvert.DeserializeObject<List<RDAREncodeKey>>(jsonData);

                if (AppSetting.Instance.pvfPackKeyList.Count > 0)
                {
                    AppSetting.Instance.pvfPackKey = AppSetting.Instance.pvfPackKeyList[0];

                }
                AppSetting.Instance.pvfkeysload = true;
            }
        }

        //private void InitPvfKeysInfile()
        //{
        //    string jsonFilePath = "config\\pvfkeys.json";
        //    string jsonData = File.ReadAllText(jsonFilePath);

        //    // 反序列化为对象列表
        //    AppSetting.Instance.pvfPackKeyList = JsonConvert.DeserializeObject<List<RDAREncodeKey>>(jsonData);

        //    if (AppSetting.Instance.pvfPackKeyList.Count > 0)
        //    {
        //        AppSetting.Instance.pvfPackKey = AppSetting.Instance.pvfPackKeyList[0];

        //    }
        //    AppSetting.Instance.pvfkeysload = true;
        //    //jsonFilePath = "config\\TextEditor.json";
        //    //jsonData = File.ReadAllText(jsonFilePath);
        //    //Config.Instance.TextEditorTypeBySelf = JsonConvert.DeserializeObject<List<TextEditorTypeBySelf>>(jsonData);

        //    //jsonFilePath = "config\\LableShowName.json";
        //    //jsonData = File.ReadAllText(jsonFilePath);
        //    //var lists = JsonConvert.DeserializeObject<List<LabeledTextEditor>>(jsonData);
        //    //foreach (var List in lists)
        //    //{
        //    //    if (!Config.Instance.PvfLableShowName.ContainsKey(List.lable))
        //    //    {
        //    //        Config.Instance.PvfLableShowName.Add(List.lable, List.name);
        //    //    }
        //    //}
        //}

        public bool IsAscii(string input)
        {
            foreach (char c in input)
            {
                if (c > 127) // 检查是否超出 ASCII 范围
                {
                    return false;
                }
            }
            return true; // 所有字符都在 ASCII 范围内
        }
        public int GetStringALen()
        {
            int result = 0;
            foreach (var str in stringA)
            {
                result += str.Length;
            }
            return result;
        }
        public void AppendStringA(string str)
        {
            byte[] addData = Encoding.UTF8.GetBytes(str);
            byte[] finaleData = new byte[stringA[0].Length + addData.Length];  // 正确计算总长度

            // 1. 先拷贝原数据（stringA[0]）
            Array.Copy(stringA[0], 0, finaleData, 0, stringA[0].Length);

            // 2. 再追加新数据（addData）
            Array.Copy(addData, 0, finaleData, stringA[0].Length, addData.Length);  // 注意用 addData.Length

            stringA[0] = finaleData;  // 替换原数组
            //stringA.Add(Encoding.UTF8.GetBytes(str));
        }
        public static ushort[] ConvertStringToUShortArray(string input)
        {
            if (string.IsNullOrEmpty(input))
                throw new ArgumentException("输入字符串不能为空");


            char[] charArray = input.ToCharArray();

            ushort[] result = new ushort[charArray.Length];

            for (int i = 0; i < charArray.Length; i++)
            {
                result[i] = (ushort)charArray[i]; // 将字符转换为 ushort
            }

            return result;
        }
        public void AppendStringW(string str)
        {
            ushort[] addData = ConvertStringToUShortArray(str);
            ushort[] finaleData = new ushort[stringW[0].Length + addData.Length];  // 正确计算总长度

            // 1. 先拷贝原数据（stringA[0]）
            Array.Copy(stringW[0], 0, finaleData, 0, stringW[0].Length);

            // 2. 再追加新数据（addData）
            Array.Copy(addData, 0, finaleData, stringW[0].Length, addData.Length);  // 注意用 addData.Length

            stringW[0] = finaleData;
            //stringW[0].Append(ConvertStringToUShortArray(str));
            //stringW.Add(ConvertStringToUShortArray(str));

        }
       
        public int GetStringWLen()
        {
            int result = 0;
            foreach (var str in stringW)
            {
                result += str.Length;
            }
            return result;
        }
        public uint AddStringToPackString(string data)
        {
            string tempString = data + "\0";
            if (IsAscii(data))
            {
                uint off = (uint)GetStringALen() * 2;
                AppendStringA(tempString);
                Strtable.all_string_info[data] = off;
                return off;
            }
            else
            {
                uint off = (uint)GetStringWLen() * 2 + 1;
                AppendStringW(tempString);
                Strtable.all_string_info[data] = off;
                return off;
            }
        }
      
        public void InitFileEntity(PvfFile _file)
        {

            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                return;
            if (_file.FileEntity.file_full_path == "")
                _file.FileEntity.file_full_path = _file.FileName;
            if (FileList.ContainsKey(_file.FileEntity.file_full_path))
            {
                _file.FileEntity.PathOffset = FileList[_file.FileEntity.file_full_path].FileEntity.PathOffset;
                _file.FileEntity.NameOffset = FileList[_file.FileEntity.file_full_path].FileEntity.NameOffset;
            }
            else
            {
                if (file_name_map.ContainsKey(_file.ShortName))
                    _file.FileEntity.NameOffset = (int)file_name_map[_file.ShortName];
                else
                {
                    _file.FileEntity.NameOffset = (int)AddStringToPackString(_file.ShortName); ;
                    file_name_map.Add(_file.ShortName, (uint)_file.FileEntity.NameOffset);
                }

                if (_file.DirectoryName == "")
                {
                    _file.FileEntity.PathOffset = -1;
                }
                else
                {
                    if (file_path_map.ContainsKey(_file.DirectoryName))
                        _file.FileEntity.PathOffset = (int)file_path_map[_file.DirectoryName];
                    else
                    {
                        _file.FileEntity.PathOffset = (int)AddStringToPackString(_file.DirectoryName);
                        file_path_map.Add(_file.DirectoryName, (uint)_file.FileEntity.PathOffset);
                    }
                }

                if (!hash_unused_map.ContainsKey(_file.ShortName))
                {
                    RDARHash_unused new_unsed_hash = new RDARHash_unused
                    {
                        PathOffset = _file.FileEntity.NameOffset
                    };
                    hash_unused_map.Add(_file.ShortName, new_unsed_hash);
                }
                if (!hash_unused_map.ContainsKey(_file.DirectoryName) && _file.FileEntity.PathOffset != -1)
                {
                    RDARHash_unused new_unsed_hash = new RDARHash_unused
                    {
                        PathOffset = _file.FileEntity.PathOffset
                    };
                    hash_unused_map.Add(_file.DirectoryName, new_unsed_hash);
                }
                if (!hash_map.ContainsKey(_file.FileName))
                {
                    RDARHash new_hash = new RDARHash
                    {
                        NameOffset = _file.FileEntity.NameOffset,
                        PathOffset = _file.FileEntity.PathOffset
                    };
                    hash_map.Add(_file.FileName, new_hash);
                }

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

            //var path1 = Utools.PathsHelper.PathFix(path);
            //return (from item in FileList
            //        where Utools.PathsHelper.IsPathMatch(item.Key, path1)
            //        select item.Key).ToArray();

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