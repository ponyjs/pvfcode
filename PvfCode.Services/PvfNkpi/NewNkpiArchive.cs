using System.Text;

namespace PvfCode.Services.PvfNkpi
{
    internal sealed class NewNkpiArchive
    {
        private const uint MagicSignature = 0x69706B6E;
        private readonly byte[] _allBytes;
        private readonly int _hashOffset;
        private readonly int _hashLength;
        private readonly int _nameOffset;
        private readonly int _nameLength;
        private readonly int _bodyOffset;
        private readonly int _bodyLength;
        private readonly List<NewNkpiGroupEntry> _groups = new();
        private readonly List<int> _hashLookupOffsets = new();
        private readonly Dictionary<int, byte[]> _chunkCache = new();

        private NewNkpiArchive(
            byte[] allBytes,
            NewNkpiHeader header,
            NewNkpiStringPool stringPool,
            int hashOffset,
            int hashLength,
            int nameOffset,
            int nameLength,
            int bodyOffset,
            int bodyLength)
        {
            _allBytes = allBytes;
            Header = header;
            StringPool = stringPool;
            _hashOffset = hashOffset;
            _hashLength = hashLength;
            _nameOffset = nameOffset;
            _nameLength = nameLength;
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
            var archive = new NewNkpiArchive(
                allBytes,
                header,
                new NewNkpiStringPool(nameBytes),
                hashOffset,
                header.HashTableSize,
                nameOffset,
                header.NameTableSize,
                bodyOffset,
                header.BodySize);
            archive.ParseFileTable(tableOffset, header.FileCount);
            archive.ParseHashLookupOffsets();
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

        public void SaveOriginal(string outputPath, IProgress<double>? progress)
        {
            EnsureDirectory(outputPath);
            progress?.Report(0.01);
            using var stream = File.Create(outputPath);
            const int copyBlockSize = 1024 * 1024;
            for (var offset = 0; offset < _allBytes.Length; offset += copyBlockSize)
            {
                var count = Math.Min(copyBlockSize, _allBytes.Length - offset);
                stream.Write(_allBytes, offset, count);
                progress?.Report(0.05 + (offset + count) * 0.90 / Math.Max(1, _allBytes.Length));
            }
            progress?.Report(1);
        }

        public void SaveWithTemplate(string outputPath, IEnumerable<NewNkpiBuildFile> files, NewNkpiStringPool stringPool, byte[] guid, IProgress<double>? progress)
        {
            progress?.Report(0.01);
            var orderedFiles = OrderBuildFiles(files);
            var tableEntries = new List<NewNkpiFileEntry>(orderedFiles.Count);
            var newFiles = new List<(NewNkpiBuildFile File, NewNkpiFileEntry Entry)>();
            var modifiedRawByOriginalIndex = new Dictionary<int, byte[]>();
            var indexChanged = orderedFiles.Count != Entries.Count;

            foreach (var file in orderedFiles)
            {
                var normalizedPath = NormalizePath(file.FullPath);
                var split = SplitPath(normalizedPath);
                if (file.OriginalIndex >= 0 && file.OriginalIndex < Entries.Count)
                {
                    var original = Entries[file.OriginalIndex];
                    var originalPath = CombinePath(original.Path, original.Name);
                    var pathChanged = !normalizedPath.Equals(originalPath, StringComparison.OrdinalIgnoreCase);
                    var dataTypeChanged = file.DataType != original.DataType;
                    indexChanged |= pathChanged || dataTypeChanged;

                    var entry = new NewNkpiFileEntry
                    {
                        Name = split.name,
                        Path = split.path,
                        NameOffset = pathChanged ? stringPool.GetOrAddMagic(split.name) : original.NameOffset,
                        PathOffset = pathChanged ? GetPathOffset(split.path, stringPool) : original.PathOffset,
                        ChunkIndex = original.ChunkIndex,
                        DataOffset = original.DataOffset,
                        DataSize = original.DataSize,
                        DataType = file.DataType,
                        OriginalIndex = file.OriginalIndex
                    };

                    if (file.IsUpdated && IsRawDataChanged(original, file.RawData))
                        modifiedRawByOriginalIndex[file.OriginalIndex] = file.RawData ?? Array.Empty<byte>();

                    tableEntries.Add(entry);
                    continue;
                }

                indexChanged = true;
                var newEntry = new NewNkpiFileEntry
                {
                    Name = split.name,
                    Path = split.path,
                    NameOffset = stringPool.GetOrAddMagic(split.name),
                    PathOffset = GetPathOffset(split.path, stringPool),
                    ChunkIndex = -1,
                    DataOffset = 0,
                    DataSize = file.RawData?.Length ?? 0,
                    DataType = file.DataType,
                    OriginalIndex = -1
                };
                tableEntries.Add(newEntry);
                newFiles.Add((file, newEntry));
            }

            if (!indexChanged && modifiedRawByOriginalIndex.Count == 0 && !stringPool.IsModified)
            {
                SaveOriginal(outputPath, progress);
                return;
            }

            var newChunks = BuildNewFileChunks(newFiles, _groups.Count, progress);
            var bodyBytes = BuildTemplateBody(tableEntries, modifiedRawByOriginalIndex, newChunks, out var groups, progress);
            var tableBytes = BuildTableBytes(tableEntries);
            var hashBytes = indexChanged
                ? BuildHashBytesFromExistingOffsets(tableEntries, stringPool, _hashLookupOffsets)
                : Slice(_allBytes, _hashOffset, _hashLength);
            var nameBytes = stringPool.IsModified
                ? stringPool.ToNameBytes()
                : Slice(_allBytes, _nameOffset, _nameLength);
            var grpiBytes = BuildGroupBytes(groups);

            if (indexChanged)
                NewNkpiDecryptor.Decrypt("HASH", hashBytes);
            NewNkpiDecryptor.Decrypt("GRPI", grpiBytes);

            var header = new NewNkpiHeader
            {
                Signature = MagicSignature,
                Guid = NormalizeGuid(guid),
                FileCount = tableEntries.Count,
                Padding = Header.Padding,
                BodySize = bodyBytes.Length,
                GroupCount = groups.Count,
                HashTableSize = hashBytes.Length,
                NameTableSize = nameBytes.Length
            };

            var headerBytes = BuildHeaderBytes(header);
            NewNkpiDecryptor.Decrypt("HeaD", headerBytes);
            NewNkpiDecryptor.ApplyHeaderGuard(headerBytes);

            EnsureDirectory(outputPath);
            progress?.Report(0.96);
            using var stream = File.Create(outputPath);
            stream.Write(headerBytes, 0, headerBytes.Length);
            stream.Write(tableBytes, 0, tableBytes.Length);
            stream.Write(hashBytes, 0, hashBytes.Length);
            stream.Write(nameBytes, 0, nameBytes.Length);
            stream.Write(grpiBytes, 0, grpiBytes.Length);
            stream.Write(bodyBytes, 0, bodyBytes.Length);
            progress?.Report(1);
        }

        public static void Save(string outputPath, IEnumerable<NewNkpiBuildFile> files, NewNkpiStringPool stringPool, byte[] guid, IProgress<double>? progress)
        {
            progress?.Report(0.01);
            var orderedFiles = OrderBuildFiles(files);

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

            EnsureDirectory(outputPath);
            progress?.Report(0.96);

            using var stream = File.Create(outputPath);
            stream.Write(headerBytes, 0, headerBytes.Length);
            stream.Write(tableBytes, 0, tableBytes.Length);
            stream.Write(hashBytes, 0, hashBytes.Length);
            stream.Write(nameBytes, 0, nameBytes.Length);
            stream.Write(grpiBytes, 0, grpiBytes.Length);
            stream.Write(bodyBytes, 0, bodyBytes.Length);
            progress?.Report(1);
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
                    progress?.Report(Math.Min(0.70, i * 0.70 / Math.Max(1, files.Count)));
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
                    progress?.Report(0.70 + i * 0.20 / Math.Max(1, chunks.Count));
            }
            return body.ToArray();
        }

