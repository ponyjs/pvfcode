using Nito.AsyncEx;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.Services.PvfNkpi;
using PvfCode.Services.PvfParsingNew;
using pvfUtility.WebApi.Dto;
using System.Collections.Concurrent;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using WinCopies.Util;

namespace PvfCode
{
    public partial class PvfGroup : PvfPack
    {
        private readonly Ilogger Logger;

        public PvfGroup()
        {
            this.Logger = AppSetting.Instance.GetService<Ilogger>();
        }

        private readonly byte[] _endingcontent =
        {
            0, 84, 104, 105, 115, 32, 112, 118, 102, 32, 80, 97, 99, 107, 32, 119, 97, 115, 32, 99, 114, 101, 97, 116,
            101, 100, 32, 98, 121, 32, 112, 118, 102, 85, 116, 105, 108, 105, 116, 121, 46
        };

        public void Clear()
        {
            if (this.FileList != null)
            {
                this.FileList = null;
            }

            this.ListFileTable.Clear();
            this.Strtable.Clear();
            this.Strview.Clear();
            this.PvfPackFilePath = null;
            this.PvfIsOpen = false;
            this.ContainerFormat = PvfContainerFormat.Legacy;
            this._newNkpiArchive = null;
            this.EquipmentPartSetTable.Clear();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="isFastMode"></param>
        /// <param name="progress"></param>
        /// <param name="notButtonClick">为False时为按钮i点击</param>
        /// <returns></returns>
        public async Task<ResultData> SavePvfPack(string filePath, bool isFastMode, IProgress<double> progress, bool notButtonClick = true)
        {
            Window? loadingWin = null;
            if (AppSetting.Instance.PvfConfig.SavePvfLoadingDisableMainWindow && !notButtonClick)
            {
                AppSetting.Instance.MainWindowIsEnabled = false;
                loadingWin = Logger.CreateLoadingWindow(AppSetting.Instance.GetIlogger()?.GetStr("mess_SavingPackage"));
                Logger.ShowLoadingWindow(loadingWin);
            }
            ResultData re = new ResultData();
            if (File.Exists(filePath))
            {
                //if (Utools.FileHelper.IsFileInUse(filePath))
                //{
                //    //Logger.ShowMsg("PVF被其他进程占用请先解除占用！\r\n" + path, true);
                //    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PVFIsOccupied"), filePath);
                //    AppSetting.Instance.MainWindowIsEnabled = true;
                //    Logger.CloseLoadingWindow(loadingWin);
                //    return re;
                //}
            }
            re = await SavePvfPackTask(filePath, progress, notButtonClick);
            //发生故障时 是否备份
            if (re.IsError)
            {
                var dirName = Path.GetDirectoryName(filePath);
                var name = Path.GetFileNameWithoutExtension(filePath);
                int i = 1;
                var newFileName = Path.Combine(dirName, $"{name}({i}).pvf");

                while (System.IO.File.Exists(newFileName))
                {
                    i++;
                    newFileName = Path.Combine(dirName, $"{name}({i}).pvf");
                }
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SavePvfError"), re.Msg));
                string err = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SavePvfError2"), newFileName);
                if (!notButtonClick)//是按钮点击时应弹出对话框
                {
                    Logger.ShowMsg(err);
                }
                Logger.Warning(err);
                re = await SavePvfPackTask(newFileName, progress, notButtonClick);
            }
            else
            {
            }
            AppSetting.Instance.MainWindowIsEnabled = true;
            Logger?.CloseLoadingWindow(loadingWin);
            return re;
        }

        private readonly AsyncLock _mutex2 = new AsyncLock();

        /// <summary>
        /// 保存封包任务
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="progress"></param>
        /// <param name="errorTheBackup">发生故障时 是否备份</param>
        /// <returns></returns>
        private async Task<ResultData> SavePvfPackTask(string filePath, IProgress<double> progress, bool notButtonClick)
        {
            ResultData re = new ResultData();

            try
            {
                using (await _mutex2.LockAsync())
                {
                    if (ContainerFormat == PvfContainerFormat.NewNkpi)
                    {
                        return await SaveNewNkpiPvfPackTask(filePath, progress);
                    }

                    //裁剪后无法进入游戏 取消此功能
                    //if (!notButtonClick)
                    //{
                    //    if (!AppSetting.Instance.PvfConfig.NotPromptSavePvfPackOptionsDialog)
                    //    {
                    //        //弹窗提示是否裁剪
                    //        AppSetting.Instance.GetIlogger()?.ShowSavePvfPackOptionsDialog();
                    //    }
                    //    //裁剪StringBin
                    //    if (AppSetting.Instance.PvfConfig.SavePvfPackTrimmableStringBinFile)
                    //    {
                    //        //裁剪
                    //        await this.Strtable.DeletingInvalidReferences(this);
                    //    }
                    //    //裁剪stringView
                    //    if (AppSetting.Instance.PvfConfig.SavePvfPackTrimmableStringViewFile)
                    //    {
                    //        await this.Strview.TrimmableStringView(this);
                    //    }
                    //}

                    using (Stream stream = File.Create(filePath))
                    {
                        if (Strtable.IsStringTableUpdated)
                        {
                            GetFile("stringtable.bin")?.WriteFileData(Strtable.CreateStringTable());
                        }
                        //测试加密
                        //GetFile("stringtable.bin")?.WriteFileData(Strtable.CreateStringTable());
                        var fileList = FileList.Values.OrderBy(x => x.FileNameBytesChecksum).ToList();
                        var fileCount = fileList.Count;
                        using (var bWriter = new BinaryWriter(stream))
                        {
                            bWriter.Write(BitConverter.GetBytes(_guidLen), 0, 4);
                            bWriter.Write(Guid, 0, _guidLen);
                            bWriter.Write(BitConverter.GetBytes(FileVersion), 0, 4);
                            var fileTreeBytes = CreateNewFileTree(fileList, progress);
                            _fileTreeChecksum =
                                PvfAlgorithmHelper.CreateBuffKey(fileTreeBytes, _fileTreeLength, (uint)FileList.Count);
                            bWriter.Write(BitConverter.GetBytes(_fileTreeLength), 0, 4);
                            bWriter.Write(BitConverter.GetBytes(_fileTreeChecksum), 0, 4);
                            bWriter.Write(BitConverter.GetBytes(FileList.Count), 0, 4);
                            bWriter.Write(PvfAlgorithmHelper.EncryptionPvf(fileTreeBytes, _fileTreeLength,
                                _fileTreeChecksum), 0, _fileTreeLength);

                            var nValue = 0;
                            foreach (var file in fileList)
                            {
                                var trueLen = file.GetBlockLength();
                                if (trueLen > 0)
                                    // if (!isFastMode || file.IsUpdated)
                                    //测试加密
                                    bWriter.Write(PvfAlgorithmHelper.EncryptionPvf(file.Data, trueLen,
                                        file.Checksum), 0, trueLen);

                                // else
                                //     bWriter.Write(_sourceFile, file.Offset, trueLen);

                                if (nValue % 512 == 0)
                                    progress?.Report(Utools.ProgressHelper.GetProgressNum(fileCount + nValue, fileCount * 2));
                                nValue++;
                            }

                            bWriter.Write(_endingcontent);
                            bWriter.Flush();
                            progress?.Report(100);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        private byte[] CreateNewFileTree(IEnumerable<PvfFile> fileList, IProgress<double> progress)
        {
            _fileTreeLength =
                (FileList.Aggregate(0, (current, fileObj) => current + fileObj.Value.FileNameLen + 20) + 3) & -4;
            var nValue = 0;
            var fileDataOffset = 0;
            using (var fileTreeStream = new MemoryStream(_fileTreeLength))
            {
                fileTreeStream.SetLength(_fileTreeLength);
                foreach (var fileObj in fileList)
                {
                    var length = fileObj.FileNameLen;
                    var truelen = fileObj.GetBlockLength();
                    fileTreeStream.Write(BitConverter.GetBytes(fileObj.FileNameBytesChecksum), 0, 4);
                    fileTreeStream.Write(BitConverter.GetBytes((uint)length), 0, 4);
                    fileTreeStream.Write(fileObj.FileNameBytes, 0, length);
                    fileTreeStream.Write(BitConverter.GetBytes((uint)fileObj.DataLen), 0, 4);
                    fileTreeStream.Write(BitConverter.GetBytes(fileObj.Checksum), 0, 4);
                    fileTreeStream.Write(BitConverter.GetBytes((uint)fileDataOffset), 0, 4);
                    fileDataOffset += truelen;
                    if (nValue % 1024 == 0)
                        progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, FileList.Count * 2));
                    nValue++;
                }

                return fileTreeStream.ToArray();
            }
        }

        private bool IsEditbyPu(Stream stream)
        {
            var len = _endingcontent.Length;
            stream.Seek(stream.Length - len, SeekOrigin.Begin);
            for (var i = 0; i < len; i++)
                if (_endingcontent[i] != stream.ReadByte())
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    return false;
                }

            stream.Seek(0, SeekOrigin.Begin);
            return true;
        }

        /// <summary>
        ///     打开封包
        /// </summary>
        /// <param name="path"></param>
        /// <param name="progress"></param>
        /// <returns></returns>
        public Task<bool> OpenPvfPack(string path, IProgress<double> progress)
        {
            lock (this)
            {
                try
                {
                    if (NewNkpiArchive.IsNewNkpi(path))
                    {
                        return OpenNewNkpiPvfPack(path, progress);
                    }

                    ContainerFormat = PvfContainerFormat.Legacy;
                    _newNkpiArchive = null;
                    PvfPackFilePath = path;

                    using (var reader = new BinaryReader(File.OpenRead(path)))
                    {
                        var diffLst = new HashSet<PvfFile>();
                        var isEditedbyPu = IsEditbyPu(reader.BaseStream);

                        _guidLen = reader.ReadInt32();

                        Guid = reader.ReadBytes(_guidLen);
                        FileVersion = reader.ReadInt32();
                        _fileTreeLength = reader.ReadInt32();
                        _fileTreeChecksum = reader.ReadUInt32();

                        var fileCount = reader.ReadInt32();
                        //FileList = new Dictionary<string, PvfFile>(fileCount);
                        FileList = new();
                        var fileTreeReader = new BinaryReader(new MemoryStream(
                            PvfAlgorithmHelper.DecryptionPvf(reader.ReadBytes(_fileTreeLength), _fileTreeLength,
                                _fileTreeChecksum)
                        ));
                        int number = 0;
                        for (var i = 0; i < fileCount; i++)
                        {
                            var fileNameChecksum = fileTreeReader.ReadUInt32();
                            var fileNameBytes = fileTreeReader.ReadBytes(fileTreeReader.ReadInt32());

                            var dataLen = fileTreeReader.ReadInt32();
                            var checksum = fileTreeReader.ReadUInt32();
                            var offset = fileTreeReader.ReadInt32();

                            var item = new PvfFile(fileNameChecksum, fileNameBytes, dataLen, checksum, offset);

                            var fileNameParts = item.FileName.Split(new[] { '\\', '/' }, options: StringSplitOptions.RemoveEmptyEntries);
                            if (fileNameParts.Length > 0 && fileNameParts[0].Contains("506807329_"))
                            {
                                number++;
                                continue;
                            }
                            if (isEditedbyPu || !FileList.ContainsKey(item.FileName))
                            {
                                FileList.Add(item.FileName, item);
                            }
                            else
                            {
                                var str = item.FileName;
                                while (FileList.ContainsKey(str))
                                    str += "(diff)";
                                FileList.Add(str, item);
                                diffLst.Add(item);
                            }

                            if (i % 512 == 0)
                                progress.Report(Utools.ProgressHelper.GetProgressNum(i, fileCount));
                        }

                        var baseOffset = reader.BaseStream.Position;

                        foreach (var item in FileList.Where(item => item.Value.DataLen > 0))
                        {
                            item.Value.Offset += baseOffset;
                            reader.BaseStream.Seek(item.Value.Offset, SeekOrigin.Begin);
                            item.Value.InitFile(reader.ReadBytes(item.Value.GetBlockLength()));
                            if (!isEditedbyPu && diffLst.Contains(item.Value))
                                item.Value.Rename(item.Key);
                        }

                        //AI生成的代码
                        //var cache = reader.ReadBytes(FileList.Where(item => item.Value.DataLen > 0).Sum(item => item.Value.GetBlockLength()));
                        //var cacheIndex = 0;
                        //foreach (var item in FileList.Where(item => item.Value.DataLen > 0))
                        //{
                        //    item.Value.Offset += baseOffset;
                        //    var blockLength = item.Value.GetBlockLength();
                        //    item.Value.InitFile(cache.Skip(cacheIndex).Take(blockLength).ToArray());
                        //    cacheIndex += blockLength;
                        //    if (!isEditedbyPu && diffLst.Contains(item.Value))
                        //        item.Value.Rename(item.Key);
                        //}

                        progress.Report(100);
                    }

                    Task.Run(() =>
                    {
                        var stringtableFile = GetFile("stringtable.bin");
                        if (stringtableFile != null)
                        {
                            Strtable.Loadstringtable(GetFile("stringtable.bin").Data, OverAllEncodingType, this);
                        }
                        else
                        {
                            Strtable.InitDefault();
                            Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringTableNotFound"));
                        }

                        if (FileAny(AppSetting.Instance.PvfConfig.StringLstFileName))
                        {
                            Strview.InitStringData(GetFile(AppSetting.Instance.PvfConfig.StringLstFileName), this, OverAllEncodingType);
                        }
                        else
                        {
                            Strview.InitDefault();
                            Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_StringLstNotFound"), AppSetting.Instance.PvfConfig.StringLstFileName));
                        }

                        //这里可以并发
                        Task.Run(() =>
                        {
                            GetEquipmentpartsetInfo(this, out var dic);
                            this.EquipmentPartSetTable.Init(this, dic);
                        });
                        Task.Run(() => ServiceItemCodeTable.Init(this));

                        //this.PvfIsOpen = true;
                    });

                    return Task.FromResult(true);
                }
                catch (Exception ex)
                {
                    Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_OpenPackageError"), ex.Message));
                    return Task.FromResult(false);
                }
            }
        }

        /// <summary>
        /// 获取套装文件表 etc/equipmentpartset.etc
        /// </summary>
        public bool GetEquipmentpartsetInfo(PvfPack pvf, out Dictionary<int, Dictionary<string, EquipmentPartSet>> dic)
        {
            dic = new();
            var file = this.GetFile("etc/equipmentpartset.etc");
            if (file == null || file.Data == null) return false;
            string equipmentHeader = "equipment/";
            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this);
            scriptFileParserNew.PraseStructureMain();
            if (scriptFileParserNew.Sections == null || scriptFileParserNew.Sections.Count == 0) return false;
            const string sectionName = "[equipment part set]";
            StringBuilder error = new StringBuilder();

            foreach (PvfSection section in scriptFileParserNew.Sections.Where(it => it is PvfSection && it.GetSectionName() == sectionName))
            {
                var count = section.Children.Count;
                if (section.HasEndSection()) count--;
                var sections = section.Children;
                if (count <= 3) continue;
                if (sections[1].Item.Type != ScriptType.Int)
                {
                    ScriptItem? nextItem = sections[1].Item.Type == ScriptType.StringLinkIndex ? section.Children[1 + 1].Item : null;

                    error.AppendLine($"套装文件错误 [equipment part set]内应以数字编号开头 错误类型为：{sections[1].Item.Type} 值：{sections[1].Item.GetItemText(this, nextItem)}");
                    continue;
                }
                int itemIndex = sections[1].Item.Data;//套装编号
                if (sections[2].Item.Type != ScriptType.String)
                {
                    ScriptItem? nextItem = sections[2].Item.Type == ScriptType.StringLinkIndex ? section.Children[2 + 1].Item : null;

                    error.AppendLine($"套装文件错误 [equipment part set]内第二个参数应为String型 错误类型：{sections[2].Item.Type} 值：{sections[2].Item.GetItemText(this, nextItem)}");
                    continue;
                }
                string parFilePath = equipmentHeader + pvf.Strtable.GetStringItem(sections[2].Item.Data);
                var parFile = pvf.GetFile(parFilePath);
                if (parFile == null)
                {
                    error.AppendLine("套装文件错误 找不到套装信息文件：" + parFilePath);
                    continue;
                }
                int currentLen = 0;
                Dictionary<string, EquipmentPartSet> items = new();
                EquipmentPartSet equipmentPartSet = new EquipmentPartSet();
                for (int index = 3; index < count; index++)
                {
                    var item = sections[index];
                    if (item == null || item is PvfSection) continue;
                    currentLen++;

                    if (currentLen == 1)
                    {
                        if (sections[index].Item.Type != ScriptType.String && sections[index].Item.Type != ScriptType.StringLinkIndex)
                        {
                            ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                            error.AppendLine($"套装文件错误 套装信息从第二行开始 第一个参数为 String型 当前类型：{sections[index].Item.Type} 值：{sections[index].Item.GetItemText(this, nextItem)}");
                            break;
                        }

                        var NEXT = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                        equipmentPartSet = new EquipmentPartSet()
                        {
                            Name = sections[index].Item.GetItemTextNotChar(this, NEXT),
                            ParFile = parFile
                        };
                        if (NEXT != null)
                        {
                            index += 1;
                        }
                    }
                    else if (currentLen == 2)
                    {
                        if (sections[index].Item.Type != ScriptType.String)
                        {
                            ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;

                            error.AppendLine($"套装文件错误 套装信息从第二行开始 第二个参数为 String型 当前类型：{sections[index].Item.Type} 值：{sections[index].Item.GetItemText(this, nextItem)}");
                            break;
                        }

                        equipmentPartSet.EquType = sections[index].Item.GetItemTextNotChar(this);
                        if (string.IsNullOrEmpty(equipmentPartSet.EquType))
                        {
                            error.AppendLine($"套装文件错误 套装文件的装备类型不能为空！ 套装索引：{itemIndex}");
                            break;
                        }
                        if (items.ContainsKey(equipmentPartSet.EquType))
                        {
                            error.AppendLine($"套装文件错误 套装文件的套装类型不能重复！ 套装索引：{itemIndex} 重复索引：{equipmentPartSet.EquType}");
                            break;
                        }
                    }
                    else if (currentLen == 3)
                    {
                        if (sections[index].Item.Type != ScriptType.Int)
                        {
                            ScriptItem? nextItem = sections[index].Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;

                            error.AppendLine($"套装文件错误 套装信息从第二行开始 第3个参数为 int型 当前类型：{sections[index].Item.Type} 值：{sections[index].Item.GetItemText(this, nextItem)}");
                            break;
                        }
                    }
                    else if (currentLen == 4)
                    {
                        if (sections[index].Item.Type != ScriptType.Int)
                        {
                            ScriptItem? nextItem = sections[index].Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;

                            error.AppendLine($"套装文件错误 套装信息从第二行开始 第4个参数为 int型 当前类型：{sections[index].Item.Type} 值：{sections[index].Item.GetItemText(this, nextItem)}");
                            break;
                        }
                        currentLen = 0;
                        items.Add(equipmentPartSet.EquType, equipmentPartSet);
                    }
                }
                if (items.Count > 0)
                {
                    if (dic.ContainsKey(itemIndex))
                    {
                        error.AppendLine($"套装文件错误 套装索引编号重复：{itemIndex}");
                    }
                    else
                    {
                        dic.Add(itemIndex, items);
                    }
                }
            }
            if (error.Length > 0)
            {
                AppSetting.Instance.GetIlogger()?.Error(error.ToString());
            }
            return dic.Count > 0;
        }

        /// <summary>
        /// 获取时装选择能力数据
        /// </summary>
        /// <returns></returns>
        public bool Getavatar_select_abilityItems(PvfFile file, out List<avatar_select_ability_Base> items)
        {
            items = new List<avatar_select_ability_Base>();
            var Data = file.Data;
            var DataLen = file.DataLen;

            int sectionId = this.Strtable.GetStringTableId("[avatar select ability]");
            if (sectionId == -1) return false;
            if (Data == null || DataLen < 7) return false;
            for (var index = 2; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                switch (type)
                {
                    case 5:
                        int currentIndex = index + 1;
                        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                        {
                            for (int i = index + 5; i < DataLen - 4; i += 5)
                            {
                                var type2 = (ScriptType)Data[i];
                                if (type2 == ScriptType.Section)
                                {
                                    return items.Count > 0;
                                }

                                var cmd = this.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1));

                                if (cmd == "[SKILL_LEVEL]")
                                {
                                    if (i + 15 < DataLen)
                                    {
                                        if (Data[i + 5] != (int)ScriptType.String) return items.Count > 0;
                                        if (Data[i + 10] != (int)ScriptType.Int) return items.Count > 0;
                                        if (Data[i + 15] != (int)ScriptType.Int) return items.Count > 0;

                                        string job = this.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 6));
                                        int skillId = BitConverter.ToInt32(Data, i + 11);
                                        int level = BitConverter.ToInt32(Data, i + 16);
                                        var item = new avatar_select_ability_Skill(cmd, job, skillId, level);

                                        this.GetJobSkillName(job, skillId, out string skillName);
                                        item.SkillName = skillName;
                                        items.Add(item);

                                        i += 15;
                                    }
                                }
                                else
                                {
                                    if (i + 10 < DataLen)
                                    {
                                        if (Data[i + 5] != (int)ScriptType.String) return items.Count > 0;
                                        if (Data[i + 10] != (int)ScriptType.Int) return items.Count > 0;

                                        string addType = this.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 6));
                                        int value = BitConverter.ToInt32(Data, i + 11);
                                        items.Add(new avatar_select_ability(cmd, addType, value));
                                        i += 10;
                                    }
                                }
                            }
                            return items.Count > 0;
                        }

