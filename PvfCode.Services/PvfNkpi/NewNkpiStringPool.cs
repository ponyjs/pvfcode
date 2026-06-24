using System.Text;
using PvfCode.Models.Pvf;

namespace PvfCode.Services.PvfNkpi
{
    internal sealed class NewNkpiStringPool
    {
        private readonly Dictionary<int, string> _magicToString = new();
        private readonly Dictionary<string, int> _stringToMagic = new(StringComparer.Ordinal);
        private readonly Dictionary<int, int> _magicToOldId = new();
        private readonly Dictionary<int, int> _oldIdToMagic = new();
        private readonly Dictionary<string, int> _stringToOldId = new(StringComparer.Ordinal);
        private readonly List<string> _oldStrings = new();
        private readonly List<byte> _strA;
        private readonly byte[] _strW;
        private readonly byte[] _nameHeader;
        private readonly int _strASecondField;
        private readonly int _strWSecondField;

        public NewNkpiStringPool(byte[] nameBytes)
        {
            if (nameBytes == null || nameBytes.Length < 24)
            {
                _nameHeader = new byte[8];
                _strA = new List<byte> { 0 };
                _strW = Array.Empty<byte>();
                _strASecondField = 1;
                _strWSecondField = 0;
                RegisterAllStrings();
                return;
            }

            _nameHeader = nameBytes.Take(8).ToArray();
            var index = 8;
            var strA = ReadStringBuffer(nameBytes, ref index, "sTrA", 0xAA74472E, out _strASecondField);
            var strW = ReadStringBuffer(nameBytes, ref index, "sTrW", 0x9A82F037, out _strWSecondField);
            _strA = new List<byte>(strA.Length + 1024);
            _strA.AddRange(strA);
            if (_strA.Count == 0 || _strA[_strA.Count - 1] != 0)
                _strA.Add(0);
            _strW = strW;
            RegisterAllStrings();
        }

        public IReadOnlyList<string> OldStrings => _oldStrings;
        public bool IsModified { get; private set; }

        public string Resolve(int magicOffset)
        {
            if (_magicToString.TryGetValue(magicOffset, out var text))
                return text;

            text = ReadString(magicOffset);
            RegisterMagicString(magicOffset, text);
            return text;
        }

        public int GetOldIdByMagic(int magicOffset)
        {
            if (_magicToOldId.TryGetValue(magicOffset, out var oldId))
                return oldId;

            return GetOrAddOldId(Resolve(magicOffset), magicOffset);
        }

        public int GetMagicByOldId(int oldId, Func<int, string> resolveOldString)
        {
            if (_oldIdToMagic.TryGetValue(oldId, out var magic))
                return magic;

            var text = resolveOldString(oldId);
            return GetOrAddMagic(text);
        }

        public int GetOrAddMagic(string text)
        {
            text ??= string.Empty;
            if (_stringToMagic.TryGetValue(text, out var magic))
                return magic;

            var offset = _strA.Count;
            var bytes = Encoding.UTF8.GetBytes(text);
            _strA.AddRange(bytes);
            _strA.Add(0);
            IsModified = true;
            magic = offset << 1;
            RegisterMagicString(magic, text);
            return magic;
        }

        public void InitStringtable(Stringtable stringtable)
        {
            stringtable.InitFromStrings(_oldStrings, PvfCode.Models.Pvf.Enums.EncodingType.UTF8);
        }

        public byte[] ToNameBytes()
        {
            var strARaw = _strA.ToArray();
            var strWRaw = _strW ?? Array.Empty<byte>();
            var strAEncrypted = NewNkpiDecryptor.ZlibCompress(strARaw);
            NewNkpiDecryptor.Decrypt2("sTrA", strAEncrypted);
            var strWEncrypted = NewNkpiDecryptor.ZlibCompress(strWRaw);
            NewNkpiDecryptor.Decrypt2("sTrW", strWEncrypted);

            using var stream = new MemoryStream();
            stream.Write(_nameHeader, 0, _nameHeader.Length);
            WriteStringBufferHeader(stream, strAEncrypted.Length, 0xAA74472E, _strASecondField);
            stream.Write(strAEncrypted, 0, strAEncrypted.Length);
            WriteStringBufferHeader(stream, strWEncrypted.Length, 0x9A82F037, _strWSecondField);
            stream.Write(strWEncrypted, 0, strWEncrypted.Length);
            return stream.ToArray();
        }