        private List<byte[]> BuildNewFileChunks(List<(NewNkpiBuildFile File, NewNkpiFileEntry Entry)> newFiles, int firstChunkIndex, IProgress<double>? progress)
        {
            const int targetChunkSize = 64 * 1024;
            var chunks = new List<byte[]>();
            if (newFiles.Count == 0)
                return chunks;

            using var current = new MemoryStream(targetChunkSize);
            var currentChunkIndex = firstChunkIndex;
            for (var i = 0; i < newFiles.Count; i++)
            {
                var raw = newFiles[i].File.RawData ?? Array.Empty<byte>();
                if (current.Length > 0 && current.Length + raw.Length > targetChunkSize)
                {
                    chunks.Add(current.ToArray());
                    current.SetLength(0);
                    currentChunkIndex++;
                }

                newFiles[i].Entry.ChunkIndex = raw.Length > 0 ? currentChunkIndex : 0;
                newFiles[i].Entry.DataOffset = (int)current.Position;
                newFiles[i].Entry.DataSize = raw.Length;
                if (raw.Length > 0)
                    current.Write(raw, 0, raw.Length);

                if (i % 512 == 0)
                    progress?.Report(0.65 + i * 0.05 / Math.Max(1, newFiles.Count));
            }

            if (current.Length > 0)
                chunks.Add(current.ToArray());
            return chunks;
        }