                        break;
                }
            }
            return items.Count > 0;
        }

        public override string GetItemName(string filePath)
        {
            this.FileList.TryGetValue(filePath, out PvfFile? file);
            return GetItemName(file);
        }

        /// <summary>
        /// 获取脚本文件名称
        /// </summary>
        /// <param name="file"></param>
        /// <param name="convertSimplified">转换为简体中文</param>
        /// <returns></returns>
        public override string GetItemName(PvfFile? file)
        {
            if (file == null)
            {
                return null;
            }
            if (Strtable == null) return null;
            if (!Strtable.IsAny()) return null;

            if (!file.IsScriptFile) return null;
            var fileType = file.FileType;
            string? result = null;
            if (fileType == PvfFileType.shp)
            {
                result = GetShpItemName(file);
            }
            else
            {
                if (fileType == PvfFileType.equ)
                {
                    result = GetItemName(Strtable.NameLableOrSetNameLable, file);
                }
                else
                {
                    int nameLable = Strtable.GetNameLable(fileType);
                    result = GetItemName(nameLable, file);
                }
            }
            if (!string.IsNullOrEmpty(result))
            {
                return AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplifiedAutoMethods(result);
                //return convertSimplified && this.OverAllEncodingType == EncodingType.TW? Utools.ChineseHelper.ToSimplified(result) : result;
            }

            return null;
        }

        private string GetItemName(int nameLable, PvfFile file)
        {
            for (var i = 2; i < file.DataLen - 9; i += 5)
            {
                if (file.Data[i] != 5 || BitConverter.ToInt32(file.Data, i + 1) != nameLable)
                    continue;

                if (i < file.DataLen - 14 && file.Data[i + 5] == 9 && file.Data[i + 10] == 10)
                {
                    return Strview.GetStrText(file.Data[i + 6], Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 11)));
                }
                if (file.Data[i + 5] == 7)
                {
                    return Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 6));
                }
            }
            return null;
        }

        private string GetItemName(HashSet<int> nameLables, PvfFile file)
        {
            for (var i = 2; i < file.DataLen - 9; i += 5)
            {
                if (file.Data[i] != 5 || !nameLables.Contains(BitConverter.ToInt32(file.Data, i + 1)))
                    continue;

                if (i < file.DataLen - 14 && file.Data[i + 5] == 9 && file.Data[i + 10] == 10)
                {
                    return Strview.GetStrText(file.Data[i + 6], Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 11)));
                }
                if (file.Data[i + 5] == 7)
                {
                    return Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 6));
                }
            }
            return null;
        }

        /// <summary>
        /// 获取商店文件的NPC名称
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        private string GetShpItemName(PvfFile? file)
        {
            if (file.GetNpcId(this, out int npcId))
            {
                if (this.ListFileTable.CodeDic.TryGetValue("npc", out var codeDic))
                {
                    if (codeDic.TryGetValue(npcId, out var s))
                    {
                        var itemName = GetItemName(this.GetFile(s.FullPath));
                        if (itemName != null)
                        {
                            itemName = AppSetting.Instance.GetIlogger()?.GetStr("mess_Shop") + "-" + itemName;
                        }
                        return itemName;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="filePath"></param>
        public void DeleteFile(string filePath)
        {
            if (this.FileList.ContainsKey(filePath))
            {
                this.FileList.Remove(filePath);
            }
        }

        public DeleteFilesResultDto WebApiDeleteFiles(IEnumerable<string> files)
        {
            DeleteFilesResultDto result = new DeleteFilesResultDto();
            List<string> successList = new List<string>();
            List<string> errorList = new List<string>();
            foreach (var filePath in files)
            {
                if (this.FileList.ContainsKey(filePath))
                {
                    this.FileList.Remove(filePath);
                    successList.Add(filePath);
                }
                else
                {
                    errorList.Add(filePath);
                }
            }
            result.SuccessFiles = successList;
            result.ErrorFiles = errorList;
            return result;
        }

        /// <summary>
        /// 批量删除文件
        /// </summary>
        /// <param name="filePaths"></param>
        public void DeleteFiles(IEnumerable<string> filePaths)
        {
            foreach (var item in filePaths)
            {
                DeleteFile(item);
            }
        }

        /// <summary>
        /// 重命名文件
        /// </summary>
        /// <param name="olFilPath"></param>
        /// <param name="newFilePath"></param>
        /// <param name="reNameApplyTolstFile">是否应用于lst文件</param>
        public void RenameFile(string olFilPath, string newFilePath)
        {
            var file = this.GetFile(olFilPath);

            if (file == null)
            {
                this.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_RenameError"), olFilPath));
                return;
            }
            this.FileList.Remove(olFilPath);
            file.Rename(newFilePath);
            this.FileList.Add(file.FileName, file);
        }

        /// <summary>
        /// 重命名文件夹
        /// </summary>
        public void RenameFolder(string olPath, string olFolderName, string newName)
        {
            var x = olPath.LastIndexOf("/");
            string path = newName;
            if (x != -1)
            {
                path = olPath.Remove(x, olFolderName.Length + 1) + "/" + newName;
            }

            path = Utools.PathsHelper.PathFix(path);
            //if (x > 0)
            //{
            //    path = string.Concat(Utools.PathsHelper.PathFix(olPath.Remove(x)), newName, "/");
            //}
            var old = Utools.PathsHelper.PathFix(olPath);

            var files = this.GetFileObjs(old);
            var oldLength = old.Length;
            foreach (var file in files)
            {
                string nowFilePath = file.FileName;
                this.FileList.Remove(nowFilePath);
                var newFullPath = string.Concat(path, nowFilePath.Remove(0, oldLength));
                file.Rename(newFullPath);
                FileList.Add(file.FileName, file);
            }
        }

        /// <summary>
        ///     extract file to stream
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="file"></param>
        /// <param name="decompileBinaryAni"></param>
        /// <param name="decompileScript"></param>
        /// <returns></returns>
        public bool ExtractFile(Stream stream, PvfFile file, bool decompileBinaryAni, bool decompileScript,
            bool convertConvertSimplifiedChinese, bool isOlWebApi = false, bool? useCompatibleDecompiler = null)
        {
            if (file == null)
                return false;
            if (file.DataLen <= 0)
                return true;
            if (file.IsBinaryAniFile && decompileBinaryAni)
            {
                var (result, text) = BinaryAniCompiler.DecompileBinaryAni(file);
                if (result)
                {
                    var bytes = Encoding.UTF8.GetBytes(text);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Seek(0, SeekOrigin.Begin);
                }

                return result;
            }

            if (file.IsScriptFile && decompileScript)
            {
                string text;

                if (useCompatibleDecompiler == null)
                {
                    if (isOlWebApi)
                    {
                        if (AppSetting.Instance.ClientApiOptions.UseCompatibleDecompiler)
                        {
                            useCompatibleDecompiler = true;
                        }
                        else
                        {
                            useCompatibleDecompiler = AppSetting.Instance.PvfConfig.UseCompatibleDecompiler;
                        }
                    }
                    else
                    {
                        useCompatibleDecompiler = AppSetting.Instance.PvfConfig.UseCompatibleDecompiler;
                    }
                }

                text = useCompatibleDecompiler.Value
                    ? new ScriptFileCompilerOl(this).Decompile(file)
                    : new ScriptFileParserNew(file, this).PraseText();

                if (convertConvertSimplifiedChinese)
                    text = Utools.ChineseHelper.ToSimplified(text);

                var bytes = Encoding.UTF8.GetBytes(text);
                stream.Write(bytes, 0, bytes.Length);
                stream.Seek(0, SeekOrigin.Begin);
                return true;
            }

            if (AppSetting.Instance.PvfConfig.DefaultEncoding == EncodingType.TW && convertConvertSimplifiedChinese)
            {
                var text = Encoding.GetEncoding((int)EncodingType.TW).GetString(file.Data);

                text = Utools.ChineseHelper.ToSimplified(text);

                var bytes = Encoding.UTF8.GetBytes(text);

                stream.Write(bytes, 0, bytes.Length);
                stream.Seek(0, SeekOrigin.Begin);
            }
            else
            {
                //修复中文导出乱码的问题
                //var bytes = Encoding.UTF8.GetBytes(Encoding.GetEncoding((int)this.OverAllEncodingType).GetString(file.Data));
                //stream.Write(bytes, 0, bytes.Length);
                //stream.Seek(0, SeekOrigin.Begin);

                stream.Write(file.Data, 0, file.DataLen);
                stream.Seek(0, SeekOrigin.Begin);
            }
            return true;
        }

        #region 保存文件内容

        /// <summary>
        /// 保存文件内容
        /// </summary>
        /// <param name="file"></param>
        /// <param name="text"></param>
        /// <param name="encoding"></param>
        public override bool SaveFileText(PvfFile file, string fileText, EncodingType? encoding = null)
        {
            if (encoding == null)
            {
                encoding = this.OverAllEncodingType;
            }

            if (ContainerFormat == PvfContainerFormat.NewNkpi || file.ContainerFormat == PvfContainerFormat.NewNkpi)
            {
                var dataType = GetNewNkpiDataType(file);
                PrepareNewNkpiFile(file, dataType);
                if (dataType == 1)
                    return SaveFileAsNewNkpiScript(file, fileText);
                return SaveFileAsTextFile(file, fileText, encoding.Value);
            }

            if (file.FileType == PvfFileType.str)
            {
                fileText = AppSetting.Instance.PvfConfig.StrTableAndStrViewConvertStrContent(fileText);
            }

            if (file.IsScriptFile) //脚本文件检测
            {
                //
                if (fileText.Length >= 9 && fileText.Substring(0, 9) == "#PVF_File")
                    return SaveFileAsScript(file, fileText); //保存为脚本文件

                var dr = Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveAsScript")) == DevExpress.Mvvm.MessageResult.Yes;
                return !dr ? SaveFileAsTextFile(file, fileText, encoding.Value) : SaveFileAsScript(file, fileText);
            }

            //非脚本文件的情况
            if (file.IsBinaryAniFile)
                return SaveFileAsBinaryAni(file, fileText); //以ani形式保存
            if (fileText.Length > 10 && fileText.Substring(0, 9) == "#PVF_File")
            {
                return SaveFileAsScript(file, fileText);
            }
            return SaveFileAsTextFile(file, fileText, encoding.Value);
        }

        /// <summary>
        /// 保存文件内容
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="fileText"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        public override bool SaveFileText(string filePath, string fileText, EncodingType? encoding = null)
        {
            var file = this.GetFile(filePath);
            if (file == null)
            {
                Logger?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveFileError"), filePath));
                return false;
            }
            return SaveFileText(file, fileText, encoding);
        }

        /// <summary>
        ///     保存为脚本文件
        /// </summary>
        /// <param name="file"></param>
        /// <param name="fileText"></param>
        /// <returns></returns>
        public bool SaveFileAsScript(PvfFile file, string fileText)
        {
            if (ContainerFormat == PvfContainerFormat.NewNkpi || file.ContainerFormat == PvfContainerFormat.NewNkpi)
            {
                return SaveFileAsNewNkpiScript(file, fileText);
            }

            var bytes = new ScriptFileCompilerOl(this).Compile(file, fileText);
            if (bytes != null)
            {
                file.WriteFileData(bytes);
                if (file.FileType == PvfFileType.lst)
                {
                    //nstring.lst有更改时应刷新
                    if (file.FileName == "n_string.lst")
                    {
                        this.Strview.InitStringData(file, this, this.OverAllEncodingType);
                        return true;
                    }
                    if (file.FileName.IndexOf('/') < 0) return true;
                    Services.ServiceItemCodeTable.LoadLstFileItemCodes(file, this);
                    Logger?.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReloadLstSuccess"), file.FileName));
                }

                return true;
            }
            return false;
        }

        /// <summary>
        ///     保存为Ani
        /// </summary>
        /// <param name="file"></param>
        /// <param name="fileText"></param>
        /// <returns></returns>
        public bool SaveFileAsBinaryAni(PvfFile file, string fileText)
        {
            var (result, data, error) = BinaryAniCompiler.CompileBinaryAni(fileText, file.FileName);
            if (!result)
            {
                Logger.Error(new List<ErrorItem>() { error });

                Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError10"));
            }
            else
            {
                file.WriteFileData(data);
            }

            return true;
        }

        public bool SaveFileAsTextFile(PvfFile file, string fileText, EncodingType encoding)
        {
            if (ContainerFormat == PvfContainerFormat.NewNkpi || file.ContainerFormat == PvfContainerFormat.NewNkpi)
            {
                PrepareNewNkpiFile(file, GetNewNkpiDataType(file));
                if (file.NewPvfDataType == 3)
                {
                    var unicodeBytes = Encoding.Unicode.GetBytes(fileText);
                    file.InitPlainFile(unicodeBytes, unicodeBytes.Length, true);
                    return true;
                }
                if (file.NewPvfDataType == 4)
                {
                    var bytes = encoding == EncodingType.Unicode
                        ? Encoding.Unicode.GetBytes(fileText)
                        : Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                    file.InitPlainFile(bytes, bytes.Length, true);
                    return true;
                }
            }

            switch (encoding)
            {
                case EncodingType.TW:
                    //fileText = Utools.ChineseHelper.ToTraditional(fileText);
                    break;

                case EncodingType.CN:
                    fileText = Utools.ChineseHelper.ToSimplified(fileText);
                    break;

                case EncodingType.KR:
                    break;

                case EncodingType.JP:
                    break;

                case EncodingType.UTF8:
                    var bytesUtf = Encoding.UTF8.GetBytes(fileText);
                    file.WriteFileData(bytesUtf);
                    break;

                case EncodingType.Unicode:
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(encoding), encoding, null);
            }

            var bytesC = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
            file.WriteFileData(bytesC);

            if (file.FileName.IndexOf(".str", StringComparison.OrdinalIgnoreCase) > 0) //reload Str
                this.Strview.ReloadstrFile(file.FileName, fileText, this);
            return true;
        }

        #endregion 保存文件内容

        #region 导入文件

        /// <summary>
        ///     导入更新原有的文件
        /// </summary>
        /// <param name="file"></param>
        /// <param name="stream"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public bool ImportUpdateFile(PvfFile file, Stream stream, string fileName, bool compileScript,
            bool compileBinaryAni, bool convertChinese, bool compileChinaScriptFile = false, bool compile70PlusAni = false)
        {
            if (stream == null || stream.Length == 0L)
            {
                //Logger.Warning($"导入 :: 注意文件内容为空：file://{fileName} ");
            }
            var status = this.UpdateFile(file, stream,
             compileScript, compileBinaryAni, convertChinese, compileChinaScriptFile, compile70PlusAni);
            if (status) return true;
            var importErrorFormat = AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportError");
            Logger?.Warning(string.IsNullOrEmpty(importErrorFormat) ? "导入失败：" + fileName : string.Format(importErrorFormat, fileName));
            return false;
        }

        /// <summary>
        /// 从流导入一个新文件
        /// </summary>
        /// <returns></returns>
        public bool ImportNewFile(string filePath, Stream stream, bool compileScript,
            bool compileBinaryAni, bool convertChinese)
        {
            var file = new PvfFile(filePath);
            if (ContainerFormat == PvfContainerFormat.NewNkpi)
                PrepareNewNkpiFile(file, InferNewNkpiDataType(filePath));
            var result = this.ImportUpdateFile(file, stream, filePath, compileScript, compileBinaryAni, convertChinese);
            if (result)
            {
                filePath = file.FileName;
                lock (this)
                {
                    this.FileList.TryAdd(filePath, file);
                }
            }
            return result;
        }

        /// <summary>
        ///     update file form stream
        /// </summary>
        /// <param name="file"></param>
        /// <param name="stream"></param>
        /// <param name="compileBinaryAni"></param>
        /// <param name="compileScript"></param>
        /// <param name="useAppendMode"></param>
        /// <param name="convertChinese"></param>
        /// <returns></returns>
        public bool UpdateFile(PvfFile file, Stream stream, bool compileScript,
            bool compileBinaryAni, bool convertChinese, bool compileChinaScriptFile = false, bool compile70PlusAni = false)
        {
            if (stream == null || stream.Length <= 0L) return (true); // 空文件返回

            var buffer = new byte[stream.Length];
            stream.Seek(0, SeekOrigin.Begin); //7z 导入问题修复
            stream.Read(buffer, 0, buffer.Length);
            var str = Encoding.UTF8.GetString(buffer).TrimEnd(new char[1]);

            if (ContainerFormat == PvfContainerFormat.NewNkpi || file.ContainerFormat == PvfContainerFormat.NewNkpi)
            {
                var dataType = GetNewNkpiDataType(file);
                PrepareNewNkpiFile(file, dataType);
                if (dataType == 1)
                {
                    if (str.Length >= 9 && str.Substring(0, 9).Equals("#pvf_file", StringComparison.OrdinalIgnoreCase))
                        return SaveFileAsNewNkpiScript(file, str);
                    return SaveNewNkpiRawScript(file, buffer);
                }

                file.NewPvfRawData = null;
                file.InitPlainFile(buffer, buffer.Length, true);
                return true;
            }

            if (convertChinese)
            {
                str = Utools.ChineseHelper.ToTraditional(str);
                buffer = Encoding.UTF8.GetBytes(str);
            }

            //ani导入处理
            if (compileBinaryAni && file.IsBinaryAniFile && str.Length > 10 &&
                str.Substring(0, 9).ToLower() == "#pvf_file")
            {
                var (result, data, error) = BinaryAniCompiler.CompileBinaryAni(str, file.FileName, compile70PlusAni);
                if (!result)
                {
                    Logger.Error(new List<ErrorItem>() { error });
                    return (false);
                }
                file.WriteFileData(data);
                return (true);
            }

            if (compileScript && str.Length > 10 && str.Substring(0, 9).ToLower() == "#pvf_file")
            {
                if (ContainerFormat == PvfContainerFormat.NewNkpi || file.ContainerFormat == PvfContainerFormat.NewNkpi)
                    return SaveFileAsNewNkpiScript(file, str);

                var data = new ScriptFileCompilerOl(this).Compile(file, str, compileChinaScriptFile);
                if (data == null)
                    return (false);
                file.WriteFileData(data);
                return (true);
            }

            file.WriteFileData(buffer);
            return (true);
        }

        #endregion 导入文件

        /// <summary>
        ///     移动目录下的文件到新的目录，返回新的文件名
        /// </summary>
        /// <param name="path"></param>
        /// <param name="newPath"></param>
        /// <param name="cut"></param>
        public IEnumerable<string> MoveFile(string path, string newPath, bool cut)
        {
            lock (FileList)
            {
                if (FileList.ContainsKey(path))
                {
                    string name;
                    newPath = Utools.PathsHelper.PathFix(newPath);
                    if (cut)
                    {
                        var obj = GetFile(path);
                        if (obj == null) return null;
                        var newName = newPath + obj.ShortName;
                        while (GetFile(newName) != null) newName += "(copy)";
                        obj.Rename(newName);
                        FileList.Remove(path);
                        FileList.Add(newName, obj);
                        name = newName;
                    }
                    else
                    {
                        var obj = GetFile(path);
                        if (obj == null) return null;
                        var newName = newPath + obj.ShortName;
                        var newFile = new PvfFile();
                        while (GetFile(newName) != null) newName += "(copy)";
                        newFile.InitNewCopyFile(obj.Data, newName);
                        FileList.Add(newName, newFile);
                        name = newName;
                    }

                    var lst = new List<string> { name };
                    return lst;
                }
                else
                {
                    newPath = Utools.PathsHelper.PathFix(newPath);
                    int delPath;
                    if (path.Contains("/"))
                        delPath = path.LastIndexOf('/') + 1;
                    else
                        delPath = 0;
                    path = Utools.PathsHelper.PathFix(path);
                    var lst = new List<string>();
                    if (cut)
                        foreach (var x in GetFileObjs(path))
                        {
                            var newName = string.Concat(newPath, x.FileName.Remove(0, delPath));
                            while (GetFile(newName) != null) newName += "(copy)";
                            FileList.Remove(x.FileName);
                            x.Rename(newName);
                            lst.Add(newName);
                            FileList.Add(newName, x);
                        }
                    else
                        foreach (var x in GetFileObjs(path))
                        {
                            var newName = string.Concat(newPath, x.FileName.Remove(0, delPath));
                            while (GetFile(newName) != null) newName += "(copy)";
                            var newFile = new PvfFile();
                            newFile.InitNewCopyFile(x.Data, newName);
                            lst.Add(newFile.FileName);
                            FileList.Add(newName, newFile);
                        }

                    return lst;
                }
            }
        }

        /// <summary>
        /// 获取对应文件的 lst 以lst文件名分割
        /// </summary>
        /// <returns></returns>
        public ConcurrentDictionary<string, ConcurrentDictionary<int, string>> FilesToLstDic(IEnumerable<PvfFile> files)
        {
            ConcurrentDictionary<string, ConcurrentDictionary<int, string>> lstDic = new();
            foreach (var file in files)
            {
                if (file.IsScriptFile)
                {
                    var row = file.ToLstItem();
                    if (row != null)
                    {
                        var header = file.GetLstPathHeader();
                        if (this.ListFileTable.LstFilePaths.ContainsKey(header))
                        {
                            header = this.ListFileTable.LstFilePaths[header];
                        }
                        if (!lstDic.ContainsKey(header))
                        {
                            lstDic.TryAdd(header, new ConcurrentDictionary<int, string>(new List<KeyValuePair<int, string>>() { row.Value }));
                        }
                        else
                        {
                            if (!lstDic[header].ContainsKey(row.Value.Key))
                            {
                                lstDic[header].TryAdd(row.Value.Key, row.Value.Value);
                            }
                        }
                    }
                }
            };
            return lstDic;
        }

        /// <summary>
        /// 获取对应文件的 lst 以lst文件名分割
        /// </summary>
        /// <param name="fileList"></param>
        /// <returns></returns>
        public ConcurrentDictionary<string, ConcurrentDictionary<int, string>> FilesToLstDic(IEnumerable<string> fileList)
        {
            List<PvfFile> files = new List<PvfFile>();
            foreach (var item in fileList)
            {
                if (this.FileList.TryGetValue(item, out var file))
                {
                    files.Add(file);
                }
            }
            return FilesToLstDic(files);
        }

        /// <summary>
        /// 获取物品名称和物品代码
        /// </summary>
        /// <param name="fileList"></param>
        /// <returns></returns>
        public string GetItemCodeAndItemNames(IEnumerable<string> fileList, out int outCount)
        {
            StringBuilder bui = new StringBuilder();
            int count = 0;
            List<string> itemNames = new List<string>();

            foreach (var item in fileList)
            {
                if (FileList.TryGetValue(item, out PvfFile? file))
                {
                    var itemCode = file.ItemCode;
                    var itemName = this.GetItemName(file);
                    if (itemCode != null || itemName != null)
                    {
                        count++;
                        if (AppSetting.Instance.TreeSetting.TreeListGetItemNameAndItemCodeFormat == Models.Options.Enums.TreeListGetItemNameAndItemCodeFormat.名称在前_代码在后)
                        {
                            itemNames.Add($"{itemName}{AppSetting.Instance.TreeSetting.GetItemNameAndItemCodeSplitChar}{itemCode}");
                        }
                        else
                        {
                            itemNames.Add($"{itemCode}{AppSetting.Instance.TreeSetting.GetItemNameAndItemCodeSplitChar}{itemName}");
                        }
                    }
                }
            }
            if (AppSetting.Instance.TreeSetting.GetItemNameAndItemCodeIsSort)
            {
                itemNames.Sort((a, b) => a.CompareTo(b));
            }

            outCount = count;
            return string.Join("\r\n", itemNames);
        }

        /// <summary>
        /// 新建空白PVF
        /// </summary>
        public void AddNewEmptyPvfFile()
        {
            this.FileList = new Dictionary<string, PvfFile>();
            this.Guid = Encoding.UTF8.GetBytes("fa08bf71-4395-6a4b-a3e3-261789fee129");
            this.FileVersion = int.Parse("66282");
            _guidLen = 36;
            Strtable.InitDefault();
            Strview.InitDefault();
            this.PvfIsOpen = true;
            var testPath = "test.txt";

            this.FileList.Add(testPath, new PvfFile(testPath));
            this.SaveFileText(testPath, "//测试文件，请删除\r\n//Test file, please delete\r\n//테스트 파일, 삭제해 주세요\r\n//テストファイル、削除してください");

            string stringBin = "stringtable.bin";
            this.FileList.Add(stringBin, new PvfFile(stringBin));

            //FileList.Add("stringtable.bin", new PvfFile("stringtable.bin"));
        }

        public bool GetJobSkillName(string jobType, int skillId, out string? skillName)
        {
            string lstName = null; skillName = null;
            switch (jobType)
            {
                case "[common]"://通用 随便找个lst获取通用技能
                    lstName = "skill/swordman";
                    break;

                case "[swordman]"://男鬼剑士
                    lstName = "skill/swordman";
                    break;

                case "[fighter]"://女格斗家
                    lstName = "skill/fighter";
                    break;

                case "[gunner]"://男神枪手
                    lstName = "skill/gunner";
                    break;

                case "[mage]"://女魔法师
                    lstName = "skill/mage";
                    break;

                case "[priest]"://男圣职者
                    lstName = "skill/priest";
                    break;

                case "[at gunner]"://女神枪手
                    lstName = "skill/atgunner";
                    break;

                case "[at fighter]"://男格斗家
                    lstName = "skill/atfighter";
                    break;

                case "[at mage]"://男魔法师
                    lstName = "skill/atmage";
                    break;

                case "[demonic swordman]"://黑暗武士
                    lstName = "skill/demonicswordman";
                    break;

                case "[creator mage]"://缔造者
                    lstName = "skill/creatormage";
                    break;

                case "[at swordman]"://女鬼剑士
                    lstName = "skill/atswordman";
                    break;

                case "[thief]"://暗夜使者
                    lstName = "skill/thief";
                    break;

                case "[knight]"://守护者
                    lstName = "skill/knight";
                    break;

                case "[demonic lancer]"://魔枪士
                    lstName = "skill/demoniclancer";
                    break;

                case "[at priest]"://女圣职者
                    lstName = "skill/atpriest";
                    break;

                case "[gun blader]"://枪剑士
                    lstName = "skill/gunblader";
                    break;

                default:
                    lstName = null;
                    break;
            }
            if (lstName == null)
            {
                return false;
            }
            return GetJobSkillName2(lstName, skillId, out skillName);
        }

        private bool GetJobSkillName2(string skillLstName, int skillId, out string skillName)
        {
            var filePath = this.ListFileTable.ItemCodeConvertFilePath(skillLstName, skillId);
            if (filePath == null)
            {
                skillName = $"在：{skillLstName}找不到 技能ID：{skillId}";
                return false;
            }
            skillName = this.GetItemName(filePath);
            if (string.IsNullOrEmpty(skillName))
            {
                skillName = "未知技能";
            }
            return true;
        }

        public async void Tr()
        {
            var equFiles = this.GetFileObjs("equipment");
            HashSet<string> notDelFiles = new();//保留的文件
            notDelFiles.Add("equipment/equipment.lst");
            notDelFiles.Add("equipment/equipment.kor.str");
            foreach (var item in equFiles)
            {
                var itemCode = item.ItemCode;
                if (itemCode != null)
                {
                    notDelFiles.Add(item.FileName);
                }
            }
            var stkFiles = this.GetFileObjs("stackable");
            notDelFiles.Add("stackable/stackable.kor.str");
            notDelFiles.Add("stackable/stackable.lst");
            foreach (var item in stkFiles)
            {
                var itemCode = item.ItemCode;
                if (itemCode != null)
                {
                    notDelFiles.Add(item.FileName);
                }
            }

            var skillFiles = GetFileObjs("skill");
            notDelFiles.Add("skill/skill.kor.str");
            foreach (var item in skillFiles)
            {
                if (item.ItemCode != null || (item.FileType == PvfFileType.lst))
                {
                    notDelFiles.Add(item.FileName);
                }
            }
            notDelFiles.Add("n_string.lst");
            notDelFiles.Add("stringtable.bin");
            notDelFiles.Add("etc/equipmentpartset.etc");
            foreach (var item in this.FileList.ToArray())
            {
                if (!notDelFiles.Contains(item.Key))
                {
                    FileList.Remove(item.Key);
                }
            }
            //裁剪
            //await this.Strview.TrimmableStringView(this);
            await this.Strtable.DeletingInvalidReferences(this);
            this.Logger.ShowMsg("SUCCESS");
        }
    }
}