        private static void WriteStringBufferHeader(Stream stream, int encryptedSize, uint xorConst, int secondField)
        {
            stream.Write(BitConverter.GetBytes(unchecked((int)((uint)encryptedSize ^ xorConst))), 0, 4);
            stream.Write(BitConverter.GetBytes(secondField), 0, 4);
        }

        private static byte[] ReadStringBuffer(byte[] nameBytes, ref int index, string key, uint xorConst, out int secondField)
        {
            secondField = 0;
            if (index + 8 > nameBytes.Length)
                return Array.Empty<byte>();

            var first = BitConverter.ToInt32(nameBytes, index);
            index += 4;
            secondField = BitConverter.ToInt32(nameBytes, index);
            index += 4;
            var encryptedSize = unchecked((int)((uint)first ^ xorConst));
            if (encryptedSize <= 0 || index + encryptedSize > nameBytes.Length)
                return Array.Empty<byte>();

            var encrypted = new byte[encryptedSize];
            Buffer.BlockCopy(nameBytes, index, encrypted, 0, encryptedSize);
            index += encryptedSize;
            NewNkpiDecryptor.Decrypt2(key, encrypted);
            return NewNkpiDecryptor.ZlibDecompress(encrypted);
        }

        private void RegisterAllStrings()
        {
            RegisterAnsiStrings();
            RegisterUnicodeStrings();
        }

        private void RegisterAnsiStrings()
        {
            var start = 0;
            var buffer = _strA.ToArray();
            for (var i = 0; i <= buffer.Length; i++)
            {
                if (i < buffer.Length && buffer[i] != 0) continue;
                if (i > start)
                {
                    var text = Encoding.UTF8.GetString(buffer, start, i - start);
                    RegisterMagicString(start << 1, text);
                }
                start = i + 1;
            }
        }

        private void RegisterUnicodeStrings()
        {
            if (_strW == null || _strW.Length == 0) return;
            var start = 0;
            for (var i = 0; i + 1 < _strW.Length; i += 2)
            {
                if (_strW[i] != 0 || _strW[i + 1] != 0) continue;
                if (i > start)
                {
                    var text = Encoding.Unicode.GetString(_strW, start, i - start);
                    RegisterMagicString(((start / 2) << 1) | 1, text);
                }
                start = i + 2;
            }
        }

        private void RegisterMagicString(int magicOffset, string text)
        {
            text ??= string.Empty;
            if (!_magicToString.ContainsKey(magicOffset))
                _magicToString.Add(magicOffset, text);
            if (!_stringToMagic.ContainsKey(text))
                _stringToMagic.Add(text, magicOffset);
            GetOrAddOldId(text, magicOffset);
        }

        private int GetOrAddOldId(string text, int magicOffset)
        {
            if (_stringToOldId.TryGetValue(text, out var oldId))
            {
                if (!_magicToOldId.ContainsKey(magicOffset))
                    _magicToOldId.Add(magicOffset, oldId);
                return oldId;
            }

            oldId = _oldStrings.Count;
            _oldStrings.Add(text);
            _stringToOldId.Add(text, oldId);
            _oldIdToMagic.Add(oldId, magicOffset);
            _magicToOldId[magicOffset] = oldId;
            return oldId;
        }

        private string ReadString(int magicOffset)
        {
            if (magicOffset < 0) return string.Empty;
            if ((magicOffset & 1) != 0)
                return ReadUnicodeString((magicOffset >> 1) * 2);
            return ReadUtf8String(magicOffset >> 1);
        }

        private string ReadUtf8String(int start)
        {
            if (start < 0 || start >= _strA.Count)
                return string.Empty;

            var end = start;
            while (end < _strA.Count && _strA[end] != 0)
                end++;
            return end <= start ? string.Empty : Encoding.UTF8.GetString(_strA.GetRange(start, end - start).ToArray());
        }

        private string ReadUnicodeString(int start)
        {
            if (_strW == null || start < 0 || start >= _strW.Length)
                return string.Empty;

            var end = start;
            while (end + 1 < _strW.Length)
            {
                if (_strW[end] == 0 && _strW[end + 1] == 0)
                    break;
                end += 2;
            }
            return end <= start ? string.Empty : Encoding.Unicode.GetString(_strW, start, end - start);
        }
    }
}
