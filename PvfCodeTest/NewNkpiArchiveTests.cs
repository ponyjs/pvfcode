using System.Text;
using PvfCode;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services;
using PvfCode.Services.PvfNkpi;

namespace PvfCodeTest
{
    [TestClass]
    public class NewNkpiArchiveTests
    {
        [TestMethod]
        public void 新旧Pvf格式检测_能区分Nkpi头()
        {
            var newPvf = FindSample("Script_new.pvf");
            var oldPvf = FindSample("Script_old.pvf");

            Assert.IsTrue(NewNkpiArchive.IsNewNkpi(newPvf));
            Assert.IsFalse(NewNkpiArchive.IsNewNkpi(oldPvf));
        }

        [TestMethod]
        public void 新版Pvf读取_能解析文件表和典型内容()
        {
            var archive = NewNkpiArchive.Open(FindSample("Script_new.pvf"));

            Assert.IsTrue(archive.Header.FileCount > 0);
            Assert.AreEqual(archive.Header.FileCount, archive.Entries.Count);
            Assert.IsTrue(archive.Entries.Count(e => e.DataType == 1) > 0);
            Assert.IsTrue(archive.Entries.Count(e => e.DataType == 3) > 0);

            AssertScriptEntryReadable(archive, ".ai", ".aic");
            AssertScriptEntryReadable(archive, ".equ");
            AssertScriptEntryReadable(archive, ".lst");

            var luaEntry = archive.Entries.FirstOrDefault(e =>
                e.DataType == 3 && FullPath(e).EndsWith(".lua", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(luaEntry, "未找到新版 DataType=3 的 Lua 文件");

            var luaText = Encoding.Unicode.GetString(archive.GetFileRawData(luaEntry!)).TrimEnd('\0');
            Assert.IsFalse(string.IsNullOrWhiteSpace(luaText), "Lua 文本为空");
        }

        [TestMethod]
        public void 新版Pvf保存_未修改时保持原始字节不变()
        {
            var sample = FindSample("Script_new.pvf");
            var archive = NewNkpiArchive.Open(sample);
            var files = archive.Entries.Select(e => new NewNkpiBuildFile
            {
                FullPath = FullPath(e),
                OriginalIndex = e.OriginalIndex,
                DataType = e.DataType,
                RawData = Array.Empty<byte>(),
                IsUpdated = false
            }).ToList();

            var tempPath = Path.Combine(Path.GetTempPath(), "PvfCodeTest_" + Guid.NewGuid().ToString("N") + ".pvf");
            try
            {
                archive.SaveWithTemplate(tempPath, files, archive.StringPool, archive.Header.Guid, null);
                CollectionAssert.AreEqual(File.ReadAllBytes(sample), File.ReadAllBytes(tempPath));
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        [TestMethod]
        public void 新版Pvf保存_重建后可重新读取修改内容()
        {
            var archive = NewNkpiArchive.Open(FindSample("Script_new.pvf"));
            var files = BuildFiles(archive);

            var scriptFile = files.FirstOrDefault(f =>
                f.DataType == 1 && f.RawData.Length >= 5 && f.RawData.Length % 5 == 0 && FindTokenOffset(f.RawData, 0) >= 0);
            Assert.IsNotNull(scriptFile, "未找到可修改整数 token 的脚本文件");

            var scriptPath = scriptFile!.FullPath;
            var scriptRaw = scriptFile.RawData.ToArray();
            var intOffset = FindTokenOffset(scriptRaw, 0);
            var newIntValue = BitConverter.ToInt32(scriptRaw, intOffset + 1) + 1;
            WriteInt32(scriptRaw, intOffset + 1, newIntValue);

            var addedString = "codex新增字符串_" + Guid.NewGuid().ToString("N");
            var addedMagic = archive.StringPool.GetOrAddMagic(addedString);
            scriptFile.RawData = AppendToken(scriptRaw, 6, addedMagic);
            scriptFile.IsUpdated = true;

            var luaFile = files.FirstOrDefault(f =>
                f.DataType == 3 && f.FullPath.EndsWith(".lua", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(luaFile, "未找到可修改的 Lua 文件");

            var luaText = "-- 新版 PVF Lua 写回测试\r\nreturn 2026\r\n";
            luaFile!.RawData = Encoding.Unicode.GetBytes(luaText);
            luaFile.IsUpdated = true;

            var renameFile = files.First(f => f != scriptFile && f != luaFile);
            var oldRenamePath = renameFile.FullPath;
            var renamedPath = "__codex_test__/renamed_" + LeafName(oldRenamePath);
            renameFile.FullPath = renamedPath;
            renameFile.IsUpdated = true;

            var deleteFile = files.First(f => f != scriptFile && f != luaFile && f != renameFile);
            var deletedPath = deleteFile.FullPath;
            files.Remove(deleteFile);

            const string addedPath = "__codex_test__/added.lua";
            const string addedLuaText = "-- 新版 PVF 新增文件测试\r\nreturn 1\r\n";
            files.Add(new NewNkpiBuildFile
            {
                FullPath = addedPath,
                OriginalIndex = -1,
                DataType = 3,
                RawData = Encoding.Unicode.GetBytes(addedLuaText),
                IsUpdated = true
            });

            var tempPath = Path.Combine(Path.GetTempPath(), "PvfCodeTest_" + Guid.NewGuid().ToString("N") + ".pvf");
            try
            {
                archive.SaveWithTemplate(tempPath, files, archive.StringPool, archive.Header.Guid, null);
                var reopened = NewNkpiArchive.Open(tempPath);
                var reopenedPaths = reopened.Entries.Select(FullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);

                Assert.IsTrue(reopenedPaths.Contains(renamedPath));
                Assert.IsFalse(reopenedPaths.Contains(oldRenamePath));
                Assert.IsFalse(reopenedPaths.Contains(deletedPath));
                Assert.IsTrue(reopenedPaths.Contains(addedPath));

                var reopenedScript = reopened.Entries.First(e => FullPath(e).Equals(scriptPath, StringComparison.OrdinalIgnoreCase));
                var reopenedScriptRaw = reopened.GetFileRawData(reopenedScript);
                Assert.AreEqual(newIntValue, BitConverter.ToInt32(reopenedScriptRaw, intOffset + 1));
                Assert.IsTrue(ContainsToken(reopenedScriptRaw, 6, addedMagic));
                Assert.AreEqual(addedString, reopened.StringPool.Resolve(addedMagic));

                var reopenedLua = reopened.Entries.First(e => FullPath(e).Equals(luaFile.FullPath, StringComparison.OrdinalIgnoreCase));
                Assert.AreEqual(luaText, Encoding.Unicode.GetString(reopened.GetFileRawData(reopenedLua)));

                var reopenedAdded = reopened.Entries.First(e => FullPath(e).Equals(addedPath, StringComparison.OrdinalIgnoreCase));
                Assert.AreEqual(addedLuaText, Encoding.Unicode.GetString(reopened.GetFileRawData(reopenedAdded)));
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        [TestMethod]
        public void 新版脚本Token5和7_能识别为命令符号并保持回写类型()
        {
            var archive = NewNkpiArchive.Open(FindSample("Script_new.pvf"));
            NewNkpiFileEntry? targetEntry = null;
            byte[]? targetRaw = null;
            var commandMagic = 0;
            var separatorMagic = 0;

            foreach (var entry in archive.Entries.Where(e => e.DataType == 1))
            {
                var raw = archive.GetFileRawData(entry);
                if (TryFindResolvedToken(raw, 5, "(RIGHT)", archive.StringPool, out commandMagic)
                    && TryFindResolvedToken(raw, 7, ",", archive.StringPool, out separatorMagic))
                {
                    targetEntry = entry;
                    targetRaw = raw;
                    break;
                }
            }

            Assert.IsNotNull(targetEntry, "未找到同时包含新版 token 5=(RIGHT) 和 token 7=, 的脚本");
            Assert.IsNotNull(targetRaw);

            var legacyBytes = NewNkpiScriptCodec.DecodeToLegacyScript(targetRaw!, archive.StringPool);
            Assert.IsTrue(ContainsToken(legacyBytes, 6, archive.StringPool.GetOldIdByMagic(commandMagic), 2), "新版 token 5 未映射为旧业务 Command(type 6)");
            Assert.IsTrue(ContainsToken(legacyBytes, 8, archive.StringPool.GetOldIdByMagic(separatorMagic), 2), "新版 token 7 未映射为旧业务 CommandSeparator(type 8)");

            var text = NewNkpiScriptCodec.DecompileNewScript(targetRaw!, archive.StringPool);
            StringAssert.Contains(text, "(RIGHT)");
            StringAssert.Contains(text, ",");
            Assert.IsFalse(text.Contains("{3=", StringComparison.Ordinal), "新版 token 5/7 不应再显示为未知 {3=...}");

            var compiledRaw = NewNkpiScriptCodec.CompileToNewScript(text, archive.StringPool);
            Assert.IsTrue(ContainsToken(compiledRaw, 5, commandMagic), "文本回写后未保留新版 token 5");
            Assert.IsTrue(ContainsToken(compiledRaw, 7, separatorMagic), "文本回写后未保留新版 token 7");
        }

        [TestMethod]
        public void 新版Pvf查看Equ_默认使用格式化反编译()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var archive = NewNkpiArchive.Open(FindSample("Script_new.pvf"));
            var group = CreateNewNkpiGroup(archive);

            foreach (var entry in archive.Entries.Where(e =>
                e.DataType == 1 && FullPath(e).EndsWith(".equ", StringComparison.OrdinalIgnoreCase)).Take(200))
            {
                var rawData = archive.GetFileRawData(entry);
                var file = CreateNewNkpiScriptFile(archive, entry, rawData);

                var formattedText = group.GetFileText(file, useCompatibleDecompiler: false);
                var rawText = NewNkpiScriptCodec.DecompileNewScript(rawData, archive.StringPool);
                if (string.IsNullOrWhiteSpace(formattedText) || formattedText == rawText)
                    continue;

                StringAssert.StartsWith(formattedText, "#PVF_File");
                Assert.AreEqual(NewNkpiScriptCodec.DecompileLegacyView(group, file, false), formattedText);
                Assert.IsFalse(formattedText.Contains("{new:", StringComparison.Ordinal), "默认查看不应显示新版 raw token 标记");
                return;
            }

            Assert.Fail("未找到能体现格式化差异的新版 equ 文件");
        }

        [TestMethod]
        public void 新版Pvf查看Lst_普通列表保持旧版单行格式()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var archive = NewNkpiArchive.Open(FindSample("Script_new.pvf"));
            var group = CreateNewNkpiGroup(archive);
            var entry = archive.Entries.FirstOrDefault(e =>
                e.DataType == 1 && FullPath(e).Equals("equipment/equipment.lst", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(entry, "未找到 equipment/equipment.lst");

            var file = CreateNewNkpiScriptFile(archive, entry!, archive.GetFileRawData(entry!));
            var text = group.GetFileText(file, useCompatibleDecompiler: false);
            StringAssert.StartsWith(text, "#PVF_File");

            var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
                .Where(line => !string.IsNullOrWhiteSpace(line) && line != "#PVF_File")
                .Take(20)
                .ToList();

            Assert.IsTrue(lines.Any(line =>
                line.Contains('\t') && line.Contains("`character/", StringComparison.OrdinalIgnoreCase) && line.Contains(".equ`", StringComparison.OrdinalIgnoreCase)),
                "普通 lst 应显示为一行一个编号和路径");
            Assert.IsFalse(lines.Any(line => int.TryParse(line.Trim(), out _)), "普通 lst 的编号不应单独占一行");
        }

        [TestMethod]
        public void 新版Pvf保存_新增文件后NameHash结构符合客户端查找规则()
        {
            var archive = NewNkpiArchive.Open(FindSample("Script_new.pvf"));
            var files = BuildFiles(archive);
            files.Add(new NewNkpiBuildFile
            {
                FullPath = "root_added.lua",
                OriginalIndex = -1,
                DataType = 3,
                RawData = Encoding.Unicode.GetBytes("-- root\r\nreturn 1\r\n"),
                IsUpdated = true
            });
            files.Add(new NewNkpiBuildFile
            {
                FullPath = "__codex_test__/中文文件.equ",
                OriginalIndex = -1,
                DataType = 1,
                RawData = NewNkpiScriptCodec.CompileToNewScript("#PVF_File\r\n[name]\r\n`中文名称`\r\n", archive.StringPool),
                IsUpdated = true
            });

            var tempPath = Path.Combine(Path.GetTempPath(), "PvfCodeTest_" + Guid.NewGuid().ToString("N") + ".pvf");
            try
            {
                archive.SaveWithTemplate(tempPath, files, archive.StringPool, archive.Header.Guid, null);
                var saved = ReadSavedStructure(tempPath);
                var rootEntry = saved.Entries.First(e => FullPath(e).Equals("root_added.lua", StringComparison.OrdinalIgnoreCase));
                var chineseEntry = saved.Entries.First(e => FullPath(e).Equals("__codex_test__/中文文件.equ", StringComparison.OrdinalIgnoreCase));

                Assert.AreEqual(-1, rootEntry.PathOffset, "根目录新增文件应写 PathOffset=-1");
                Assert.AreEqual(3, rootEntry.DataType);
                Assert.AreEqual(1, chineseEntry.DataType);
                Assert.IsTrue((chineseEntry.NameOffset & 1) == 1, "中文文件名应写入 stringW");
                AssertHashLookupValid(saved.HashLookupOffsets, saved.StringPool);
                Assert.IsTrue(saved.HashLookupOffsets.Contains(chineseEntry.NameOffset));
                Assert.IsFalse(saved.HashLookupOffsets.Contains(-1));
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        [TestMethod]
        public async Task 新版Pvf导入新增文件_按扩展名推断DataType并拒绝无效脚本()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var group = new PvfGroup();
            Assert.IsTrue(await group.OpenPvfPack(FindSample("Script_new.pvf"), null));

            Assert.IsTrue(group.ImportNewFile("__codex_test__/added.equ", Utf8Stream("#PVF_File\r\n[name]\r\n`导入装备`\r\n"), true, false, false));
            Assert.IsTrue(group.ImportNewFile("__codex_test__/added.lua", Utf8Stream("-- lua\r\nreturn 1\r\n"), true, false, false));
            Assert.IsTrue(group.ImportNewFile("__codex_test__/added.ctp", BytesStream(new byte[] { 1, 2, 3, 4 }), true, false, false));
            Assert.IsFalse(group.ImportNewFile("__codex_test__/bad.equ", Utf8Stream("普通文本"), true, false, false));

            var tempPath = Path.Combine(Path.GetTempPath(), "PvfCodeTest_" + Guid.NewGuid().ToString("N") + ".pvf");
            try
            {
                var result = await group.SavePvfPack(tempPath, false, null);
                Assert.IsFalse(result.IsError, result.Msg);
                var reopened = NewNkpiArchive.Open(tempPath);

                Assert.AreEqual(1, reopened.Entries.First(e => FullPath(e).Equals("__codex_test__/added.equ", StringComparison.OrdinalIgnoreCase)).DataType);
                Assert.AreEqual(3, reopened.Entries.First(e => FullPath(e).Equals("__codex_test__/added.lua", StringComparison.OrdinalIgnoreCase)).DataType);
                Assert.AreEqual(4, reopened.Entries.First(e => FullPath(e).Equals("__codex_test__/added.ctp", StringComparison.OrdinalIgnoreCase)).DataType);
                Assert.IsFalse(reopened.Entries.Any(e => FullPath(e).Equals("__codex_test__/bad.equ", StringComparison.OrdinalIgnoreCase)));
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        [TestMethod]
        public async Task 新版Pvf新建文件注册Lst_新增路径字符串可立即显示并回写()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var sample = FindSample("Script_new.pvf");
            var archive = NewNkpiArchive.Open(sample);
            var lstEntry = archive.Entries.First(e => FullPath(e).Equals("equipment/equipment.lst", StringComparison.OrdinalIgnoreCase));
            var group = CreateNewNkpiGroupWithArchive(archive, sample);
            var lstFile = CreateNewNkpiScriptFile(archive, lstEntry, archive.GetFileRawData(lstEntry));
            group.FileList.Add(lstFile.FileName, lstFile);
            group.Init();

            var newPath = "equipment/character/common/amulet/__codex_reg_lst.equ";
            Assert.IsFalse(group.FileAny(newPath), "测试文件已存在");

            var file = new PvfFile
            {
                FileName = newPath,
                ContainerFormat = PvfContainerFormat.NewNkpi,
                NewPvfDataType = 1
            };
            group.FileList.Add(file.FileName, file);

            var result = group.RegLst(newPath);
            Assert.IsFalse(result.IsError, result.Msg);

            var lstText = group.GetFileText("equipment/equipment.lst");
            StringAssert.Contains(lstText, "character/common/amulet/__codex_reg_lst.equ");
            Assert.IsFalse(lstText.Contains("错误的字符串引用", StringComparison.Ordinal), "注册进 lst 后不应显示错误的字符串引用");

            var tempPath = Path.Combine(Path.GetTempPath(), "PvfCodeTest_" + Guid.NewGuid().ToString("N") + ".pvf");
            try
            {
                var saveResult = await group.SavePvfPack(tempPath, false, null);
                Assert.IsFalse(saveResult.IsError, saveResult.Msg);

                var reopened = NewNkpiArchive.Open(tempPath);
                var entry = reopened.Entries.First(e => FullPath(e).Equals("equipment/equipment.lst", StringComparison.OrdinalIgnoreCase));
                var reopenedText = NewNkpiScriptCodec.DecompileNewScript(reopened.GetFileRawData(entry), reopened.StringPool);
                StringAssert.Contains(reopenedText, "character/common/amulet/__codex_reg_lst.equ");
                Assert.IsFalse(reopenedText.Contains("错误的字符串引用", StringComparison.Ordinal));
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        private static void AssertScriptEntryReadable(NewNkpiArchive archive, params string[] extensions)
        {
            var entry = archive.Entries.FirstOrDefault(e =>
                e.DataType == 1 && extensions.Any(ext => FullPath(e).EndsWith(ext, StringComparison.OrdinalIgnoreCase)));
            Assert.IsNotNull(entry, "未找到脚本文件：" + string.Join("/", extensions));

            var legacyBytes = NewNkpiScriptCodec.DecodeToLegacyScript(archive.GetFileRawData(entry!), archive.StringPool);
            Assert.IsTrue(legacyBytes.Length > 2);
            Assert.AreEqual(0xB0, legacyBytes[0]);
            Assert.AreEqual(0xD0, legacyBytes[1]);
        }

        private static List<NewNkpiBuildFile> BuildFiles(NewNkpiArchive archive)
        {
            return archive.Entries.Select(e => new NewNkpiBuildFile
            {
                FullPath = FullPath(e),
                OriginalIndex = e.OriginalIndex,
                DataType = e.DataType,
                RawData = archive.GetFileRawData(e),
                IsUpdated = false
            }).ToList();
        }

        private static PvfGroup CreateNewNkpiGroup(NewNkpiArchive archive)
        {
            var group = new PvfGroup();
            group.ContainerFormat = PvfContainerFormat.NewNkpi;
            archive.StringPool.InitStringtable(group.Strtable);
            return group;
        }

        private static PvfGroup CreateNewNkpiGroupWithArchive(NewNkpiArchive archive, string filePath)
        {
            var group = CreateNewNkpiGroup(archive);
            group.PvfPackFilePath = filePath;
            group.Guid = archive.Header.Guid;
            group.FileList = new Dictionary<string, PvfFile>(StringComparer.OrdinalIgnoreCase);
            var field = typeof(PvfGroup).GetField("_newNkpiArchive", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert.IsNotNull(field, "未找到新版 PVF 模板字段");
            field!.SetValue(group, archive);
            return group;
        }

        private static PvfFile CreateNewNkpiScriptFile(NewNkpiArchive archive, NewNkpiFileEntry entry, byte[] rawData)
        {
            var legacyData = NewNkpiScriptCodec.DecodeToLegacyScript(rawData, archive.StringPool);
            var file = new PvfFile(FullPath(entry))
            {
                ContainerFormat = PvfContainerFormat.NewNkpi,
                NewPvfDataType = 1,
                NewPvfOriginalIndex = entry.OriginalIndex
            };
            file.InitPlainFile(legacyData, legacyData.Length, false);
            file.NewPvfRawData = rawData;
            return file;
        }

        private static string FullPath(NewNkpiFileEntry entry)
        {
            return NewNkpiArchive.CombinePath(entry.Path, entry.Name);
        }

        private static int FindTokenOffset(byte[] data, byte tokenType)
        {
            for (var i = 0; i + 4 < data.Length; i += 5)
            {
                if (data[i] == tokenType)
                    return i;
            }

            return -1;
        }

        private static bool ContainsToken(byte[] data, byte tokenType, int value, int startOffset = 0)
        {
            for (var i = startOffset; i + 4 < data.Length; i += 5)
            {
                if (data[i] == tokenType && BitConverter.ToInt32(data, i + 1) == value)
                    return true;
            }

            return false;
        }

        private static bool TryFindResolvedToken(byte[] data, byte tokenType, string text, NewNkpiStringPool stringPool, out int value)
        {
            for (var i = 0; i + 4 < data.Length; i += 5)
            {
                if (data[i] != tokenType)
                    continue;

                value = BitConverter.ToInt32(data, i + 1);
                if (stringPool.Resolve(value) == text)
                    return true;
            }

            value = 0;
            return false;
        }

        private static byte[] AppendToken(byte[] data, byte tokenType, int value)
        {
            var result = new byte[data.Length + 5];
            Buffer.BlockCopy(data, 0, result, 0, data.Length);
            result[data.Length] = tokenType;
            WriteInt32(result, data.Length + 1, value);
            return result;
        }

        private static void WriteInt32(byte[] data, int offset, int value)
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, data, offset, 4);
        }

        private static SavedNkpiStructure ReadSavedStructure(string path)
        {
            var bytes = File.ReadAllBytes(path);
            var headerBytes = bytes.Take(0x30).ToArray();
            NewNkpiDecryptor.ApplyHeaderGuard(headerBytes);
            NewNkpiDecryptor.Decrypt("HeaD", headerBytes);
            var fileCount = BitConverter.ToInt32(headerBytes, 24);
            var hashSize = BitConverter.ToInt32(headerBytes, 40);
            var nameSize = BitConverter.ToInt32(headerBytes, 44);
            var tableOffset = 0x30;
            var hashOffset = tableOffset + fileCount * 0x18;
            var nameOffset = hashOffset + hashSize;

            var nameBytes = bytes.Skip(nameOffset).Take(nameSize).ToArray();
            ValidateNameBytes(nameBytes);
            var stringPool = new NewNkpiStringPool(nameBytes);

            var entries = new List<NewNkpiFileEntry>();
            for (var i = 0; i < fileCount; i++)
            {
                var offset = tableOffset + i * 0x18;
                var entry = new NewNkpiFileEntry
                {
                    NameOffset = BitConverter.ToInt32(bytes, offset),
                    PathOffset = BitConverter.ToInt32(bytes, offset + 4),
                    ChunkIndex = BitConverter.ToInt32(bytes, offset + 8),
                    DataOffset = BitConverter.ToInt32(bytes, offset + 12),
                    DataSize = BitConverter.ToInt32(bytes, offset + 16),
                    DataType = BitConverter.ToInt32(bytes, offset + 20)
                };
                entry.Name = stringPool.Resolve(entry.NameOffset);
                entry.Path = stringPool.Resolve(entry.PathOffset);
                entries.Add(entry);
            }

            var hashBytes = bytes.Skip(hashOffset).Take(hashSize).ToArray();
            NewNkpiDecryptor.Decrypt("HASH", hashBytes);
            var firstCount = BitConverter.ToInt32(hashBytes, 0);
            Assert.AreEqual(fileCount, firstCount, "HASH 第一段数量必须等于文件数");
            var lookupCountOffset = 4 + firstCount * 8;
            var lookupCount = BitConverter.ToInt32(hashBytes, lookupCountOffset);
            var lookupOffsets = new List<int>(lookupCount);
            for (var i = 0; i < lookupCount; i++)
                lookupOffsets.Add(BitConverter.ToInt32(hashBytes, lookupCountOffset + 4 + i * 4));

            return new SavedNkpiStructure(entries, lookupOffsets, stringPool);
        }

        private static void ValidateNameBytes(byte[] nameBytes)
        {
            var index = 0;
            var firstA = ReadStringSegmentHeader(nameBytes, ref index, 0xAA74472E);
            var secondA = ReadStringSegmentHeader(nameBytes, ref index, 0xAA74472E);
            Assert.AreEqual(firstA.encryptedSize, secondA.encryptedSize, "stringA 两份压缩长度头必须一致");
            Assert.AreEqual(firstA.decompressedSize, secondA.decompressedSize, "stringA 两份解压长度头必须一致");
            ValidateStringSegmentData(nameBytes, ref index, "sTrA", firstA.encryptedSize, firstA.decompressedSize);

            var stringW = ReadStringSegmentHeader(nameBytes, ref index, 0x9A82F037);
            ValidateStringSegmentData(nameBytes, ref index, "sTrW", stringW.encryptedSize, stringW.decompressedSize);
            Assert.AreEqual(nameBytes.Length, index, "NAME 段长度字段应覆盖完整数据");
        }

        private static (int encryptedSize, int decompressedSize) ReadStringSegmentHeader(byte[] nameBytes, ref int index, uint xorConst)
        {
            Assert.IsTrue(index + 8 <= nameBytes.Length, "NAME 字符串段头长度不足");
            var encryptedSize = unchecked((int)((uint)BitConverter.ToInt32(nameBytes, index) ^ xorConst));
            var decompressedSize = BitConverter.ToInt32(nameBytes, index + 4) ^ encryptedSize;
            index += 8;
            return (encryptedSize, decompressedSize);
        }

        private static void ValidateStringSegmentData(byte[] nameBytes, ref int index, string key, int encryptedSize, int decompressedSize)
        {
            Assert.IsTrue(encryptedSize > 0 && index + encryptedSize <= nameBytes.Length, "NAME 字符串段压缩长度异常");
            var encrypted = nameBytes.Skip(index).Take(encryptedSize).ToArray();
            index += encryptedSize;
            NewNkpiDecryptor.Decrypt2(key, encrypted);
            Assert.AreEqual(decompressedSize, NewNkpiDecryptor.ZlibDecompress(encrypted).Length, "NAME 字符串段解压长度字段不匹配");
        }

        private static void AssertHashLookupValid(List<int> offsets, NewNkpiStringPool stringPool)
        {
            Assert.IsTrue(offsets.Count > 0, "HASH 第二段不能为空");
            for (var i = 0; i < offsets.Count; i++)
            {
                Assert.IsTrue(offsets[i] >= 0, "HASH 第二段不能包含负 offset");
                if (i > 0)
                {
                    var previous = stringPool.Resolve(offsets[i - 1]);
                    var current = stringPool.Resolve(offsets[i]);
                    Assert.IsTrue(string.Compare(previous, current, StringComparison.Ordinal) <= 0, "HASH 第二段必须按字符串排序");
                }
            }
        }

        private static MemoryStream Utf8Stream(string text)
        {
            return BytesStream(Encoding.UTF8.GetBytes(text));
        }

        private static MemoryStream BytesStream(byte[] bytes)
        {
            return new MemoryStream(bytes, writable: false);
        }

        private sealed record SavedNkpiStructure(List<NewNkpiFileEntry> Entries, List<int> HashLookupOffsets, NewNkpiStringPool StringPool);

        private static string LeafName(string path)
        {
            var normalized = NewNkpiArchive.NormalizePath(path);
            var index = normalized.LastIndexOf('/');
            return index < 0 ? normalized : normalized.Substring(index + 1);
        }

        private static string FindSample(string fileName)
        {
            var candidates = GetSampleCandidates(fileName);
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                foreach (var candidate in candidates)
                {
                    var sample = Path.Combine(dir.FullName, candidate);
                    if (File.Exists(sample))
                        return sample;
                }

                dir = dir.Parent;
            }

            Assert.Inconclusive("找不到测试样本：" + fileName);
            return string.Empty;
        }

        private static string[] GetSampleCandidates(string fileName)
        {
            return fileName.Equals("Script_new.pvf", StringComparison.OrdinalIgnoreCase)
                ? new[] { "Script_new.pvf", "Script_new原版.pvf", "Script.pvf" }
                : new[] { fileName };
        }
    }
}
