namespace PvfCode.Services.PvfNkpi
{
    internal sealed class NewNkpiHeader
    {
        public uint Signature { get; set; }
        public byte[] Guid { get; set; } = new byte[20];
        public int FileCount { get; set; }
        public int Padding { get; set; }
        public int BodySize { get; set; }
        public int GroupCount { get; set; }
        public int HashTableSize { get; set; }
        public int NameTableSize { get; set; }
    }

    internal sealed class NewNkpiFileEntry
    {
        public int NameOffset { get; set; }
        public int PathOffset { get; set; }
        public int ChunkIndex { get; set; }
        public int DataOffset { get; set; }
        public int DataSize { get; set; }
        public int DataType { get; set; }
        public int OriginalIndex { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
    }

    internal readonly struct NewNkpiGroupEntry
    {
        public NewNkpiGroupEntry(int compressedSize, int originalSize)
        {
            CompressedSize = compressedSize;
            OriginalSize = originalSize;
        }

        public int CompressedSize { get; }
        public int OriginalSize { get; }
    }

    internal sealed class NewNkpiBuildFile
    {
        public string FullPath { get; set; } = string.Empty;
        public int OriginalIndex { get; set; }
        public int DataType { get; set; }
        public byte[] RawData { get; set; } = Array.Empty<byte>();
        public bool IsUpdated { get; set; }
    }
}
