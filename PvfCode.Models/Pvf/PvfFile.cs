using Collections.Pooled;
using DevExpress.Mvvm.Native;
using Microsoft.IdentityModel.Tokens;
using Microsoft.WindowsAPICodePack.COMNative.MediaDevices;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Attributes;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Models.Pvf.Enums.Stackable;
using PvfCode.Models.Pvf.ScriptEnums;
using System.Collections.Concurrent;
using System.Drawing;
using System.Text;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Media.TextFormatting;
using System.Xml;
using System.Xml.Linq;
using WinCopies.Util;

namespace PvfCode
{
    public class PvfFile : ModelBase, ICloneable
    {
        public PvfFile()
        {
            this.IsNewFile = true;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85)
            {
                FileEntity = new RDAREntity();
                //FileEntity.Type = GetFileType;
            }
            IsUpdated = true;
        }

        /// <summary>
        ///     Init File by name
        /// </summary>
        /// <param name="fileName"></param>
        public PvfFile(string fileName)
        {

            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                FileName = fileName;
                FileNameBytes = Encoding.GetEncoding(0x3b5).GetBytes(FileName);
                FileNameBytesChecksum = DataHelper.GetFileNameHashCode(FileNameBytes);
                Checksum = FileNameBytesChecksum;
                this.IsNewFile = true;
                IsUpdated = true;
            }
            else {
                FileName = fileName;
                FileNameBytes = Encoding.GetEncoding(0x3b5).GetBytes(FileName);
                FileNameBytesChecksum = DataHelper.GetFileNameHashCode(FileNameBytes);
                Checksum = FileNameBytesChecksum;
                FileEntity = new RDAREntity();
                //FileEntity.Type = IsType3Files ? 3 : 1;
                FileEntity.Type = GetFileType;
                FileEntity.file_full_path = fileName;
                IsUpdated = true;
                this.IsNewFile = true;
            }
            
        }

        public RDAREntity FileEntity;
        
        /// <summary>
        ///     初始化文件
        /// </summary>
        /// <param name="fileNameChecksum"></param>
        /// <param name="fileNameBytes"></param>
        /// <param name="dataLen"></param>
        /// <param name="checksum"></param>
        /// <param name="offset"></param>
        public PvfFile(uint fileNameChecksum, byte[] fileNameBytes, int dataLen, uint checksum, int offset)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                FileNameBytesChecksum = fileNameChecksum;
                FileNameBytes = fileNameBytes;
                DataLen = dataLen;
                Checksum = checksum;
                Offset = offset;
            }
            //else
            //{
            //    FileName = fileName;
            //    FileEntity = new RDAREntity();
            //    FileEntity.Type = IsType3Files ? 3 : 1;
            //    FileEntity.file_full_path = fileName;
            //    IsUpdated = true;
            //}
        }
        public PvfFile(RDAREntity fileEntity)
        {
            FileEntity = fileEntity;
            FileName = fileEntity.file_full_path;

            //FileNameBytes = Encoding.GetEncoding(0x3b5).GetBytes(FileName);
            //FileNameBytesChecksum = DataHelper.GetFileNameHashCode(FileNameBytes);
            //Checksum = FileNameBytesChecksum;
            _data = FileEntity.FileDataInGroup;
            DataLen = (int)FileEntity.Size;
        
            IsUpdated = false;
            HasContentChanged = false;
            ActualStringOffsetsPreferred = false;
        }
        /// <summary>
        /// 物品代码
        /// </summary>
        public int? ItemCode { get; 

            set; }

        public byte[] FileNameBytes { get; set; }
        public int FileNameLen => FileNameBytes.Length;
        private byte[] _data;
        private Func<byte[]>? _dataLoader;
        private readonly object _dataLock = new();

        public byte[] Data
        {
            get
            {
                if (_data == null && _dataLoader != null && DataLen > 0)
                {
                    lock (_dataLock)
                    {
                        if (_data == null && _dataLoader != null)
                        {
                            _data = _dataLoader();
                            if (FileEntity != null)
                            {
                                FileEntity.FileDataInGroup = _data;
                            }
                        }
                    }
                }

                return _data;
            }
            private set
            {
                _data = value;
            }
        }

        public bool IsDataLoaded => _data != null;
        public int DataLen { get; set; }

        private bool _HasContentChanged;

        /// <summary>
        /// 是否已用该文件的实际引用偏移覆盖过字符串索引。
        /// </summary>
        public bool ActualStringOffsetsPreferred { get; set; }

        /// <summary>
        /// 文件内容是否发生变更。仅用于新版PVF保存优化，不等同于 IsUpdated。
        /// </summary>
        public bool HasContentChanged
        {
            get
            {
                return _HasContentChanged;
            }
            set
            {
                _HasContentChanged = value;
                this.DoNotify(nameof(HasContentChanged));
            }
        }

        /// <summary>
        /// 偏移 长度由Int修改为long以适配超大型PVF (2GB以上)
        /// </summary>
        public long Offset { get; set; }

        public uint Checksum { get; set; }
        public uint FileNameBytesChecksum { get; set; }

        private bool _IsUpdated;

        /// <summary>
        ///     文件更新情况
        /// </summary>
        public bool IsUpdated
        {
            get
            {
                return _IsUpdated;
            }

            set
            {
                _IsUpdated = value;
                this.DoNotify(nameof(IsUpdated));
            }
        }

        /// <summary>
        ///     文件名
        /// </summary>
        public string FileName
        {

            get
            {
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                {
                    return Encoding.GetEncoding(0x3b5)
                    .GetString(FileNameBytes)
                    .TrimEnd(new char[1]); // Replace('\\', '/').ToLower()
                }
                else {
                    return _fileName;
                }
            }
           
            set
            {
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                {
                    FileNameBytes = Encoding.GetEncoding(0x3b5).GetBytes(value.Replace('\\', '/').ToLower());
                    FileNameBytesChecksum = DataHelper.GetFileNameHashCode(FileNameBytes);
                    if (DataLen > 0)
                        Checksum = PvfAlgorithmHelper.CreateBuffKey(Data, GetBlockLength(), FileNameBytesChecksum);
                    IsUpdated = true;
                }
                else {
                    _fileName = value;
                    IsUpdated = true;
                }
            }
        }
        private string _fileName { get; set; }
       
        /// <summary>
        ///     取文件短名
        /// </summary>
        public string ShortName
        {
            get
            {
                //var fileName = FileName;
                return System.IO.Path.GetFileName(FileName);
            }
        }

        //像下面的两个变量 可以优化 仅保留一个

        /// <summary>
        ///     取文件路径
        /// </summary>
        public string DirectoryName
        {
            get
            {
                var fileName = FileName;
                return fileName.LastIndexOf('/') > 0 ? fileName.Substring(0, fileName.LastIndexOf('/')) : string.Empty;
            }
        }

        /// <summary>
        /// 路径头部 例如：equipent 不包含'/'
        /// </summary>
        public string FilePathHeader
        {
            get
            {
                string fileNmae = this.FileName;
                int index = fileNmae.IndexOf('/');
                return index > 0 ? fileNmae.Substring(0, index) : string.Empty;
            }
        }

        /// <summary>
        /// 技能文件 lst ItemPath 因为技能文件是区分大小写的 故此单独存放一份
        /// </summary>
        public string? SkillLstItemPath
        {
            get; set;
        }

        ///// <summary>
        ///// 创建时间
        ///// </summary>
        //public DateTime? CreateTime
        //{
        //    get;set;
        //}
        ///// <summary>
        ///// 删除时间
        ///// </summary>
        //public DateTime? UpdateTime
        //{
        //    get;set;
        //}
        /// <summary>
        ///     判断文件是否为脚本文件
        /// </summary>
        public bool IsScriptFile
        {
            get {
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                {
                    return Data?.Length >= 2 && BitConverter.ToUInt16(Data, 0) == 0xd0b0;
                }
                else { 
                    return !IsType3Files;
                }
            }
            set { 

            }
        }
        

        /// <summary>
        ///     判断文件是否为二进制ANI文件
        /// </summary>
        public bool IsBinaryAniFile => !IsScriptFile && FileName.EndsWith(".ani");

        //public bool IsType3Files => FileName.EndsWith(".lua") || FileName.EndsWith(".xui") || FileName.EndsWith(".str") || FileName.EndsWith(".cos") || FileName.EndsWith(".ctp");
        public bool IsType3Files
        {
            get
            {
                return FileEntity.Type != 1;
            }
        }
        public int GetFileType
        {
            get
            {
                if (FileName.EndsWith(".lua") || FileName.EndsWith(".xui") || FileName.EndsWith(".str") || FileName.EndsWith(".cos")|| FileName.EndsWith(".atlas")|| FileName.EndsWith(".json"))
                {
                    return 3;
                }
                else if (FileName.EndsWith(".ctp") || FileName.EndsWith(".skel"))
                {
                    return 4;
                }
                else { 
                    return 1;
                }
            }
        }
        /// <summary>
        /// 扩展名
        /// </summary>
        public string Extension
        {
            get
            {
                return System.IO.Path.GetExtension(FileName);
            }
        }

        private bool _IsNewFile;

        /// <summary>
        /// 是全新创建的文件
        /// </summary>
        public bool IsNewFile
        {
            get
            {
                return _IsNewFile;
            }
            set
            {
                _IsNewFile = value;
                this.DoNotify(nameof(IsNewFile));
            }
        }

        public PvfFileType FileType
        {
            get
            {
                string ex = System.IO.Path.GetExtension(FileName);
                return AppSetting.Instance.PvfConfig.GetPvfFileType(ex);
            }
        }

        public int GetBlockLength()
        {
            return (DataLen + 3) & -4;
        }

        public void WriteFileData(byte[] fileData)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                DataLen = fileData.Length;
                if (DataLen <= 0) return;
                Data = new byte[GetBlockLength()];
                Buffer.BlockCopy(fileData, 0, Data, 0, DataLen);
                Checksum = PvfAlgorithmHelper.CreateBuffKey(Data, GetBlockLength(), FileNameBytesChecksum);
                IsUpdated = true;
                HasContentChanged = true;
                ActualStringOffsetsPreferred = false;
            }
            else {
                _dataLoader = null;
                FileEntity.Size = (uint)fileData.Length;
                if (FileEntity.Size <= 0)
                {
                    FileEntity.Size = 0;
                    FileEntity.FileDataInGroup = new byte[FileEntity.Size];
                    Data = FileEntity.FileDataInGroup;
                    DataLen = 0;
                    IsUpdated = true;
                    HasContentChanged = true;
                    ActualStringOffsetsPreferred = false;
                    return;
                }
                FileEntity.FileDataInGroup = new byte[FileEntity.Size];
                Buffer.BlockCopy(fileData, 0, FileEntity.FileDataInGroup, 0, (int)FileEntity.Size);
                Data = FileEntity.FileDataInGroup;
                DataLen = (int)FileEntity.Size;
                //Checksum = PvfAlgorithmHelper.CreateBuffKey(Data, GetBlockLength(), FileNameBytesChecksum);
                IsUpdated = true;
                HasContentChanged = true;
                ActualStringOffsetsPreferred = false;
            }
        }

        public void InitFile(byte[] bytes)
        {
            // if (DataLen <= 0)
            //     return;
            _dataLoader = null;
            Data = bytes; //new byte[TrueLen];
            //Buffer.BlockCopy(bytes, Offset, Data, 0, TrueLen);
            Data = PvfAlgorithmHelper.DecryptionPvf(Data, GetBlockLength(), Checksum);

            for (var x = 0; x < GetBlockLength() - DataLen; x++)
                Data[DataLen + x] = 0;

            HasContentChanged = false;
            ActualStringOffsetsPreferred = false;
        }

        /// <summary>
        ///     create new file from copy
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="name"></param>
        public void InitNewCopyFile(byte[] bytes, string name)
        {
            Rename(name);
            if (bytes != null)
                WriteFileData(bytes);
        }

        public void Rename(string newFileName)
        {
            FileName = newFileName;
            IsUpdated = true;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85)
            {
                FileEntity.file_full_path = FileName;
                //FileEntity.Type = IsType3Files ? 3 : 1;
                FileEntity.Type = GetFileType;
            }
        }

        public void SetDataLoader(Func<byte[]> dataLoader)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
            {
                return;
            }

            _dataLoader = dataLoader;
            _data = null;
            if (FileEntity != null)
            {
                FileEntity.FileDataInGroup = null;
            }
            ActualStringOffsetsPreferred = false;
        }

        public void MarkSaved()
        {
            IsUpdated = false;
            IsNewFile = false;
            HasContentChanged = false;
            ActualStringOffsetsPreferred = false;
        }

        public override string ToString()
        {
            return FileName;
        }

        public string GetFilePathHeader(string filePath)
        {
            int index = filePath.IndexOf('/');
            return index > 0 ? filePath.Substring(0, index) : null;
        }

        /// <summary>
        /// lst文件 Item 右边路径合成完整路径
        /// </summary>
        /// <param name="itemPath"></param>
        /// <returns></returns>
        public string LstItemPathToFilePath(string itemPath)
        {
            string header = this.FilePathHeader;
            return header + '/' + itemPath;
        }

        /// <summary>
        /// 是否为 技能 .lst文件
        /// </summary>
        public bool IsSkillLst()
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
            {
                return this.FileType == PvfFileType.lst && this.FilePathHeader == "skill";
            }
            else {
                return this.FileType == PvfFileType.lst && this.FilePathHeader == "skill";
            }
                
        }

        /// <summary>
        /// 获取lst文件头部 对应代码表的文件路径dic
        /// </summary>
        /// <returns></returns>
        public string GetLstPathHeader()
        {
            if (this.FileType == PvfFileType.skl)
            {
                var fileName = this.FileName;
                int index = fileName.IndexOf('/');
                if (index != -1)
                {
                    index = fileName.IndexOf('/', index + 1);
                    if (index != -1)
                    {
                        //var re = fileName.Substring(0, index);
                        return fileName.Substring(0, index);
                    }
                }

                return this.FilePathHeader;
            }
            else
            {
                return this.FilePathHeader;
            }
        }

        public KeyValuePair<int, string>? ToLstItem()
        {
            if (this.ItemCode == null)
            {
                return null;
            }

            string fileName = this.FileName;

            var itemPath = this.FileType == PvfFileType.skl ? this.SkillLstItemPath : fileName.Remove(0, (this.GetFilePathHeader(fileName) + '/').Length);
            if (itemPath == null) return null;

            return new KeyValuePair<int, string>(this.ItemCode.Value, itemPath);
        }

        /// <summary>
        /// 获取StringView引用
        /// </summary>
        public void GetStringViewQuote(ConcurrentBag<KeyValuePair<int, int>> list, Stringtable stringtable)
        {
            if (Data != null && DataLen >= 7)
            {
                for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    //var data = BitConverter.ToInt32(Data, index + 1);
                    switch (type)
                    {
                        case 10:
                            int currentIndex = index + 1;

                            list.Add(new KeyValuePair<int, int>(BitConverter.ToInt32(this.Data, index - 4), BitConverter.ToInt32(Data, currentIndex)));
                            continue;
                    }
                }
            }
        }

        /// <summary>
        /// 查找 stringView某个ID被引用的数量
        /// </summary>
        /// <param name="stringtable"></param>
        /// <returns></returns>
        public int FindStringViewQuote(Stringtable stringtable, int viewId, int strTabId)
        {
            int number = 0;
            if (Data != null && DataLen >= 7)
            {
                for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    //var data = BitConverter.ToInt32(Data, index + 1);
                    switch (type)
                    {
                        case 10:
                            int currentIndex = index + 1;
                            if (BitConverter.ToInt32(this.Data, index - 4) == viewId && BitConverter.ToInt32(Data, currentIndex) == strTabId)
                            {
                                lock (this)
                                {
                                    number++;
                                }
                            }
                            continue;
                    }
                }
            }
            return number;
        }

        public PooledList<int> GetStringDatas()
        {
            PooledList<int> list = new();
            if (Data != null && DataLen >= 7)
                for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    var data = BitConverter.ToInt32(Data, index + 1);
                    HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection,
                        10,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommand,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommandSeparator
                    };

                    if (accepted.Contains(type))
                    {
                        list.Add(data);
                        continue;
                    }
                    //switch (type)
                    //{
                    //    case 5:
                    //    case 10:
                    //    case 7:
                    //    case 6:
                    //    case 8:
                    //        list.Add(data);
                    //        continue;
                    //}
                }
            return list;
        }

        public void GetStringDatas(ConcurrentBag<int> list)
        {
            if (Data != null && DataLen >= 7)
                for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    var data = BitConverter.ToInt32(Data, index + 1);
                    HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection,
                        10,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommand,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommandSeparator
                    };

                    if (accepted.Contains(type))
                    {
                        list.Add(data);
                        continue;
                    }
                    //switch (type)
                    //{
                    //    case 5:
                    //    case 10:
                    //    case 7:
                    //    case 6:
                    //    case 8:
                    //        list.Add(data);
                    //        continue;
                    //}
                }
        }

        public string ToLstItemString()
        {
            if (this.ItemCode == null)
            {
                return null;
            }
            string fileName = this.FileName;
            var itemPath = this.FileType == PvfFileType.skl ? this.SkillLstItemPath : fileName.Remove(0, (this.GetFilePathHeader(fileName) + '/').Length);
            if (itemPath == null) return null;
            if (itemPath == null) return null;
            return ItemCode + "\t" + itemPath;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public PvfFile CloneData()
        {
            return (PvfFile)this.Clone();
        }

        /// <summary>
        /// 重构name索引
        /// </summary>
        /// <param name="dic"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void ReconstructNameReferenceData(Dictionary<int, int> dic)
        {
            if (Data != null && DataLen >= 7)
            {
                var olData = this.Data.ToArray();
                for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < DataLen - 4; i += 5)
                {
                    var type = Data[i];
                    HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection,
                        10,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeString,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommand,
                        (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeCommandSeparator
                    };

                    if (accepted.Contains(type))
                    {
                        var currentIndex = i + 1;
                        if (dic.TryGetValue(BitConverter.ToInt32(olData, currentIndex), out int newVal))
                        {
                            var newBytes = BitConverter.GetBytes((uint)newVal);
                            Buffer.BlockCopy(newBytes, 0, this.Data, currentIndex, newBytes.Length);
                            HasContentChanged = true;
                            ActualStringOffsetsPreferred = false;
                            if (!this.IsUpdated)
                            {
                                IsUpdated = true;
                            }
                        }
                        continue;
                    }
                    //switch (type)
                    //{
                    //    case 5:
                    //    case 10:
                    //    case 7:
                    //    case 6:
                    //    case 8:
                    //        var currentIndex = i + 1;
                    //        if (dic.TryGetValue(BitConverter.ToInt32(olData, currentIndex), out int newVal))
                    //        {
                    //            var newBytes = BitConverter.GetBytes((uint)newVal);
                    //            Buffer.BlockCopy(newBytes, 0, this.Data, currentIndex, newBytes.Length);
                    //            if (!this.IsUpdated)
                    //            {
                    //                IsUpdated = true;
                    //            }
                    //        }
                    //        continue;
                    //}
                }
            }
        }

        /// <summary>
        /// 获取品级 [rarity]
        /// </summary>
        /// <returns></returns>
        public bool GetRarity(PvfPack pvf, out int rarity)
        {
            rarity = 0;
            if (!this.IsScriptFile) return false;

            var strId = pvf.Strtable.GetStringTableId("[rarity]");
            if (strId == -1) return false;
            if (Data != null && DataLen >= 7)
            {
                var defaultcodeOffset = AppSetting.Instance.PvfConfig.DefaultcodeOffset;
                var scriptTypeSection = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
                for (var index = defaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    if (type == scriptTypeSection)
                    {
                        int currentIndex = index + 1;

                        if (BitConverter.ToInt32(Data, currentIndex) == strId)
                        {
                            rarity = BitConverter.ToInt32(Data, currentIndex + 5);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool GetRarity(PvfPack pvf, out RarityType? rarityType)
        {
            if (this.GetRarity(pvf, out int rarity))
            {
                switch (rarity)
                {
                    case 0:
                        rarityType = RarityType.普通;
                        break;

                    case 1:
                        rarityType = RarityType.高级;
                        break;

                    case 2:
                        rarityType = RarityType.稀有;
                        break;

                    case 3:
                        rarityType = RarityType.神器;
                        break;

                    case 4:
                        rarityType = RarityType.史诗;
                        break;

                    case 5:
                        rarityType = RarityType.勇者;
                        break;

                    case 6:
                        rarityType = RarityType.传说;
                        break;
                    case 7:
                        rarityType = RarityType.神话;
                        break;
                    case 8:
                        rarityType = RarityType.太初;
                        break;
                    default:
                        rarityType = RarityType.未知品级;
                        break;
                }
                return true;
            }
            rarityType = null;
            return false;
        }

        /// <summary>
        /// 获取怪物类别
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="monsterCategoryType"></param>
        /// <returns></returns>
        public bool GetMonsterType(PvfPack pvf, out MonsterCategoryType? monsterCategoryType)
        {
            monsterCategoryType = null;
            if (this.GetSectionStringValue("[category]", pvf, out var val))
            {
                monsterCategoryType = PvfFileHelper.StrConvertMonsterCategoryEnum(val);
            }
            return monsterCategoryType != null;
        }

        public bool GetIcon(PvfPack pvf, out KeyValuePair<string, int>? icon)
        {
            icon = null;
            if (!this.IsScriptFile)
            {
                return false;
            }
            if (this.FileType == PvfFileType.shp)
            {
                return GetNpcShpIcon(pvf, out icon);
            }
            int strId;
            switch (this.FileType)
            {
                case PvfFileType.mob:
                    strId = pvf.Strtable.GetStringTableId("[face image]");
                    break;

                case PvfFileType.npc:
                    strId = pvf.Strtable.GetStringTableId("[small face]");

                    break;

                case PvfFileType.equ:

                case PvfFileType.stk:
                case PvfFileType.skl:
                    strId = pvf.Strtable.GetStringTableId("[icon]");
                    break;

                default:
                    return false;
            }
            if (strId == -1)
            {
                return false;
            }
            if (Data != null && DataLen >= 7)
            {
                var defaultcodeOffset = AppSetting.Instance.PvfConfig.DefaultcodeOffset;
                var scriptTypeSection = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
                for (var index = defaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    if (type == scriptTypeSection)
                    {
                        int currentIndex = index + 1;
                        if (BitConverter.ToInt32(Data, currentIndex) == strId)
                        {
                            if (index + 10 >= DataLen) return false;
                            if (index + 14 >= DataLen) return false;
                            icon = new KeyValuePair<string, int>(pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6)), BitConverter.ToInt32(Data, index + 11));
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 获取NPC商店的ICON
        /// </summary>
        /// <param name="pvf"></param>
        /// <returns></returns>
        private bool GetNpcShpIcon(PvfPack pvf, out KeyValuePair<string, int>? icon)
        {
            if (GetNpcId(pvf, out int npcId))
            {
                if (pvf.ListFileTable.CodeDic.TryGetValue("npc", out var codeDic))
                {
                    if (codeDic.TryGetValue(npcId, out var s))
                    {
                        if (pvf.FileList.TryGetValue(s.FullPath, out var file))
                        {
                            if (file.GetIcon(pvf, out icon))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            icon = null;
            return false;
        }

        /// <summary>
        /// 用于获取NPC商店的NPC ID
        /// </summary>
        /// <returns></returns>
        public bool GetNpcId(PvfPack pvf, out int npcId)
        {
            npcId = -1;
            if (!this.IsScriptFile) return false;

            var strId = pvf.Strtable.GetStringTableId("[NPC]");
            if (strId == -1) return false;
            if (Data != null && DataLen >= 7)
            {
                var defaultcodeOffset = AppSetting.Instance.PvfConfig.DefaultcodeOffset;
                var scriptTypeSection = (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
                for (var index = defaultcodeOffset; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    if (type == scriptTypeSection)
                    {
                        int currentIndex = index + 1;

                        if (BitConverter.ToInt32(Data, currentIndex) == strId)
                        {
                            npcId = BitConverter.ToInt32(Data, currentIndex + 5);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 获取任务类型
        /// </summary>
        /// <returns></returns>
        public QuestType? GetQuestType(PvfPack pvf)
        {
            if (Data == null || DataLen < 7) return null;
            //[job change quest]
            //[grade]
            //[event] 1
            int jobChangeQuestStrId = pvf.Strtable.GetStringTableId("[job change quest]");
            int gradeStrId = pvf.Strtable.GetStringTableId("[grade]");
            int eventStrId = pvf.Strtable.GetStringTableId("[event]");
            int jobChangeQuestValue = -1;
            string? gradeValue = null;
            int eventValue = -1;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {

                    int currentIndex = index + 1;
                    var strId = BitConverter.ToInt32(Data, currentIndex);
                    if (jobChangeQuestStrId != -1 && strId == jobChangeQuestStrId)
                    {
                        jobChangeQuestValue = BitConverter.ToInt32(Data, index + 6);
                    }
                    else if (gradeStrId != -1 && strId == gradeStrId)
                    {
                        gradeValue = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));
                    }
                    else if (eventStrId != -1 && strId == eventStrId)
                    {
                        eventValue = BitConverter.ToInt32(Data, index + 6);
                    }
                    break;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;
                //        var strId = BitConverter.ToInt32(Data, currentIndex);
                //        if (jobChangeQuestStrId != -1 && strId == jobChangeQuestStrId)
                //        {
                //            jobChangeQuestValue = BitConverter.ToInt32(Data, index + 6);
                //        }
                //        else if (gradeStrId != -1 && strId == gradeStrId)
                //        {
                //            gradeValue = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));
                //        }
                //        else if (eventStrId != -1 && strId == eventStrId)
                //        {
                //            eventValue = BitConverter.ToInt32(Data, index + 6);
                //        }
                //        break;
                //}
                if (jobChangeQuestValue != -1 && gradeValue != null && eventValue != -1)
                {
                    break;
                }
            }
            if (jobChangeQuestValue != -1)
            {
                switch (jobChangeQuestValue)
                {
                    case 0:
                        return QuestType.Common_unique;

                    case 1:
                        return QuestType.Charac_ConvertJob;

                    case 2:
                        return QuestType.Charac_Awakening;

                    case 10:
                        return QuestType.Evolution;

                    case 20:
                        return QuestType.SecondaryOccupation;
                }
            }

            if (eventValue == 1)
            {
                return QuestType.Activities;
            }
            if (!string.IsNullOrEmpty(gradeValue))
            {
                switch (gradeValue)
                {
                    case "[epic]"://主线
                        return QuestType.Epic;

                    case "[common unique]"://普通

                        return QuestType.Common_unique;

                    case "[achievement]"://成就

                        return QuestType.Achievement;

                    case "[training]"://修炼

                        return QuestType.Training;

                    case "[daily]"://每日

                        return QuestType.Daily;

                    case "[normaly repeat]"://重复

                        return QuestType.Normaly_repeat;

                    case "[schedule]"://限时任务

                        return QuestType.Schedule;

                    case "[urgent]"://紧急任务

                        return QuestType.Urgent;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取表情文件下引用的ANI路径
        /// </summary>
        /// <returns></returns>
        public bool GetEmoAniPath(PvfPack pvf, out string? aniFilePath)
        {
            aniFilePath = null;
            if (Data == null || DataLen < 7) return false;
            int aniSectionStrId = pvf.Strtable.GetStringTableId("[ani]");
            if (aniSectionStrId == -1) return false;
            if (Data != null && DataLen >= 7)
            {
                for (var index = 2; index < DataLen - 4; index += 5)
                {
                    var type = Data[index];
                    //var data = BitConverter.ToInt32(Data, index + 1);
                    //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                    if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                    {
                        int currentIndex = index + 1;
                        if (BitConverter.ToInt32(Data, currentIndex) == aniSectionStrId && index + 5 < this.DataLen)
                        {
                            string path = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, currentIndex + 5));
                            aniFilePath = path == null ? string.Empty : path.ToLower();
                            return true;
                        }
                        continue;
                    }
                    
                }
            }
            return false;
        }

        /// <summary>
        /// 是否允许预览 不包含ANI
        /// </summary>
        /// <returns></returns>
        public bool AllowPreview()
        {
            var fileType = this.FileType;
            switch (FileType)
            {
                case PvfFileType.equ:
                case PvfFileType.stk:

                    return true;
            }
            return false;
        }

        /// <summary>
        /// 获取装备类型
        /// </summary>
        /// <param name="pvf"></param>
        /// <returns></returns>
        public EquTypeDefault GetEquType(PvfPack pvf)
        {
            if (Data == null || DataLen < 7) return EquTypeDefault.Default;

            int equipmentTypeStrId = pvf.Strtable.GetStringTableId("[equipment type]");
            int subTypeStrId = pvf.Strtable.GetStringTableId("[sub type]");

            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    int currentIndex = index + 1;
                    int sectionId = BitConverter.ToInt32(Data, currentIndex);
                    if (sectionId == equipmentTypeStrId && index + 5 < this.DataLen)
                    {
                        var equipmentStrValue = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, currentIndex + 5));
                        if (equipmentStrValue == "[creature]")
                        {
                            if (subTypeStrId != -1)
                            {
                                for (var subIndex = AppSetting.Instance.PvfConfig.DefaultcodeOffset; subIndex < DataLen - 4; subIndex += 5)
                                {
                                    var subType = Data[subIndex];
                                    //HashSet<byte> accepted1 = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                                    if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                                    {
                                        int subCurrentIndex = subIndex + 1;
                                        int subSectionId = BitConverter.ToInt32(Data, subCurrentIndex);
                                        if (subSectionId == subTypeStrId && subIndex + 5 < this.DataLen)
                                        {
                                            if (BitConverter.ToInt32(Data, subCurrentIndex + 5) == 1)
                                            {
                                                return EquTypeDefault.PetEgg;
                                            }
                                        }
                                        continue;
                                    }
                                    //switch (subType)
                                    //{
                                    //    case 5:
                                    //        int subCurrentIndex = subIndex + 1;
                                    //        int subSectionId = BitConverter.ToInt32(Data, subCurrentIndex);
                                    //        if (subSectionId == subTypeStrId && subIndex + 5 < this.DataLen)
                                    //        {
                                    //            if (BitConverter.ToInt32(Data, subCurrentIndex + 5) == 1)
                                    //            {
                                    //                return EquTypeDefault.PetEgg;
                                    //            }
                                    //        }
                                    //        break;
                                    //}
                                }
                            }
                            return EquTypeDefault.Pet;
                        }
                        else if (equipmentStrValue == "[artifact red]" || equipmentStrValue == "[artifact blue]" || equipmentStrValue == "[artifact green]")
                        {
                            return EquTypeDefault.PetEqu;
                        }
                        else if (AppSetting.Instance.PvfConfig.AvatarParts.Contains(equipmentStrValue))
                        {
                            return EquTypeDefault.Avatar;
                        }
                        return EquTypeDefault.Default;
                    }
                    break;
                    continue;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;
                //        int sectionId = BitConverter.ToInt32(Data, currentIndex);
                //        if (sectionId == equipmentTypeStrId && index + 5 < this.DataLen)
                //        {
                //            var equipmentStrValue = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, currentIndex + 5));
                //            if (equipmentStrValue == "[creature]")
                //            {
                //                if (subTypeStrId != -1)
                //                {
                //                    for (var subIndex = AppSetting.Instance.PvfConfig.DefaultcodeOffset; subIndex < DataLen - 4; subIndex += 5)
                //                    {
                //                        var subType = Data[subIndex];
                //                        HashSet<byte> accepted1 = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };
                //                        if (accepted1.Contains(type))
                //                        {
                //                            int subCurrentIndex = subIndex + 1;
                //                            int subSectionId = BitConverter.ToInt32(Data, subCurrentIndex);
                //                            if (subSectionId == subTypeStrId && subIndex + 5 < this.DataLen)
                //                            {
                //                                if (BitConverter.ToInt32(Data, subCurrentIndex + 5) == 1)
                //                                {
                //                                    return EquTypeDefault.PetEgg;
                //                                }
                //                            }
                //                            continue;
                //                        }
                //                        //switch (subType)
                //                        //{
                //                        //    case 5:
                //                        //        int subCurrentIndex = subIndex + 1;
                //                        //        int subSectionId = BitConverter.ToInt32(Data, subCurrentIndex);
                //                        //        if (subSectionId == subTypeStrId && subIndex + 5 < this.DataLen)
                //                        //        {
                //                        //            if (BitConverter.ToInt32(Data, subCurrentIndex + 5) == 1)
                //                        //            {
                //                        //                return EquTypeDefault.PetEgg;
                //                        //            }
                //                        //        }
                //                        //        break;
                //                        //}
                //                    }
                //                }
                //                return EquTypeDefault.Pet;
                //            }
                //            else if (equipmentStrValue == "[artifact red]" || equipmentStrValue == "[artifact blue]" || equipmentStrValue == "[artifact green]")
                //            {
                //                return EquTypeDefault.PetEqu;
                //            }
                //            else if (AppSetting.Instance.PvfConfig.AvatarParts.Contains(equipmentStrValue))
                //            {
                //                return EquTypeDefault.Avatar;
                //            }
                //            return EquTypeDefault.Default;
                //        }
                //        break;
                //}
            }
            return EquTypeDefault.Default;
        }

        public bool GetName(PvfPack pvf, Name_Type name_Type, out string? name)
        {
            return GetNameText(pvf, NameTypeToName(name_Type), out name);
        }

        private string NameTypeToName(Name_Type name_Type)
        {
            switch (name_Type)
            {
                case Name_Type.name:
                    return "[name]";

                case Name_Type.name2:
                    return "[name2]";

                case Name_Type.basic_explain:
                    return "[basic explain]";

                case Name_Type.flavor_text:
                    return "[flavor text]";

                case Name_Type.Detail_Explain:

                    return "[detail explain]";

                case Name_Type.explain:
                    return "[explain]";
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取装备类型 [equipment type]
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="re"></param>
        /// <returns></returns>
        public bool GetEquipmentType(PvfPack pvf, out EquipmentType? re)
        {
            re = null;
            if (Data == null || DataLen < 7) return false;
            var equipmentTypeSectionId = pvf.Strtable.GetStringTableId("[equipment type]");
            if (equipmentTypeSectionId == -1) return false;
            if (!FindSectionIndex(equipmentTypeSectionId, out var equipmentTypeId)) return false;
            if (!(equipmentTypeId + 5 < this.DataLen)) return false;

            var type2 = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, equipmentTypeId + 6));
            //判断 Type2 并返回 EquipmentType case 为注释 返回内容为对应的枚举
            switch (type2)
            {
                case "[title name]":
                    re = EquipmentType.称号; break;
                case "[weapon]":
                    re = EquipmentType.武器; break;
                case "[coat]":
                    re = EquipmentType.上衣; break;
                case "[pants]":
                    re = EquipmentType.下衣; break;
                case "[waist]":
                    re = EquipmentType.腰带; break;
                case "[shoulder]":
                    re = EquipmentType.护肩; break;
                case "[shoes]":
                    re = EquipmentType.鞋; break;
                case "[amulet]":
                    re = EquipmentType.项链; break;
                case "[wrist]":
                    re = EquipmentType.手镯; break;
                case "[ring]":
                    re = EquipmentType.戒指; break;
                case "[support]":
                    re = EquipmentType.辅助装备; break;
                case "[magic stone]":
                    re = EquipmentType.魔法石; break;
                case "[creature]":
                    int subTypeStrId = pvf.Strtable.GetStringTableId("[sub type]");
                    if (FindSectionIndex(subTypeStrId, out var subTypeIndex) && subTypeIndex + 5 < this.DataLen)
                    {
                        if (BitConverter.ToInt32(Data, subTypeIndex + 5) == 1)
                        {
                            re = EquipmentType.宠物蛋; break;
                        }
                        else
                        {
                            re = EquipmentType.宠物; break;
                        }
                    }
                    else
                    {
                        re = EquipmentType.宠物; break;
                    }

                case "[artifact red]":
                    re = EquipmentType.宠物装备_红; break;
                case "[artifact blue]":
                    re = EquipmentType.宠物装备_蓝; break;
                case "[artifact green]":
                    re = EquipmentType.宠物装备_绿; break;
                case "[aurora avatar]":
                    re = EquipmentType.光环装扮; break;
                case "[skin avatar]":
                    re = EquipmentType.皮肤装扮; break;

                case "[waist avatar]":
                    re = EquipmentType.腰部装扮; break;
                case "[hat avatar]":
                    re = EquipmentType.帽子装扮; break;
                case "[coat avatar]":
                    re = EquipmentType.上衣装扮; break;
                case "[face avatar]":
                    re = EquipmentType.脸部装扮; break;
                case "[hair avatar]":
                    re = EquipmentType.头部装扮; break;
                case "[breast avatar]":
                    re = EquipmentType.胸部装扮; break;
                case "[pants avatar]":
                    re = EquipmentType.下装装扮; break;
                case "[shoes avatar]":
                    re = EquipmentType.鞋装扮; break;
            }
            return re != null;
        }

        /// <summary>
        /// 获取防具装甲类型
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="equArmorType"></param>
        /// <returns></returns>
        public bool GetEquArmorType(PvfPack pvf, out EquArmorType? equArmorType)
        {
            equArmorType = null;
            if (Data == null || DataLen < 7) return false;
            var subTypeStId = pvf.Strtable.GetStringTableId("[sub type]");
            if (subTypeStId == -1) return false;
            if (!FindSectionIndex(subTypeStId, out int index)) return false;
            if (index + 5 < this.DataLen)
            {
                var typeValue = BitConverter.ToInt32(Data, index + 6);
                switch (typeValue)
                {
                    case 0: equArmorType = EquArmorType.布甲; return true;
                    case 1: equArmorType = EquArmorType.皮甲; return true;

                    case 2: equArmorType = EquArmorType.轻甲; return true;
                    case 3: equArmorType = EquArmorType.重甲; return true;
                    case 4: equArmorType = EquArmorType.板甲; return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取物品重量
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="equArmorType"></param>
        /// <returns></returns>
        public bool GetItemWeight(PvfPack pvf, out string? weight)
        {
            if (!GetSectionValue("[weight]", pvf, out weight))
            {
                return false;
            }
            return true;
        }

        public bool GetMiniNumLevel(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[minimum level]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        public bool GetGrade(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[grade]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取智力
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetMagicalAttack(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[magical attack]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取精神
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetMagicalDefense(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[magical defense]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取力量
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetPhysicalAttack(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[physical attack]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取体力
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetPhysicalDefense(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[physical defense]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取 MP恢复速度
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns>写100=每分钟恢复300MP(实际效果1070左右)</returns>
        public bool GetMPRegenSpeed(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[MP regen speed]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取 HP恢复速度
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetHPRegenSpeed(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[HP regen speed]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取购买价格
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetPrice(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[price]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取维修价格
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetRepairPrice(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[repair price]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取维修价格
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetValuePrice(PvfPack pvf, out string? val)
        {
            if (!GetSectionValue("[value]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取魔法防御力
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetEquipmentMagicalDefense(PvfPack pvf, out KeyValuePair<string?, string?>? val)
        {
            if (!GetSectionIntValue2("[equipment magical defense]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 物理防御力
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public bool GetEquipmentPhysicalDefense(PvfPack pvf, out KeyValuePair<string?, string?>? val)
        {
            if (!GetSectionIntValue2("[equipment physical defense]", pvf, out val))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取耐久度
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="durability"></param>
        /// <returns></returns>
        public bool GetDurability(PvfPack pvf, out string? durability)
        {
            if (!GetSectionValue("[durability]", pvf, out durability))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取交易类型
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="attachType"></param>
        /// <returns></returns>
        public bool GetAttachType(PvfPack pvf, out AttachType? attachType)
        {
            if (GetSectionStringValue("[attach type]", pvf, out var val))
            {
                switch (val)
                {
                    case "[trade]": attachType = AttachType.trade; return true;
                    case "[sealing]": attachType = AttachType.sealing; return true;
                    case "[sealing trade]": attachType = AttachType.sealing_trade; return true;
                    case "[account]": attachType = AttachType.account; return true;
                    case "[free]": attachType = AttachType.free; return true;
                    case "[trade delete]": attachType = AttachType.trade_delete; return true;
                }
            }
            attachType = null;
            return false;
        }

        /// <summary>
        /// 可用职业
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="jobs"></param>
        /// <returns></returns>
        public bool GetUsableJob(PvfPack pvf, out List<JobType> jobs)
        {
            jobs = new List<JobType>();
            if (GetSectionStringArray(pvf, "[usable job]", out var items))
            {
                foreach (var item in items)
                {
                    JobType? jobType = null;
                    switch (item)
                    {
                        case "[swordman]": jobType = JobType.鬼剑士; break;
                        case "[fighter]": jobType = JobType.女格斗家; break;
                        case "[gunner]": jobType = JobType.男神枪手; break;
                        case "[mage]": jobType = JobType.女魔法师; break;
                        case "[priest]": jobType = JobType.男圣职者; break;
                        case "[at gunner]": jobType = JobType.女神枪手; break;
                        case "[thief]": jobType = JobType.暗夜使者; break;
                        case "[at fighter]": jobType = JobType.男格斗家; break;
                        case "[at mage]": jobType = JobType.男魔法师; break;
                        case "[demonic swordman]": jobType = JobType.黑暗武士; break;
                        case "[creator mage]": jobType = JobType.缔造者; break;
                        case "[at swordman]": jobType = JobType.女鬼剑士; break;
                        case "[knight]": jobType = JobType.守护者; break;
                        case "[demonic lancer]": jobType = JobType.魔枪士; break;
                        case "[at priest]": jobType = JobType.女圣职者; break;
                        case "[gun blader]": jobType = JobType.枪剑士; break;
                        case "[all]": jobType = JobType.通用; break;
                    }
                    if (jobType != null)
                    {
                        jobs.Add(jobType.Value);
                    }
                }

                return jobs.Count > 0;
            }

            return false;
        }

        public string ConvertAttachTypeToString(AttachType type)
        {
            switch (type)
            {
                case AttachType.free:
                    return AppSetting.Instance.GetIlogger()?.GetStr("AttachType_Free");

                case AttachType.sealing:
                    return AppSetting.Instance.GetIlogger()?.GetStr("AttachType_sealing");

                case AttachType.trade:
                    return AppSetting.Instance.GetIlogger()?.GetStr("AttachType_trade");

                case AttachType.account:
                    return AppSetting.Instance.GetIlogger()?.GetStr("AttachType_account");

                case AttachType.trade_delete:
                    return AppSetting.Instance.GetIlogger()?.GetStr("AttachType_trade_delete");

                case AttachType.sealing_trade:
                    return AppSetting.Instance.GetIlogger()?.GetStr("AttachType_sealing_trade");
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取 [item aura]
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool GetItemAuraExplainData(PvfPack pvf, out List<ItemAuraExplainData>? items)
        {
            items = new();
            if (Data == null || DataLen < 7) return false;
            var sectionId = pvf.Strtable.GetStringTableId("[item aura]");
            if (sectionId == -1) return false;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    int currentIndex = index + 1;
                    if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                    {
                        ItemAuraExplainData itemAuraExplainData = new ItemAuraExplainData();
                        if (index + 5 < this.DataLen && Data[index + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                        {
                            itemAuraExplainData.Command = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));
                        }
                        if (index + 10 < this.DataLen && Data[index + 10] == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                        {
                            itemAuraExplainData.CalculationType = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 11));
                        }
                        if (index + 15 < this.DataLen && Data[index + 15] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                        {
                            itemAuraExplainData.Value1 = BitConverter.ToInt32(Data, index + 16);
                        }
                        if (index + 20 < this.DataLen && Data[index + 20] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                        {
                            itemAuraExplainData.Value2 = BitConverter.ToInt32(Data, index + 21);
                        }
                        items.Add(itemAuraExplainData);
                    }
                    break;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;
                //        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                //        {
                //            ItemAuraExplainData itemAuraExplainData = new ItemAuraExplainData();
                //            if (index + 5 < this.DataLen && Data[index + 5] == 7)
                //            {
                //                itemAuraExplainData.Command = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));
                //            }
                //            if (index + 10 < this.DataLen && Data[index + 10] == 7)
                //            {
                //                itemAuraExplainData.CalculationType = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 11));
                //            }
                //            if (index + 15 < this.DataLen && Data[index + 15] == 2)
                //            {
                //                itemAuraExplainData.Value1 = BitConverter.ToInt32(Data, index + 16);
                //            }
                //            if (index + 20 < this.DataLen && Data[index + 20] == 2)
                //            {
                //                itemAuraExplainData.Value2 = BitConverter.ToInt32(Data, index + 21);
                //            }
                //            items.Add(itemAuraExplainData);
                //        }
                //        break;
                //}
            }
            return items.Count > 0;
        }

        /// <summary>
        /// 获取技能提升数据
        /// </summary>
        /// <returns></returns>
        public bool GetSkillLevelup(PvfPack pvf, out List<SkillLevelupData> items)
        {
            items = new();
            if (Data == null || DataLen < 7) return false;
            var sectionId = pvf.Strtable.GetStringTableId("[skill levelup]");
            if (sectionId == -1) return false;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection,
 //};

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    int currentIndex = index + 1;

                    if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                    {
                        for (int i = index + 5; i < DataLen - 4; i += 15)
                        {
                            if (Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                            {
                                return items.Count > 0;
                            }
                            else
                            {
                                SkillLevelupData itemAuraExplainData = new SkillLevelupData();
                                if (i < this.DataLen && Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                                {
                                    itemAuraExplainData.JobType = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1));
                                }
                                if (i + 5 < this.DataLen && Data[i + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                                {
                                    itemAuraExplainData.SkillId = BitConverter.ToInt32(Data, i + 6);
                                }
                                if (i + 10 < this.DataLen && Data[i + 10] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                                {
                                    itemAuraExplainData.UpLevel = BitConverter.ToInt32(Data, i + 11);
                                }
                                items.Add(itemAuraExplainData);
                            }
                        }
                        return items.Count > 0;
                    }
                    break;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;

                //        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                //        {
                //            for (int i = index + 5; i < DataLen - 4; i += 15)
                //            {
                //                if (Data[i] == 5)
                //                {
                //                    return items.Count > 0;
                //                }
                //                else
                //                {
                //                    SkillLevelupData itemAuraExplainData = new SkillLevelupData();
                //                    if (i < this.DataLen && Data[i] == 7)
                //                    {
                //                        itemAuraExplainData.JobType = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1));
                //                    }
                //                    if (i + 5 < this.DataLen && Data[i + 5] == 2)
                //                    {
                //                        itemAuraExplainData.SkillId = BitConverter.ToInt32(Data, i + 6);
                //                    }
                //                    if (i + 10 < this.DataLen && Data[i + 10] == 2)
                //                    {
                //                        itemAuraExplainData.UpLevel = BitConverter.ToInt32(Data, i + 11);
                //                    }
                //                    items.Add(itemAuraExplainData);
                //                }
                //            }
                //            return items.Count > 0;
                //        }
                //        break;
                //}
            }
            return items.Count > 0;
        }

        public bool GetItemGroupName(PvfPack pvf, out ItemGroupName? itemGroupName)
        {
            itemGroupName = null;
            if (this.GetSectionStringValue("[item group name]", pvf, out var val))
            {
                switch (val)
                {
                    case "axe": itemGroupName = ItemGroupName.战斧; return true;
                    case "totem": itemGroupName = ItemGroupName.图腾; return true;
                    case "rosary": itemGroupName = ItemGroupName.念珠; return true;
                    case "scythe": itemGroupName = ItemGroupName.镰刀; return true;
                    case "cross": itemGroupName = ItemGroupName.十字架; return true;
                    case "revolver": itemGroupName = ItemGroupName.左轮枪; return true;
                    case "automatic": itemGroupName = ItemGroupName.自动手枪; return true;
                    case "hcannon": itemGroupName = ItemGroupName.手炮; return true;
                    case "bowgun": itemGroupName = ItemGroupName.手弩; return true;
                    case "musket": itemGroupName = ItemGroupName.步枪; return true;

                    case "broom": itemGroupName = ItemGroupName.扫把; return true;
                    case "rod": itemGroupName = ItemGroupName.魔杖; return true;
                    case "spear": itemGroupName = ItemGroupName.矛; return true;
                    case "pole": itemGroupName = ItemGroupName.棍棒; return true;
                    case "staff": itemGroupName = ItemGroupName.法杖; return true;
                    case "katana": itemGroupName = ItemGroupName.太刀; return true;
                    case "lswd": itemGroupName = ItemGroupName.巨剑; return true;
                    case "beamswd": itemGroupName = ItemGroupName.光剑; return true;
                    case "club": itemGroupName = ItemGroupName.钝器; return true;
                    case "ssword": itemGroupName = ItemGroupName.短剑; return true;
                    case "claw": itemGroupName = ItemGroupName.爪; return true;
                    case "knuckle": itemGroupName = ItemGroupName.手套; return true;
                    case "bglove": itemGroupName = ItemGroupName.拳套; return true;
                    case "tonfa": itemGroupName = ItemGroupName.东方棍; return true;
                    case "gauntlet": itemGroupName = ItemGroupName.臂铠; return true;
                    case "twinswd": itemGroupName = ItemGroupName.双剑; return true;
                    case "wand": itemGroupName = ItemGroupName.手杖; return true;
                    case "dagger": itemGroupName = ItemGroupName.匕首; return true;
                    case "ha waist": itemGroupName = ItemGroupName.重甲_腰带; return true;
                    case "ha shoes": itemGroupName = ItemGroupName.重甲_鞋子; return true;
                    case "ha pants": itemGroupName = ItemGroupName.重甲_下装; return true;
                    case "ha coat": itemGroupName = ItemGroupName.重甲_上衣; return true;
                    case "ha shoulder": itemGroupName = ItemGroupName.重甲_护肩; return true;
                    case "la waist": itemGroupName = ItemGroupName.轻甲_腰带; return true;
                    case "la shoes": itemGroupName = ItemGroupName.轻甲_鞋子; return true;
                    case "la pants": itemGroupName = ItemGroupName.轻甲_下装; return true;
                    case "la coat": itemGroupName = ItemGroupName.轻甲_上衣; return true;
                    case "la shoulder": itemGroupName = ItemGroupName.轻甲_护肩; return true;
                    case "lt waist": itemGroupName = ItemGroupName.皮甲_腰带; return true;
                    case "lt shoes": itemGroupName = ItemGroupName.皮甲_鞋子; return true;
                    case "lt pants": itemGroupName = ItemGroupName.皮甲_下装; return true;
                    case "lt coat": itemGroupName = ItemGroupName.皮甲_上衣; return true;
                    case "lt shoulder": itemGroupName = ItemGroupName.皮甲_护肩; return true;
                    case "cl waist": itemGroupName = ItemGroupName.布甲_腰带; return true;
                    case "cl shoes": itemGroupName = ItemGroupName.布甲_鞋子; return true;
                    case "cl pants": itemGroupName = ItemGroupName.布甲_下装; return true;
                    case "cl coat": itemGroupName = ItemGroupName.布甲_上衣; return true;
                    case "cl shoulder": itemGroupName = ItemGroupName.布甲_护肩; return true;
                    case "mt waist": itemGroupName = ItemGroupName.板甲_腰带; return true;
                    case "mt shoes": itemGroupName = ItemGroupName.板甲_鞋子; return true;
                    case "mt pants": itemGroupName = ItemGroupName.板甲_下装; return true;
                    case "mt coat": itemGroupName = ItemGroupName.板甲_上衣; return true;
                    case "mt shoulder": itemGroupName = ItemGroupName.板甲_护肩; return true;
                    case "amulet": itemGroupName = ItemGroupName.项链; return true;
                    case "wrist": itemGroupName = ItemGroupName.手镯; return true;
                    case "ring": itemGroupName = ItemGroupName.戒指; return true;
                    case "magic stone": itemGroupName = ItemGroupName.魔法石; return true;
                    case "support": itemGroupName = ItemGroupName.辅助装备; return true;
                    case "plant stuff": itemGroupName = ItemGroupName.植物; return true;
                    case "element stuff": itemGroupName = ItemGroupName.元素; return true;
                    case "potion": itemGroupName = ItemGroupName.药剂; return true;
                    case "food": itemGroupName = ItemGroupName.食物; return true;
                    case "food etc": itemGroupName = ItemGroupName.食物ETC; return true;
                    case "mineral stuff": itemGroupName = ItemGroupName.矿物; return true;
                    case "cube stuff": itemGroupName = ItemGroupName.晶体; return true;
                    case "animal stuff": itemGroupName = ItemGroupName.动物; return true;
                    case "stuff etc": itemGroupName = ItemGroupName.材料; return true;
                    case "cloth stuff": itemGroupName = ItemGroupName.布料; return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取标签所在索引
        /// </summary>
        /// <param name="sectionId"></param>
        /// <returns></returns>
        public bool FindSectionIndex(int sectionId, out int indexOut)
        {
            indexOut = -1;
            if (Data == null || DataLen < 7) return false;
            var defaultcodeOffset = AppSetting.Instance.PvfConfig.DefaultcodeOffset;
            var scriptTypeSection = AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
            for (var index = defaultcodeOffset; index < DataLen - 4; index += 5)
            {
                if (Data[index] == scriptTypeSection)
                {
                    if (BitConverter.ToInt32(Data, index + 1) == sectionId)
                    {
                        indexOut = index;
                        return true;
                    }
                }
            }
            return false;
        }

        public bool GetSectionValue(string sectionName, PvfPack pvf, out string? val)
        {
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            val = null;
            if (sectionId == -1) return false;

            if (!FindSectionIndex(sectionId, out int index)) return false;
            if (index + 5 < this.DataLen)
            {
                val = GetItemNumText(index);
                return true;
            }

            return false;
        }

        public bool GetSectionIntValue(string sectionName, PvfPack pvf, out int val)
        {
            val = -1;
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);

            if (sectionId == -1) return false;

            if (!FindSectionIndex(sectionId, out int index)) return false;
            //if (index + 5 < this.DataLen && this.Data[index + 5] == 2)
            if (index + 5 < this.DataLen && this.Data[index + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
            {
                val = BitConverter.ToInt32(Data, index + 6);
                return true;
            }
            return false;
        }

        public bool GetSectionStringValue(string sectionName, PvfPack pvf, out string val)
        {
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            val = null;
            if (sectionId == -1) return false;

            if (!FindSectionIndex(sectionId, out int index)) return false;
            if (index + 5 < this.DataLen)
            {
                val = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));

                return true;
            }

            return false;
        }

        public bool GetSectionIntValue2(string sectionName, PvfPack pvf, out KeyValuePair<string?, string?>? val)
        {
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            val = null;
            if (sectionId == -1) return false;

            if (!FindSectionIndex(sectionId, out int index)) return false;
            if (index + 10 < this.DataLen)
            {
                val = new(GetItemNumText(index), GetItemNumText(index + 5));

                return true;
            }

            return false;
        }

        public bool GetSectionIntArray(string sectionName, PvfPack pvf, out List<int> list)
        {
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            list = null;
            if (sectionId == -1) return false;
            if (!FindSectionIndex(sectionId, out int index)) return false;
            var data = this.Data;
            list = new List<int>();
            for (int i = sectionId + 5; i < this.DataLen; i += 5)
            {
                var type = data[i];
                //if (data[i] == 5)
                if (data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    break;
                }
                //else if (type == 2 && i + 5 < DataLen)
                else if (type == AppSetting.Instance.PvfConfig.G_ScriptTypeInt && i + 5 < DataLen)
                {
                    list.Add(BitConverter.ToInt32(Data, i + 1));
                }
                else
                {
                    //不是INT
                    return false;
                }
            }
            return true;
        }

        public bool GetNameText(PvfPack pvf, string sectionName, out string? name)
        {
            name = null;

            if (Data == null || DataLen < 7) return false;

            var nameId = pvf.Strtable.GetStringTableId(sectionName);
            if (nameId == -1)
            {
                return false;
            }

            var defaultcodeOffset = AppSetting.Instance.PvfConfig.DefaultcodeOffset;
            var scriptTypeSection = AppSetting.Instance.PvfConfig.G_ScriptTypeSection;
            var scriptTypeStringLinkIndex = AppSetting.Instance.PvfConfig.G_ScriptTypeStringLinkIndex;
            var scriptTypeString = AppSetting.Instance.PvfConfig.G_ScriptTypeString;
            var isV70_85 = AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85;
            for (var i = defaultcodeOffset; i < this.DataLen - 9; i += 5)
            {
                if (this.Data[i] != scriptTypeSection || !(BitConverter.ToInt32(this.Data, i + 1) == nameId))
                    continue;
                if (i < this.DataLen - 14 && this.Data[i + 5] == scriptTypeStringLinkIndex) {
                    if (isV70_85) {
                        if (this.Data[i + 10] == 10)
                        {
                            name = pvf.Strview.GetStrText(this.Data[i + 6], pvf.Strtable.GetStringItem(BitConverter.ToInt32(this.Data, i + 11)), true);
                            return true;
                        }
                    }
                    else
                    {
                        var strname = pvf.Strtable.GetStringItem(BitConverter.ToInt32(this.Data, i + 6));
                        int tableId = -1;
                        string key = null;
                        // 必须是 <xxx::yyy> 格式
                        if (!string.IsNullOrEmpty(strname) &&
                            strname.StartsWith("<") &&
                            strname.EndsWith(">"))
                        {
                            string inner = strname[1..^1];  // 去掉两侧 <>
                            int pos = inner.IndexOf("::", StringComparison.Ordinal);

                            if (pos > 0)
                            {
                                string idPart = inner.Substring(0, pos);
                                string keyPart = inner.Substring(pos + 2);
                                int.TryParse(idPart, out tableId);
                                key = keyPart;
                            }
                        }
                        name =  pvf.Strview.GetStrText(tableId, key);
                        return true;
                    }
                }

                if (this.Data[i + 5] == scriptTypeString)
                {
                    name = pvf.Strtable.GetStringItem(BitConverter.ToInt32(this.Data, i + 6), true);
                    return true;
                }
            }
            return false;
        }

        private string? GetItemNumText(int index)
        {
            var scriptType = (ScriptType)this.Data[index + 5];
            //if (scriptType == ScriptType.Int)
            if (scriptType == (ScriptType)AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
            {
                return BitConverter.ToInt32(Data, index + 6).ToString();
            }
            else if (scriptType == (ScriptType)AppSetting.Instance.PvfConfig.G_ScriptTypeFloat)
            //else if (scriptType == ScriptType.Float)
            {
                return DataHelper.FormatFloat(BitConverter.ToSingle(this.Data, index + 6));
            }
            return null;
        }

        public bool GetSectionIntArray(PvfPack pvf, string sectionName, out List<int> items)
        {
            items = new();
            if (Data == null || DataLen < 7) return false;
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            if (sectionId == -1) return false;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection,                };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    int currentIndex = index + 1;

                    if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                    {
                        for (int i = index + 5; i < DataLen - 4; i += 5)
                        {
                            if (Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                            {
                                return items.Count > 0;
                            }
                            else
                            {
                                if (i < this.DataLen && Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                                {
                                    items.Add(BitConverter.ToInt32(Data, i + 1));
                                }
                            }
                        }
                        return items.Count > 0;
                    }
                    break;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;

                //        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                //        {
                //            for (int i = index + 5; i < DataLen - 4; i += 5)
                //            {
                //                if (Data[i] == 5)
                //                {
                //                    return items.Count > 0;
                //                }
                //                else
                //                {
                //                    if (i < this.DataLen && Data[i] == 2)
                //                    {
                //                        items.Add(BitConverter.ToInt32(Data, i + 1));
                //                    }
                //                }
                //            }
                //            return items.Count > 0;
                //        }
                //        break;
                //}
            }
            return items.Count > 0;
        }

        private bool GetSectionStringArray(PvfPack pvf, string sectionName, out List<string> items)
        {
            items = new();
            if (Data == null || DataLen < 7) return false;
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            if (sectionId == -1) return false;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {

                    int currentIndex = index + 1;

                    if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                    {
                        for (int i = index + 5; i < DataLen - 4; i += 5)
                        {
                            if (Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                            {
                                return items.Count > 0;
                            }
                            else
                            {
                                if (i < this.DataLen && Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                                {
                                    items.Add(pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1)));
                                }
                            }
                        }
                        return items.Count > 0;
                    }
                    break;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;

                //        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                //        {
                //            for (int i = index + 5; i < DataLen - 4; i += 5)
                //            {
                //                if (Data[i] == 5)
                //                {
                //                    return items.Count > 0;
                //                }
                //                else
                //                {
                //                    if (i < this.DataLen && Data[i] == 7)
                //                    {
                //                        items.Add(pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1)));
                //                    }
                //                }
                //            }
                //            return items.Count > 0;
                //        }
                //        break;
                //}
            }
            return items.Count > 0;
        }

        public bool GetSectionTypeIsStrArray(PvfPack pvf, string sectionName, out List<string> items)
        {
            items = new();

            if (Data == null || DataLen < 7) return false;
            var sectionId = pvf.Strtable.GetStringTableId(sectionName);
            if (sectionId == -1) return false;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    int currentIndex = index + 1;

                    if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                    {
                        for (int i = index + 5; i < DataLen - 4; i += 5)
                        {
                            if (Data[i] == AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                            {
                                return items.Count > 0;
                            }
                            else
                            {
                                var type2 = Data[i];
                                if (i < this.DataLen && type2 == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                                {
                                    items.Add(pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1), true));
                                }
                                else if (i < this.DataLen)
                                {
                                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                                    {
                                        if (type2 == 10)
                                        {
                                            var strlistnum = BitConverter.ToInt32(Data, i - 4);
                                            var strname = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1));
                                            items.Add(pvf.Strview.GetStrText(strlistnum, strname, true).Replace("\\n", "\r\n"));

                                            //items.Add(pvf.Strview.GetStrText(BitConverter.ToInt32(this.Data, i + 6), pvf.Strtable.GetStringItem(BitConverter.ToInt32(this.Data, i + 1)), true));
                                            //i += 5;
                                        }

                                    }
                                    else {
                                        var strname = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i - 4));
                                        int tableId = -1;
                                        string key = null;
                                        // 必须是 <xxx::yyy> 格式
                                        if (!string.IsNullOrEmpty(strname) &&
                                            strname.StartsWith("<") &&
                                            strname.EndsWith(">"))
                                        {
                                            string inner = strname[1..^1];  // 去掉两侧 <>
                                            int pos = inner.IndexOf("::", StringComparison.Ordinal);

                                            if (pos > 0)
                                            {
                                                string idPart = inner.Substring(0, pos);
                                                string keyPart = inner.Substring(pos + 2);
                                                int.TryParse(idPart, out tableId);
                                                key = keyPart;
                                            }
                                        }
                                        
                                        items.Add(pvf.Strview.GetStrText(tableId, key, true).Replace("\\n", "\r\n"));

                                        //items.Add(pvf.Strview.GetStrText(BitConverter.ToInt32(this.Data, i + 6), pvf.Strtable.GetStringItem(BitConverter.ToInt32(this.Data, i + 1)), true));
                                        //i += 5;
                                    }

                                }
                            }
                        }
                        return items.Count > 0;
                    }
                    break;
                }
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;

                //        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                //        {
                //            for (int i = index + 5; i < DataLen - 4; i += 5)
                //            {
                //                if (Data[i] == 5)
                //                {
                //                    return items.Count > 0;
                //                }
                //                else
                //                {
                //                    var type2 = Data[i];
                //                    if (i < this.DataLen && type2 == 7)
                //                    {
                //                        items.Add(pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1), true));
                //                    }
                //                    else if (i < this.DataLen && type2 == 10)
                //                    {
                //                        var strlistnum = BitConverter.ToInt32(Data, i - 4);
                //                        var strname = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1));
                //                        items.Add(pvf.Strview.GetStrText(strlistnum, strname, true).Replace("\\n", "\r\n"));

                //                        //items.Add(pvf.Strview.GetStrText(BitConverter.ToInt32(this.Data, i + 6), pvf.Strtable.GetStringItem(BitConverter.ToInt32(this.Data, i + 1)), true));
                //                        //i += 5;
                //                    }
                //                }
                //            }
                //            return items.Count > 0;
                //        }
                //        break;
                //}
            }
            return items.Count > 0;
        }

        /// <summary>
        /// 获取道具类型
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool GetStackableType(PvfPack pvf, out StackableType? type)
        {
            type = null;
            if (Data == null || DataLen < 7) return false;
            var sectionId = pvf.Strtable.GetStringTableId("[stackable type]");
            if (sectionId == -1) return false;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type1 = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                if (type1 == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
                    if (BitConverter.ToInt32(Data, index + 1) == sectionId)
                    {
                        if (index + 10 < DataLen && Data[index + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeString && Data[index + 10] == AppSetting.Instance.PvfConfig.G_ScriptTypeInt)
                        {
                            string cmd = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));
                            int num = BitConverter.ToInt32(Data, index + 11);
                            if (PvfFileHelper.ScriptContentToStackableType(cmd, num, out type, out string? err))
                            {
                                return true;
                            }
                            AppSetting.Instance.GetIlogger()?.Error($"未能识别的道具类型 {cmd}\t{num}");
                            return false;
                        }
                    }
                    break;
                }
                //switch (type1)
                //{
                //    case 5:
                //        if (BitConverter.ToInt32(Data, index + 1) == sectionId)
                //        {
                //            if (index + 10 < DataLen && Data[index + 5] == 7 && Data[index + 10] == 2)
                //            {
                //                string cmd = pvf.Strtable.GetStringItem(BitConverter.ToInt32(Data, index + 6));
                //                int num = BitConverter.ToInt32(Data, index + 11);
                //                if (PvfFileHelper.ScriptContentToStackableType(cmd, num, out type, out string? err))
                //                {
                //                    return true;
                //                }
                //                AppSetting.Instance.GetIlogger()?.Error($"未能识别的道具类型 {cmd}\t{num}");
                //                return false;
                //            }
                //        }
                //        break;
                //}
            }
            return false;
        }
    }
}
