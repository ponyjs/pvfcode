using System.Text;

namespace PvfCode.Services.PvfNkpi
{
    internal sealed class NewNkpiArchive
    {
        private const uint MagicSignature = 0x69706B6E;
        private readonly byte[] _allBytes;
        private readonly int _bodyOffset;
        private readonly int _bodyLength;
        private readonly List<NewNkpiGroupEntry> _groups = new();
        private readonly Dictionary<int, byte[]> _chunkCache = new();

        private NewNkpiArchive(byte[] allBytes, NewNkpiHeader header, NewNkpiStringPool stringPool, int bodyOffset, int bodyLength)
        {
            _allBytes = allBytes;
            Header = header;
            StringPool = stringPool;
            _bodyOffset = bodyOffset;
            _bodyLength = bodyLength;
        }

        public NewNkpiHeader Header { get; }
        public NewNkpiStringPool StringPool { get; }
        public List<NewNkpiFileEntry> Entries { get; } = new();

        public static bool IsNewNkpi(string filePath)
        {
            if (!File.Exists(filePath)) return false;
            using var stream = File.OpenRead(filePath);
            if (stream.Length < 0x30) return false;
            var headerBytes = new byte[0x30];
            var read = stream.Read(headerBytes, 0, headerBytes.Length);
            if (read != headerBytes.Length) return false;
            NewNkpiDecryptor.ApplyHeaderGuard(headerBytes);
            NewNkpiDecryptor.Decrypt("HeaD", headerBytes);
            return BitConverter.ToUInt32(headerBytes, 0) == MagicSignature;
        }

        public static NewNkpiArchive Open(string filePath)
        {
            var allBytes = File.ReadAllBytes(filePath);
            if (allBytes.Length < 0x30)
                throw new InvalidDataException("新版 PVF 文件头长度不足");

            var headerBytes = Slice(allBytes, 0, 0x30);
            NewNkpiDecryptor.ApplyHeaderGuard(headerBytes);
            NewNkpiDecryptor.Decrypt("HeaD", headerBytes);
            var header = ReadHeader(headerBytes);
            if (header.Signature != MagicSignature)
                throw new InvalidDataException("不是新版 nkpi PVF 文件");

            var tableOffset = 0x30;
            var tableSize = header.FileCount * 0x18;
            var hashOffset = tableOffset + tableSize;
            var nameOffset = hashOffset + header.HashTableSize;
            var grpiOffset = nameOffset + header.NameTableSize;
            var grpiSize = header.GroupCount * 8;
            var bodyOffset = grpiOffset + grpiSize;
            if (bodyOffset > allBytes.Length)
                throw new InvalidDataException("新版 PVF 索引区长度异常");

            var nameBytes = Slice(allBytes, nameOffset, header.NameTableSize);
            var archive = new NewNkpiArchive(allBytes, header, new NewNkpiStringPool(nameBytes), bodyOffset, header.BodySize);
            archive.ParseFileTable(tableOffset, header.FileCount);
            archive.ParseGroupTable(grpiOffset, grpiSize, header.GroupCount);
            return archive;
        }

        public byte[] GetFileRawData(NewNkpiFileEntry entry)
        {
            if (entry.DataSize <= 0)
                return Array.Empty<byte>();

            var chunk = GetChunkData(entry.ChunkIndex);
            if (entry.DataOffset < 0 || entry.DataOffset + entry.DataSize > chunk.Length)
                return Array.Empty<byte>();

            return Slice(chunk, entry.DataOffset, entry.DataSize);
        }