        private byte[] BuildTemplateBody(
            List<NewNkpiFileEntry> tableEntries,
            Dictionary<int, byte[]> modifiedRawByOriginalIndex,
            List<byte[]> newChunks,
            out List<NewNkpiGroupEntry> groups,
            IProgress<double>? progress)
        {
            var modifiedChunks = new HashSet<int>();
            foreach (var originalIndex in modifiedRawByOriginalIndex.Keys)
            {
                if (originalIndex >= 0 && originalIndex < Entries.Count)
                    modifiedChunks.Add(Entries[originalIndex].ChunkIndex);
            }

            groups = new List<NewNkpiGroupEntry>(_groups.Count + newChunks.Count);
            using var body = new MemoryStream(Math.Max(0, _bodyLength));
            var cumulative = 0;
            for (var chunkIndex = 0; chunkIndex < _groups.Count; chunkIndex++)
            {
                if (!modifiedChunks.Contains(chunkIndex))
                {
                    var rawEncrypted = GetChunkRawEncrypted(chunkIndex);
                    body.Write(rawEncrypted, 0, rawEncrypted.Length);
                    cumulative += rawEncrypted.Length;
                    groups.Add(new NewNkpiGroupEntry(cumulative, _groups[chunkIndex].OriginalSize));
                }
                else
                {
                    var rebuiltChunk = RebuildTemplateChunk(chunkIndex, GetChunkData(chunkIndex), tableEntries, modifiedRawByOriginalIndex);
                    var compressed = NewNkpiDecryptor.ZlibCompress(rebuiltChunk);
                    NewNkpiDecryptor.Decrypt("BodY", compressed);
                    body.Write(compressed, 0, compressed.Length);
                    cumulative += compressed.Length;
                    groups.Add(new NewNkpiGroupEntry(cumulative, rebuiltChunk.Length));
                }

                if (chunkIndex % 128 == 0)
                    progress?.Report(0.70 + chunkIndex * 0.20 / Math.Max(1, _groups.Count + newChunks.Count));
            }

            for (var i = 0; i < newChunks.Count; i++)
            {
                var compressed = NewNkpiDecryptor.ZlibCompress(newChunks[i]);
                NewNkpiDecryptor.Decrypt("BodY", compressed);
                body.Write(compressed, 0, compressed.Length);
                cumulative += compressed.Length;
                groups.Add(new NewNkpiGroupEntry(cumulative, newChunks[i].Length));
                if (i % 128 == 0)
                    progress?.Report(0.90 + i * 0.05 / Math.Max(1, newChunks.Count));
            }

            return body.ToArray();
        }

        private byte[] RebuildTemplateChunk(
            int chunkIndex,
            byte[] originalChunk,
            List<NewNkpiFileEntry> tableEntries,
            Dictionary<int, byte[]> modifiedRawByOriginalIndex)
        {
            var segments = new List<(int OriginalOffset, int OriginalSize, NewNkpiFileEntry Entry, byte[]? NewData)>();
            foreach (var entry in tableEntries)
            {
                if (entry.OriginalIndex < 0 || entry.OriginalIndex >= Entries.Count)
                    continue;

                var original = Entries[entry.OriginalIndex];
                if (original.ChunkIndex != chunkIndex)
                    continue;

                modifiedRawByOriginalIndex.TryGetValue(entry.OriginalIndex, out var newData);
                if (original.DataSize <= 0 && newData == null)
                    continue;

                segments.Add((original.DataOffset, original.DataSize, entry, newData));
            }

            segments.Sort((a, b) => a.OriginalOffset.CompareTo(b.OriginalOffset));

            using var stream = new MemoryStream(originalChunk.Length);
            var sourcePosition = 0;
            foreach (var segment in segments)
            {
                if (segment.OriginalOffset > sourcePosition && originalChunk.Length >= segment.OriginalOffset)
                    stream.Write(originalChunk, sourcePosition, segment.OriginalOffset - sourcePosition);

                segment.Entry.DataOffset = (int)stream.Position;
                if (segment.NewData != null)
                {
                    stream.Write(segment.NewData, 0, segment.NewData.Length);
                    segment.Entry.DataSize = segment.NewData.Length;
                }
                else if (segment.OriginalOffset >= 0 && segment.OriginalOffset + segment.OriginalSize <= originalChunk.Length)
                {
                    stream.Write(originalChunk, segment.OriginalOffset, segment.OriginalSize);
                    segment.Entry.DataSize = segment.OriginalSize;
                }

                sourcePosition = Math.Max(sourcePosition, segment.OriginalOffset + segment.OriginalSize);
            }

            if (sourcePosition < originalChunk.Length)
                stream.Write(originalChunk, sourcePosition, originalChunk.Length - sourcePosition);

            return stream.ToArray();
        }

