using PvfCode.Dot;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services;
using PvfCode.Services.PvfNkpi;
using System.Text;

namespace PvfCode
{
    public partial class PvfGroup
    {
        private NewNkpiArchive? _newNkpiArchive;

        private Task<bool> OpenNewNkpiPvfPack(string path, IProgress<double> progress)
        {
            try
            {
                PvfPackFilePath = path;
                ContainerFormat = PvfContainerFormat.NewNkpi;
                _newNkpiArchive = NewNkpiArchive.Open(path);
                Guid = _newNkpiArchive.Header.Guid;
                FileVersion = 0;
                FileList = new Dictionary<string, PvfFile>(_newNkpiArchive.Header.FileCount);
                _newNkpiArchive.StringPool.InitStringtable(Strtable);
                Strview.InitDefault();

                for (var i = 0; i < _newNkpiArchive.Entries.Count; i++)
                {
                    var entry = _newNkpiArchive.Entries[i];
                    var fullPath = NewNkpiArchive.CombinePath(entry.Path, entry.Name);
                    if (string.IsNullOrWhiteSpace(fullPath))
                        fullPath = "unknown_" + i;

                    var rawData = _newNkpiArchive.GetFileRawData(entry);
                    var fileData = entry.DataType == 1
                        ? NewNkpiScriptCodec.DecodeToLegacyScript(rawData, _newNkpiArchive.StringPool)
                        : rawData;

                    var file = new PvfFile(fullPath)
                    {
                        ContainerFormat = PvfContainerFormat.NewNkpi,
                        NewPvfDataType = entry.DataType,
                        NewPvfOriginalIndex = entry.OriginalIndex,
                        IsNewFile = false
                    };
                    file.InitPlainFile(fileData, fileData.Length, false);
                    if (entry.DataType == 1)
                        file.NewPvfRawData = rawData;

                    var key = file.FileName;
                    while (FileList.ContainsKey(key))
                        key += "(diff)";
                    FileList.Add(key, file);

                    if (i % 2048 == 0)
                        progress?.Report(Utools.ProgressHelper.GetProgressNum(i, _newNkpiArchive.Entries.Count));
                }

                progress?.Report(100);
                Task.Run(() =>
                {
                    Task.Run(() =>
                    {
                        GetEquipmentpartsetInfo(this, out var dic);
                        EquipmentPartSetTable.Init(this, dic);
                    });
                    Task.Run(() => ServiceItemCodeTable.Init(this));
                });
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_OpenPackageError"), ex.Message));
                ContainerFormat = PvfContainerFormat.Legacy;
                _newNkpiArchive = null;
                return Task.FromResult(false);
            }
        }

        private Task<ResultData> SaveNewNkpiPvfPackTask(string filePath, IProgress<double> progress)
        {
            var result = new ResultData();
            try
            {
                var stringPool = _newNkpiArchive?.StringPool ?? new NewNkpiStringPool(null);
                var files = new List<NewNkpiBuildFile>(FileList.Count);
                foreach (var file in FileList.Values)
                {
                    file.ContainerFormat = PvfContainerFormat.NewNkpi;
                    var dataType = GetNewNkpiDataType(file);
                    files.Add(new NewNkpiBuildFile
                    {
                        FullPath = file.FileName,
                        OriginalIndex = file.NewPvfOriginalIndex,
                        DataType = dataType,
                        RawData = GetNewNkpiRawData(file, dataType, stringPool)
                    });
                }

                NewNkpiArchive.Save(filePath, files, stringPool, Guid, progress);
                foreach (var file in FileList.Values)
                {
                    file.IsUpdated = false;
                    file.IsNewFile = false;
                }
            }
            catch (Exception ex)
            {
                result.Msg = ex.Message;
            }
            return Task.FromResult(result);
        }

        private bool SaveFileAsNewNkpiScript(PvfFile file, string fileText)
        {
            var stringPool = _newNkpiArchive?.StringPool ?? new NewNkpiStringPool(null);
            byte[] rawBytes;
            try
            {
                rawBytes = NewNkpiScriptCodec.CompileToNewScript(fileText, stringPool);
            }
            catch (Exception ex)
            {
                Logger?.Error("新版脚本编译失败：" + ex.Message);
                return false;
            }

            var bytes = NewNkpiScriptCodec.DecodeToLegacyScript(rawBytes, stringPool);
            file.ContainerFormat = PvfContainerFormat.NewNkpi;
            file.NewPvfDataType = 1;
            file.InitPlainFile(bytes, bytes.Length, true);
            file.NewPvfRawData = rawBytes;
            if (file.FileType == PvfFileType.lst)
            {
                if (file.FileName.IndexOf('/') >= 0)
                {
                    ServiceItemCodeTable.LoadLstFileItemCodes(file, this);
                    Logger?.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ReloadLstSuccess"), file.FileName));
                }
            }
            return true;
        }

        private int GetNewNkpiDataType(PvfFile file)
        {
            if (file.NewPvfDataType == 1 || file.NewPvfDataType == 3)
                return file.NewPvfDataType;
            if (file.IsScriptFile)
                return 1;
            return 3;
        }

        private byte[] GetNewNkpiRawData(PvfFile file, int dataType, NewNkpiStringPool stringPool)
        {
            if (file.Data == null || file.DataLen <= 0)
                return Array.Empty<byte>();

            if (dataType == 1)
            {
                if (file.NewPvfRawData != null)
                    return file.NewPvfRawData.ToArray();

                return NewNkpiScriptCodec.EncodeFromLegacyScript(
                    file.Data,
                    file.DataLen,
                    stringPool,
                    id => Strtable.GetStringItem(id));
            }

            var raw = new byte[file.DataLen];
            Buffer.BlockCopy(file.Data, 0, raw, 0, file.DataLen);
            return raw;
        }

        private void PrepareNewNkpiFile(PvfFile file, int dataType)
        {
            file.ContainerFormat = PvfContainerFormat.NewNkpi;
            file.NewPvfDataType = dataType;
            if (file.NewPvfOriginalIndex < 0)
                file.NewPvfOriginalIndex = -1;
        }

        internal string DecompileNewNkpiScript(PvfFile file, bool useCompatibleDecompiler)
        {
            if (_newNkpiArchive?.StringPool != null && file.NewPvfRawData != null)
                return NewNkpiScriptCodec.DecompileNewScript(file.NewPvfRawData, _newNkpiArchive.StringPool);

            return NewNkpiScriptCodec.DecompileLegacyView(this, file, useCompatibleDecompiler);
        }
    }
}