        public static void Save(string outputPath, IEnumerable<NewNkpiBuildFile> files, NewNkpiStringPool stringPool, byte[] guid, IProgress<double>? progress)
        {
            var orderedFiles = files
                .OrderBy(f => f.OriginalIndex < 0 ? int.MaxValue : f.OriginalIndex)
                .ThenBy(f => f.OriginalIndex < 0 ? f.FullPath : string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var tableEntries = new List<NewNkpiFileEntry>(orderedFiles.Count);
            var chunks = BuildChunks(orderedFiles, tableEntries, progress);
            var bodyBytes = BuildBody(chunks, out var groups, progress);
            var hashBytes = BuildHashBytes(tableEntries, stringPool);
            var nameBytes = stringPool.ToNameBytes();
            var tableBytes = BuildTableBytes(tableEntries);
            var grpiBytes = BuildGroupBytes(groups);

            NewNkpiDecryptor.Decrypt("HASH", hashBytes);
            NewNkpiDecryptor.Decrypt("GRPI", grpiBytes);

            var header = new NewNkpiHeader
            {
                Signature = MagicSignature,
                Guid = NormalizeGuid(guid),
                FileCount = tableEntries.Count,
                Padding = 0,
                BodySize = bodyBytes.Length,
                GroupCount = groups.Count,
                HashTableSize = hashBytes.Length,
                NameTableSize = nameBytes.Length
            };
            var headerBytes = BuildHeaderBytes(header);
            NewNkpiDecryptor.Decrypt("HeaD", headerBytes);
            NewNkpiDecryptor.ApplyHeaderGuard(headerBytes);

            var dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            using var stream = File.Create(outputPath);
            stream.Write(headerBytes, 0, headerBytes.Length);
            stream.Write(tableBytes, 0, tableBytes.Length);
            stream.Write(hashBytes, 0, hashBytes.Length);
            stream.Write(nameBytes, 0, nameBytes.Length);
            stream.Write(grpiBytes, 0, grpiBytes.Length);
            stream.Write(bodyBytes, 0, bodyBytes.Length);
            progress?.Report(100);
        }

        private static List<byte[]> BuildChunks(List<NewNkpiBuildFile> files, List<NewNkpiFileEntry> tableEntries, IProgress<double>? progress)
        {
            const int targetChunkSize = 64 * 1024;
            var chunks = new List<byte[]>();
            using var current = new MemoryStream(targetChunkSize);
            var currentChunkIndex = 0;

            for (var i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var raw = file.RawData ?? Array.Empty<byte>();
                if (current.Length > 0 && current.Length + raw.Length > targetChunkSize)
                {
                    chunks.Add(current.ToArray());
                    current.SetLength(0);
                    currentChunkIndex++;
                }

                var split = SplitPath(file.FullPath);
                var entry = new NewNkpiFileEntry
                {
                    Name = split.name,
                    Path = split.path,
                    NameOffset = 0,
                    PathOffset = 0,
                    ChunkIndex = currentChunkIndex,
                    DataOffset = (int)current.Position,
                    DataSize = raw.Length,
                    DataType = file.DataType,
                    OriginalIndex = file.OriginalIndex
                };
                if (raw.Length > 0)
                    current.Write(raw, 0, raw.Length);
                tableEntries.Add(entry);

                if (i % 2048 == 0)
                    progress?.Report(Math.Min(70, i * 70.0 / Math.Max(1, files.Count)));
            }

            if (current.Length > 0 || chunks.Count == 0)
                chunks.Add(current.ToArray());
            return chunks;
        }

        private static byte[] BuildBody(List<byte[]> chunks, out List<NewNkpiGroupEntry> groups, IProgress<double>? progress)
        {
            groups = new List<NewNkpiGroupEntry>(chunks.Count);
            using var body = new MemoryStream();
            var cumulative = 0;
            for (var i = 0; i < chunks.Count; i++)
            {
                var compressed = NewNkpiDecryptor.ZlibCompress(chunks[i]);
                NewNkpiDecryptor.Decrypt("BodY", compressed);
                body.Write(compressed, 0, compressed.Length);
                cumulative += compressed.Length;
                groups.Add(new NewNkpiGroupEntry(cumulative, chunks[i].Length));
                if (i % 128 == 0)
                    progress?.Report(70 + i * 20.0 / Math.Max(1, chunks.Count));
            }
            return body.ToArray();
        }

        private static byte[] BuildTableBytes(List<NewNkpiFileEntry> entries)
        {
            var result = new byte[entries.Count * 0x18];
            for (var i = 0; i < entries.Count; i++)
            {
                var offset = i * 0x18;
                WriteInt32(result, offset, entries[i].NameOffset);
                WriteInt32(result, offset + 4, entries[i].PathOffset);
                WriteInt32(result, offset + 8, entries[i].ChunkIndex);
                WriteInt32(result, offset + 12, entries[i].DataOffset);
                WriteInt32(result, offset + 16, entries[i].DataSize);
                WriteInt32(result, offset + 20, entries[i].DataType);
            }
            return result;
        }

        private static byte[] BuildHashBytes(List<NewNkpiFileEntry> entries, NewNkpiStringPool stringPool)
        {
            foreach (var entry in entries)
            {
                entry.NameOffset = stringPool.GetOrAddMagic(entry.Name);
                entry.PathOffset = stringPool.GetOrAddMagic(entry.Path);
            }

            var uniqueOffsets = new HashSet<int>();
            foreach (var entry in entries)
            {
                uniqueOffsets.Add(entry.NameOffset);
                uniqueOffsets.Add(entry.PathOffset);
            }

            var sortedOffsets = uniqueOffsets.ToList();
            sortedOffsets.Sort((a, b) => string.Compare(stringPool.Resolve(a), stringPool.Resolve(b), StringComparison.Ordinal));

            using var stream = new MemoryStream();
            stream.Write(BitConverter.GetBytes(entries.Count), 0, 4);
            foreach (var entry in entries)
            {
                stream.Write(BitConverter.GetBytes(entry.NameOffset), 0, 4);
                stream.Write(BitConverter.GetBytes(entry.PathOffset), 0, 4);
            }
            stream.Write(BitConverter.GetBytes(sortedOffsets.Count), 0, 4);
            foreach (var offset in sortedOffsets)
                stream.Write(BitConverter.GetBytes(offset), 0, 4);
            return stream.ToArray();
        }

        private static byte[] BuildGroupBytes(List<NewNkpiGroupEntry> groups)
        {
            var result = new byte[groups.Count * 8];
            for (var i = 0; i < groups.Count; i++)
            {
                WriteInt32(result, i * 8, groups[i].CompressedSize);
                WriteInt32(result, i * 8 + 4, groups[i].OriginalSize);
            }
            return result;
        }

        private static byte[] BuildHeaderBytes(NewNkpiHeader header)
        {
            var result = new byte[0x30];
            WriteUInt32(result, 0, header.Signature);
            Buffer.BlockCopy(NormalizeGuid(header.Guid), 0, result, 4, 20);
            WriteInt32(result, 24, header.FileCount);
            WriteInt32(result, 28, header.Padding);
            WriteInt32(result, 32, header.BodySize);
            WriteInt32(result, 36, header.GroupCount);
            WriteInt32(result, 40, header.HashTableSize);
            WriteInt32(result, 44, header.NameTableSize);
            return result;
        }

        private static NewNkpiHeader ReadHeader(byte[] headerBytes)
        {
            var guid = new byte[20];
            Buffer.BlockCopy(headerBytes, 4, guid, 0, 20);
            return new NewNkpiHeader
            {
                Signature = BitConverter.ToUInt32(headerBytes, 0),
                Guid = guid,
                FileCount = BitConverter.ToInt32(headerBytes, 24),
                Padding = BitConverter.ToInt32(headerBytes, 28),
                BodySize = BitConverter.ToInt32(headerBytes, 32),
                GroupCount = BitConverter.ToInt32(headerBytes, 36),
                HashTableSize = BitConverter.ToInt32(headerBytes, 40),
                NameTableSize = BitConverter.ToInt32(headerBytes, 44)
            };
        }

        private void ParseFileTable(int tableOffset, int fileCount)
        {
            for (var i = 0; i < fileCount; i++)
            {
                var offset = tableOffset + i * 0x18;
                var entry = new NewNkpiFileEntry
                {
                    NameOffset = BitConverter.ToInt32(_allBytes, offset),
                    PathOffset = BitConverter.ToInt32(_allBytes, offset + 4),
                    ChunkIndex = BitConverter.ToInt32(_allBytes, offset + 8),
                    DataOffset = BitConverter.ToInt32(_allBytes, offset + 12),
                    DataSize = BitConverter.ToInt32(_allBytes, offset + 16),
                    DataType = BitConverter.ToInt32(_allBytes, offset + 20),
                    OriginalIndex = i
                };
                entry.Name = StringPool.Resolve(entry.NameOffset);
                entry.Path = StringPool.Resolve(entry.PathOffset);
                Entries.Add(entry);
            }
        }

        private void ParseGroupTable(int grpiOffset, int grpiSize, int groupCount)
        {
            var grpiBytes = Slice(_allBytes, grpiOffset, grpiSize);
            NewNkpiDecryptor.Decrypt("GRPI", grpiBytes);
            for (var i = 0; i < groupCount; i++)
                _groups.Add(new NewNkpiGroupEntry(BitConverter.ToInt32(grpiBytes, i * 8), BitConverter.ToInt32(grpiBytes, i * 8 + 4)));
        }

        private byte[] GetChunkData(int chunkIndex)
        {
            if (_chunkCache.TryGetValue(chunkIndex, out var chunk))
                return chunk;
            if (chunkIndex < 0 || chunkIndex >= _groups.Count)
                return Array.Empty<byte>();

            var previousCompressedSize = chunkIndex > 0 ? _groups[chunkIndex - 1].CompressedSize : 0;
            var currentCompressedSize = _groups[chunkIndex].CompressedSize;
            var size = currentCompressedSize - previousCompressedSize;
            if (size <= 0 || previousCompressedSize + size > _bodyLength)
                return Array.Empty<byte>();

            var encrypted = Slice(_allBytes, _bodyOffset + previousCompressedSize, size);
            NewNkpiDecryptor.Decrypt("BodY", encrypted);
            chunk = NewNkpiDecryptor.ZlibDecompress(encrypted);
            _chunkCache[chunkIndex] = chunk;
            return chunk;
        }

        private static (string path, string name) SplitPath(string fullPath)
        {
            var normalized = NormalizePath(fullPath);
            var index = normalized.LastIndexOf('/');
            return index < 0
                ? (string.Empty, normalized)
                : (normalized.Substring(0, index), normalized.Substring(index + 1));
        }

        public static string NormalizePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;
            var normalized = path.Replace('\\', '/').Trim();
            while (normalized.StartsWith("./", StringComparison.Ordinal) || normalized.StartsWith("/", StringComparison.Ordinal))
                normalized = normalized.StartsWith("./", StringComparison.Ordinal) ? normalized.Substring(2) : normalized.Substring(1);
            return normalized.TrimEnd('/').ToLowerInvariant();
        }

        public static string CombinePath(string path, string name)
        {
            if (string.IsNullOrWhiteSpace(path))
                return NormalizePath(name);
            if (string.IsNullOrWhiteSpace(name))
                return NormalizePath(path);
            return NormalizePath(path + "/" + name);
        }

        private static byte[] NormalizeGuid(byte[] guid)
        {
            var result = new byte[20];
            if (guid != null)
                Buffer.BlockCopy(guid, 0, result, 0, Math.Min(result.Length, guid.Length));
            return result;
        }

        private static byte[] Slice(byte[] source, int offset, int length)
        {
            var result = new byte[length];
            Buffer.BlockCopy(source, offset, result, 0, length);
            return result;
        }

        private static void WriteInt32(byte[] buffer, int offset, int value)
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, buffer, offset, 4);
        }

        private static void WriteUInt32(byte[] buffer, int offset, uint value)
        {
            Buffer.BlockCopy(BitConverter.GetBytes(value), 0, buffer, offset, 4);
        }
    }
}
