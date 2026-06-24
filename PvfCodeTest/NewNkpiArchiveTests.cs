using System.Text;
using PvfCode;
using PvfCode.Models.Pvf.Enums;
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

        private static string LeafName(string path)
        {
            var normalized = NewNkpiArchive.NormalizePath(path);
            var index = normalized.LastIndexOf('/');
            return index < 0 ? normalized : normalized.Substring(index + 1);
        }

        private static string FindSample(string fileName)
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var sample = Path.Combine(dir.FullName, fileName);
                if (File.Exists(sample))
                    return sample;

                dir = dir.Parent;
            }

            Assert.Inconclusive("找不到测试样本：" + fileName);
            return string.Empty;
        }
    }
}
