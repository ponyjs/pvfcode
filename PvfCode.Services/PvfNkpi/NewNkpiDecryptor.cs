using System.IO.Compression;
using System.Text;

namespace PvfCode.Services.PvfNkpi
{
    internal static class NewNkpiDecryptor
    {
        private static readonly byte[] ZlibHeader = { 0x78, 0x9C };
        private const uint AdlerBase = 65521;

        public static void ApplyHeaderGuard(byte[] buffer)
        {
            if (buffer == null || buffer.Length < 28) return;
            for (var i = 24; i < 28; i++)
                buffer[i] ^= 0x55;
        }

        public static void Decrypt(string key, byte[] buffer)
        {
            DecryptCore(key, buffer, 0x269EC3);
        }

        public static void Decrypt2(string key, byte[] buffer)
        {
            DecryptCore(key, buffer, 0x269EC9);
        }

        private static void DecryptCore(string key, byte[] buffer, int magic)
        {
            if (string.IsNullOrEmpty(key) || buffer == null || buffer.Length == 0)
                return;

            var keyBytes = Encoding.ASCII.GetBytes(key);
            var seed = unchecked(0x76826701 * keyBytes[0] + 0x1C1 * (keyBytes[3] + 0x1C1 * (keyBytes[2] + 0x1C1 * keyBytes[1])));
            var length = buffer.Length;
            var quadCount = length >> 2;
            var tail = length - (quadCount << 2);

            for (var i = 0; i < quadCount; i++)
            {
                var t1 = unchecked(0x343FD * seed + magic);
                seed = unchecked(0x343FD * t1 + magic);
                var xorKey = (uint)(((seed >> 16) & 0xFFFF) + (t1 & unchecked((int)0xFFFF0000)));
                var offset = i << 2;
                var data = BitConverter.ToUInt32(buffer, offset) ^ xorKey;
                Buffer.BlockCopy(BitConverter.GetBytes(data), 0, buffer, offset, 4);
            }

            if (tail <= 0) return;

            var tailT1 = unchecked(0x343FD * seed + magic);
            var tailT2 = unchecked(0x343FD * tailT1 + magic);
            var finalKey = (uint)((tailT1 & unchecked((int)0xFFFF0000)) + ((tailT2 >> 16) & 0xFFFF));
            var finalKeyBytes = BitConverter.GetBytes(finalKey);
            var start = length - tail;
            for (var i = 0; i < tail; i++)
                buffer[start + i] ^= finalKeyBytes[i];
        }

        public static byte[] ZlibDecompress(byte[] compressed)
        {
            if (compressed == null || compressed.Length < 6)
                return Array.Empty<byte>();

            using var input = new MemoryStream(compressed, 2, compressed.Length - 6);
            using var inflater = new DeflateStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            inflater.CopyTo(output);
            return output.ToArray();
        }

        public static byte[] ZlibCompress(byte[] data)
        {
            if (data == null || data.Length == 0)
                data = Array.Empty<byte>();

            using var output = new MemoryStream();
            output.Write(ZlibHeader, 0, ZlibHeader.Length);
            using (var tmp = new MemoryStream())
            {
                using (var deflater = new DeflateStream(tmp, CompressionLevel.Optimal, true))
                    deflater.Write(data, 0, data.Length);
                var deflated = tmp.ToArray();
                output.Write(deflated, 0, deflated.Length);
            }

            var checksum = BitConverter.GetBytes(Adler32(data));
            if (BitConverter.IsLittleEndian)
                Array.Reverse(checksum);
            output.Write(checksum, 0, checksum.Length);
            return output.ToArray();
        }

        private static uint Adler32(byte[] data)
        {
            uint a = 1;
            uint b = 0;
            foreach (var value in data)
            {
                a = (a + value) % AdlerBase;
                b = (b + a) % AdlerBase;
            }
            return (b << 16) | a;
        }
    }
}
