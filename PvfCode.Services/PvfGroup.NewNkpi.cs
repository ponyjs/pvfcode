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

                progress?.Report(1);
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
                progress?.Report(0.01);
                var stringPool = _newNkpiArchive?.StringPool ?? new NewNkpiStringPool(null);

                if (_newNkpiArchive != null && !HasNewNkpiPackChanged())
                {
                    _newNkpiArchive.SaveOriginal(filePath, new ScaledProgress(progress, 0.02, 0.84));
                    PvfPackFilePath = filePath;
                    progress?.Report(0.88);
                    ReloadNewNkpiArchiveAfterSave(filePath);
                    progress?.Report(0.96);
                    ResetNewNkpiSaveState();
                    progress?.Report(1);
                    return Task.FromResult(result);
                }

                var files = new List<NewNkpiBuildFile>(FileList.Count);
                var nValue = 0;
                foreach (var file in FileList.Values)
                {
                    file.ContainerFormat = PvfContainerFormat.NewNkpi;
                    var dataType = GetNewNkpiDataType(file);
                    files.Add(new NewNkpiBuildFile
                    {
                        FullPath = file.FileName,
                        OriginalIndex = file.NewPvfOriginalIndex,
                        DataType = dataType,
                        RawData = GetNewNkpiRawData(file, dataType, stringPool),
                        IsUpdated = file.IsUpdated || file.IsNewFile
                    });

                    if (nValue % 2048 == 0)
                        progress?.Report(0.02 + nValue * 0.13 / Math.Max(1, FileList.Count));
                    nValue++;
                }

                if (_newNkpiArchive != null)
                    _newNkpiArchive.SaveWithTemplate(filePath, files, stringPool, Guid, new ScaledProgress(progress, 0.15, 0.75));
                else
                    NewNkpiArchive.Save(filePath, files, stringPool, Guid, new ScaledProgress(progress, 0.15, 0.75));

                PvfPackFilePath = filePath;
                progress?.Report(0.90);
                ReloadNewNkpiArchiveAfterSave(filePath);
                progress?.Report(0.94);
                RefreshNewNkpiOriginalIndexes(progress);
                ResetNewNkpiSaveState();
                progress?.Report(1);
            }
            catch (Exception ex)
            {
                result.Msg = ex.Message;
            }
            return Task.FromResult(result);
        }

        private sealed class ScaledProgress : IProgress<double>
        {
            private readonly IProgress<double>? _inner;
            private readonly double _start;
            private readonly double _length;

            public ScaledProgress(IProgress<double>? inner, double start, double length)
            {
                _inner = inner;
                _start = start;
                _length = length;
            }

            public void Report(double value)
            {
                if (_inner == null)
                    return;

                if (value > 1)
                    value = value <= 100 ? value / 100 : 1;
                if (value < 0)
                    value = 0;
                if (value > 1)
                    value = 1;

                _inner.Report(_start + value * _length);
            }
        }

        private bool HasNewNkpiPackChanged()
        {
            if (_newNkpiArchive == null || FileList.Count != _newNkpiArchive.Entries.Count)
                return true;

            for (var i = 0; i < _newNkpiArchive.Entries.Count; i++)
            {
                var entry = _newNkpiArchive.Entries[i];
                var fullPath = NewNkpiArchive.CombinePath(entry.Path, entry.Name);
                if (!FileList.TryGetValue(fullPath, out var file))
                    return true;
                if (file.IsUpdated || file.IsNewFile)
                    return true;
                if (file.NewPvfOriginalIndex != i || file.NewPvfDataType != entry.DataType)
                    return true;
            }

            return false;
        }

        private void RefreshNewNkpiOriginalIndexes(IProgress<double>? progress)
        {
            if (_newNkpiArchive == null)
                return;

            for (var i = 0; i < _newNkpiArchive.Entries.Count; i++)
            {
                var entry = _newNkpiArchive.Entries[i];
                var fullPath = NewNkpiArchive.CombinePath(entry.Path, entry.Name);
                if (!FileList.TryGetValue(fullPath, out var file))
                    continue;

                file.NewPvfOriginalIndex = i;
                file.NewPvfDataType = entry.DataType;
                if (entry.DataType == 1)
                    file.NewPvfRawData = _newNkpiArchive.GetFileRawData(entry);

                if (i % 2048 == 0)
                    progress?.Report(0.94 + i * 0.05 / Math.Max(1, _newNkpiArchive.Entries.Count));
            }

            progress?.Report(0.99);
        }

        private void ReloadNewNkpiArchiveAfterSave(string filePath)
        {
            _newNkpiArchive = NewNkpiArchive.Open(filePath);
            Guid = _newNkpiArchive.Header.Guid;
            _newNkpiArchive.StringPool.InitStringtable(Strtable);
            Strview.InitDefault();
        }

        private void ResetNewNkpiSaveState()
        {
            foreach (var file in FileList.Values)
            {
                file.ContainerFormat = PvfContainerFormat.NewNkpi;
                file.IsUpdated = false;
                file.IsNewFile = false;
            }
        }

        private bool SaveFileAsNewNkpiScript(PvfFile file, string fileText)
        {
            if (string.IsNullOrWhiteSpace(fileText) || !fileText.TrimStart().StartsWith("#PVF_File", StringComparison.OrdinalIgnoreCase))
            {
                Logger?.Error("新版脚本保存失败：DataType=1 文件必须以 #PVF_File 开头：" + file.FileName);
                return false;
            }

            var stringPool = _newNkpiArchive?.StringPool ?? new NewNkpiStringPool(null);
            byte[] rawBytes;
            try
            {
                rawBytes = NewNkpiScriptCodec.CompileToNewScript(fileText, stringPool);
                stringPool.SyncStringtable(Strtable);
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
            if (file.NewPvfDataType == 1 || file.NewPvfDataType == 3 || file.NewPvfDataType == 4)
                return file.NewPvfDataType;
            if (file.Data != null && file.DataLen >= 2 && file.Data[0] == 0xB0 && file.Data[1] == 0xD0)
                return 1;
            return InferNewNkpiDataType(file.FileName);
        }

        private static int InferNewNkpiDataType(string filePath)
        {
            var extension = Path.GetExtension(filePath ?? string.Empty).ToLowerInvariant();
            return extension switch
            {
                ".lua" or ".xui" or ".str" or ".cos" or ".atlas" or ".json" => 3,
                ".ctp" or ".skel" => 4,
                _ => 1
            };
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

        private bool SaveNewNkpiRawScript(PvfFile file, byte[] rawData)
        {
            rawData ??= Array.Empty<byte>();
            if (!IsValidNewNkpiRawScript(rawData))
            {
                Logger?.Error("新版脚本导入失败：DataType=1 文件必须是 #PVF_File 文本或有效新版 token 数据：" + file.FileName);
                return false;
            }

            var stringPool = _newNkpiArchive?.StringPool ?? new NewNkpiStringPool(null);
            var legacyBytes = NewNkpiScriptCodec.DecodeToLegacyScript(rawData, stringPool);
            stringPool.SyncStringtable(Strtable);
            file.ContainerFormat = PvfContainerFormat.NewNkpi;
            file.NewPvfDataType = 1;
            file.InitPlainFile(legacyBytes, legacyBytes.Length, true);
            file.NewPvfRawData = rawData.ToArray();
            return true;
        }

        private static bool IsValidNewNkpiRawScript(byte[] rawData)
        {
            if (rawData == null || rawData.Length == 0)
                return true;
            if (rawData.Length % 5 != 0)
                return false;

            for (var i = 0; i < rawData.Length; i += 5)
            {
                switch (rawData[i])
                {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                        break;
                    default:
                        return false;
                }
            }
            return true;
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
            return NewNkpiScriptCodec.DecompileLegacyView(this, file, useCompatibleDecompiler);
        }
    }
}