        private byte[] GetChunkRawEncrypted(int chunkIndex)
        {
            if (chunkIndex < 0 || chunkIndex >= _groups.Count)
                return Array.Empty<byte>();

            var previousCompressedSize = chunkIndex > 0 ? _groups[chunkIndex - 1].CompressedSize : 0;
            var currentCompressedSize = _groups[chunkIndex].CompressedSize;
            var size = currentCompressedSize - previousCompressedSize;
            if (size <= 0 || previousCompressedSize + size > _bodyLength)
                return Array.Empty<byte>();

            return Slice(_allBytes, _bodyOffset + previousCompressedSize, size);
        }

        private bool IsRawDataChanged(NewNkpiFileEntry original, byte[]? newData)
        {
            newData ??= Array.Empty<byte>();
            if (newData.Length != original.DataSize)
                return true;

            var oldData = GetFileRawData(original);
            return !oldData.AsSpan().SequenceEqual(newData);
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
                entry.PathOffset = GetPathOffset(entry.Path, stringPool);
            }

            var uniqueOffsets = new HashSet<int>();
            foreach (var entry in entries)
            {
                AddValidHashOffset(uniqueOffsets, entry.NameOffset);
                AddValidHashOffset(uniqueOffsets, entry.PathOffset);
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

        private static byte[] BuildHashBytesFromExistingOffsets(List<NewNkpiFileEntry> entries, NewNkpiStringPool stringPool, IEnumerable<int> originalLookupOffsets)
        {
            var uniqueOffsets = new HashSet<int>();
            if (originalLookupOffsets != null)
            {
                foreach (var offset in originalLookupOffsets)
                    AddValidHashOffset(uniqueOffsets, offset);
            }

            foreach (var entry in entries)
            {
                AddValidHashOffset(uniqueOffsets, entry.NameOffset);
                AddValidHashOffset(uniqueOffsets, entry.PathOffset);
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

        private void ParseHashLookupOffsets()
        {
            if (_hashLength < 8)
                return;

            var hashBytes = Slice(_allBytes, _hashOffset, _hashLength);
            NewNkpiDecryptor.Decrypt("HASH", hashBytes);
            var fileOffsetCount = BitConverter.ToInt32(hashBytes, 0);
            var lookupCountOffset = 4 + fileOffsetCount * 8;
            if (fileOffsetCount < 0 || lookupCountOffset + 4 > hashBytes.Length)
                return;

            var lookupCount = BitConverter.ToInt32(hashBytes, lookupCountOffset);
            var offset = lookupCountOffset + 4;
            if (lookupCount < 0 || offset + lookupCount * 4 > hashBytes.Length)
                return;

            for (var i = 0; i < lookupCount; i++)
            {
                var value = BitConverter.ToInt32(hashBytes, offset + i * 4);
                if (value >= 0)
                    _hashLookupOffsets.Add(value);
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

        private static int GetPathOffset(string path, NewNkpiStringPool stringPool)
        {
            return string.IsNullOrWhiteSpace(path) ? -1 : stringPool.GetOrAddMagic(path);
        }

        private static void AddValidHashOffset(HashSet<int> offsets, int offset)
        {
            if (offset >= 0)
                offsets.Add(offset);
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

        private static List<NewNkpiBuildFile> OrderBuildFiles(IEnumerable<NewNkpiBuildFile> files)
        {
            return files
                .OrderBy(f => f.OriginalIndex < 0 ? int.MaxValue : f.OriginalIndex)
                .ThenBy(f => f.OriginalIndex < 0 ? f.FullPath : string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static void EnsureDirectory(string outputPath)
        {
            var dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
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
