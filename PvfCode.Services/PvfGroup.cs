using Newtonsoft.Json;
using Nito.AsyncEx;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.NPK.Utils.Models;
using PvfCode.Services;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.Services.PvfParsingNew;
using pvfUtility.WebApi.Dto;
using System.Collections.Concurrent;
using System.Data;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using Utools;
using WinCopies.Util;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PvfCode
{
    public static class BinaryReaderExtensions
    {
        public static T Read<T>(this BinaryReader reader) where T : struct
        {
            int size = Marshal.SizeOf(typeof(T));
            byte[] bytes = reader.ReadBytes(size);
            GCHandle handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            T obj = (T)Marshal.PtrToStructure(handle.AddrOfPinnedObject(), typeof(T));
            handle.Free();
            return obj;
        }
        public static RDAREntity ReadRDAREntity(this BinaryReader reader)
        {
            return new RDAREntity
            {
                NameOffset = reader.ReadInt32(),
                PathOffset = reader.ReadInt32(),
                GroupIndex = reader.ReadUInt32(),
                InnerOffset = reader.ReadUInt32(),
                Size = reader.ReadUInt32(),
                Type = (int)reader.ReadUInt32()
            };
        }

        public static RDARGroup ReadRDARGroup(this BinaryReader reader)
        {
            return new RDARGroup
            {
                ChunkOffset = reader.ReadUInt32(),
                DecSize = reader.ReadUInt32(),
            };
        }

    }
    public class PvfGroup : PvfPack
    {
        public void BuildHashStream(byte[] b)
        {
            if (b.Length < 4)
            {
                throw new Exception("Buffer too small @BuildHashStream");
            }

            using (var buf = new MemoryStream(b))
            {
                // Read hcount directly from the buffer
                buf.Seek(0, SeekOrigin.Begin);
                uint hcount = BitConverter.ToUInt32(b, 0);
                long hsize = 8 * hcount;

                if (hsize == 0 || buf.Length - 4 < hsize)
                {
                    throw new Exception("Buffer too small @BuildHashStream");
                }
                buf.Seek(4, SeekOrigin.Begin);
                // Read RDARHash structures
                for (int i = 0; i < hcount; i++)
                {
                    RDARHash hash = new RDARHash();
                    int offset = 4 + i * Marshal.SizeOf<RDARHash>();

                    buf.Seek(offset, SeekOrigin.Begin);
                    byte[] hashData = new byte[Marshal.SizeOf<RDARHash>()];
                    buf.Read(hashData, 0, hashData.Length);

                    hash.NameOffset = BitConverter.ToInt32(hashData, 0);
                    hash.PathOffset = BitConverter.ToInt32(hashData, 4);
                    pvfFilePathHash.Add(hash);
                }
                buf.Seek(hsize + 4, SeekOrigin.Begin);
                byte[] hashData1 = new byte[4];
                buf.Read(hashData1, 0, 4);
                hcount = BitConverter.ToUInt32(hashData1, 0);
                buf.Seek(hsize + 8, SeekOrigin.Begin);
                // Read RDARHash_unused structures
                for (int i = 0; i < hcount; i++)
                {
                    RDARHash_unused hash = new RDARHash_unused();
                    long offset = 8 + i * Marshal.SizeOf<RDARHash_unused>() + hsize;

                    buf.Seek(offset, SeekOrigin.Begin);
                    byte[] unusedData = new byte[Marshal.SizeOf<RDARHash_unused>()];
                    buf.Read(unusedData, 0, unusedData.Length);

                    hash.PathOffset = BitConverter.ToInt32(unusedData, 0);
                    pvfAllPathHash.Add(hash);
                }
            }
        }
        public void BuildStringStream(byte[] b)

        {

            uint v6 = 0;

            uint v7 = 0;

            using (var buf = new MemoryStream(b))

            using (var reader = new BinaryReader(buf))

            {

                v6 = reader.ReadUInt32(); // 读取 v6

                v7 = reader.ReadUInt32(); // 读取 v7



                // 读取 v6 和 v7 再次

                v6 = reader.ReadUInt32();

                v7 = reader.ReadUInt32();



                uint compSize = v6 ^ AppSetting.Instance.pvfPackKey.StringValue2;

                uint decSize = compSize ^ v7;

                byte[] ba = new byte[compSize];

                buf.Read(ba, 0, (int)compSize); // 读取压缩数据

                PvfAlgorithmHelper.pvfDecrypt2(ba, AppSetting.Instance.pvfPackKey.StringAKey);


                // 使用 System.IO.Compression 解压缩

                using (var compressedStream = new MemoryStream(ba))

                using (var decompressedStream = new MemoryStream())

                {

                    compressedStream.Seek(2, SeekOrigin.Begin);

                    using (var deflateStream = new DeflateStream(compressedStream, CompressionMode.Decompress))

                    {

                        deflateStream.CopyTo(decompressedStream);

                    }

                    stringA.Add(decompressedStream.ToArray());

                }



                v6 = reader.ReadUInt32(); // 读取 v6

                v7 = reader.ReadUInt32(); // 读取 v7



                compSize = v6 ^ AppSetting.Instance.pvfPackKey.StringValue1;

                decSize = compSize ^ v7;



                byte[] bw = new byte[compSize];

                buf.Read(bw, 0, (int)compSize); // 读取压缩数据

                PvfAlgorithmHelper.pvfDecrypt2(bw, AppSetting.Instance.pvfPackKey.StringWKey);


                using (var compressedStream = new MemoryStream(bw))

                using (var decompressedStream = new MemoryStream())

                {

                    compressedStream.Seek(2, SeekOrigin.Begin);

                    using (var deflateStream = new DeflateStream(compressedStream, CompressionMode.Decompress))

                    {

                        deflateStream.CopyTo(decompressedStream);

                    }

                    byte[] bsw = decompressedStream.ToArray();

                    ushort[] stringW1 = new ushort[bsw.Length / 2];

                    Buffer.BlockCopy(bsw, 0, stringW1, 0, bsw.Length);

                    stringW.Add(stringW1);

                }

            }

        }

        public byte[] UshortArrayToByteArray(ushort[] ushortArray)

        {

            byte[] byteArray = new byte[ushortArray.Length * sizeof(ushort)];

            Buffer.BlockCopy(ushortArray, 0, byteArray, 0, byteArray.Length);

            return byteArray;

        }
        public override string GetStringByOffset(int offset)

        {

            byte[] strA = stringA[0];
            ushort[] strW = stringW[0];
            if (offset < 0) return "";



            int nstart = offset / 2;

            string str = "";



            if ((offset & 1) != 0) // Unicode

            {

                for (int index = 0; index < strW.Length - nstart; index++)

                {

                    if (strW[nstart + index] == 0)

                    {

                        ushort[] destinationArray = new ushort[nstart + index - nstart];

                        Array.Copy(strW, nstart, destinationArray, 0, nstart + index - nstart);

                        str = Encoding.Unicode.GetString(UshortArrayToByteArray(destinationArray));

                        break;

                    }

                }

            }

            else // ANSI

            {

                for (int index = 0; index < strA.Length - nstart; index++)

                {

                    if (strA[nstart + index] == 0)

                    {

                        byte[] destinationArray = new byte[nstart + index - nstart];

                        Array.Copy(strA, nstart, destinationArray, 0, nstart + index - nstart);

                        str = Encoding.ASCII.GetString(destinationArray);

                        break;

                    }

                }

            }

            return str;

        }

        public byte[] GetGroupData(uint groupIndex)

        {

            if (groupIndex >= pvfGroup.Count) return new byte[0];



            if (!mapdata.ContainsKey(groupIndex))
            {

                uint chunkOffset = groupIndex != 0 ? pvfGroup[(int)groupIndex - 1].ChunkOffset : 0;

                uint chunkSize = pvfGroup[(int)groupIndex].ChunkOffset - chunkOffset;
                byte[] body = new byte[chunkSize];

                Buffer.BlockCopy(pvfDatas, (int)chunkOffset, body, 0, (int)chunkSize);

                PvfAlgorithmHelper.PvfDecrypt(body, AppSetting.Instance.pvfPackKey.BodyKey);


                using (var compressedStream = new MemoryStream(body))

                using (var decompressedStream = new MemoryStream())

                {

                    compressedStream.Seek(2, SeekOrigin.Begin);

                    using (var deflateStream = new DeflateStream(compressedStream, CompressionMode.Decompress))

                    {

                        deflateStream.CopyTo(decompressedStream);

                    }

                    byte[] chunk = decompressedStream.ToArray();

                    mapdata[groupIndex] = chunk; // Save to mapdata for future use

                    return chunk;

                }

            }

            return mapdata[groupIndex];

        }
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
        private void WriteUInt32(Stream stream, uint value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }
        private void WriteInt32(Stream stream, int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }

        private void WriteUInt16(Stream stream, ushort value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            stream.Write(bytes, 0, bytes.Length);
        }

        [DllImport("zlib.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int compress(byte[] dest, ref int destLen, byte[] source, int sourceLen);

        public byte[] PackStringStream()
        {
            using (var buf = new MemoryStream())
            {
                var strA = new MemoryStream();
                foreach (var str in stringA)
                {
                    strA.Write(str, 0, str.Length);
                }
                byte[] dest = new byte[strA.ToArray().Length + 100]; // 假设压缩后的数据最多比原数据多100字节
                int destLen = dest.Length;

                int result = compress(dest, ref destLen, strA.ToArray(), strA.ToArray().Length);

                if (result != 0)
                {
                    Console.WriteLine("压缩文件失败....");
                    Console.WriteLine("按任意键继续...");
                    Environment.Exit(0);
                }
                byte[] compressedData = new byte[destLen];
                Array.Copy(dest, compressedData, destLen);


                PvfAlgorithmHelper.pvfDecrypt2(compressedData, AppSetting.Instance.pvfPackKey.StringAKey);

                uint compSizeA = (uint)compressedData.Length;
                uint decSizeA = (uint)strA.ToArray().Length;

                WriteUInt32(buf, compSizeA ^ AppSetting.Instance.pvfPackKey.StringValue2);
                WriteUInt32(buf, decSizeA ^ compSizeA);

                WriteUInt32(buf, compSizeA ^ AppSetting.Instance.pvfPackKey.StringValue2);
                WriteUInt32(buf, decSizeA ^ compSizeA);
                buf.Write(compressedData, 0, compressedData.Length);

                // 压缩 stringW
                using (var buffer = new MemoryStream())
                {
                    foreach (var value1 in stringW)
                    {
                        foreach (var value in value1)
                        {
                            WriteUInt16(buffer, value);
                        }
                    }

                    byte[] destW = new byte[buffer.Length + 100]; // 假设压缩后的数据最多比原数据多100字节
                    int destLenW = destW.Length;

                    int resultW = compress(destW, ref destLenW, buffer.ToArray(), buffer.ToArray().Length);

                    if (resultW != 0)
                    {
                        Console.WriteLine("压缩文件失败....");
                        Console.WriteLine("按任意键继续...");
                        Environment.Exit(0);
                    }
                    byte[] compressedDataW = new byte[destLenW];
                    Array.Copy(destW, compressedDataW, destLenW);


                    PvfAlgorithmHelper.pvfDecrypt2(compressedDataW, AppSetting.Instance.pvfPackKey.StringWKey);

                    uint compSizeW = (uint)compressedDataW.Length;
                    uint decSizeW = (uint)buffer.Length;

                    WriteUInt32(buf, compSizeW ^ AppSetting.Instance.pvfPackKey.StringValue1);
                    WriteUInt32(buf, decSizeW ^ compSizeW);
                    buf.Write(compressedDataW, 0, compressedDataW.Length);
                }

                return buf.ToArray();
            }
        }
        private byte[] PackHashStream()
        {
            using (var buf = new MemoryStream())
            {
                // 写入 hashs 的长度
                WriteUInt32(buf, (uint)hash_map.Count);
                // 写入 hashs 的内容
                foreach (var value in hash_map)
                {
                    WriteInt32(buf, value.Value.NameOffset);
                    WriteInt32(buf, value.Value.PathOffset);
                }

                var sortedList = hash_unused_map.ToList();
                sortedList.Sort((x, y) => string.Compare(x.Key, y.Key, StringComparison.Ordinal));

                // 写入 hash_info 的长度
                WriteUInt32(buf, (uint)sortedList.Count);

                // 写入 hash_info 的内容
                foreach (var value in sortedList)
                {
                    WriteUInt32(buf, (uint)value.Value.PathOffset);
                }

                byte[] byteStrA = buf.ToArray();
                PvfAlgorithmHelper.PvfDecrypt(byteStrA, AppSetting.Instance.pvfPackKey.HashKey);
                return byteStrA;
            }
        }
        public byte[] PackHead(PackHeadCN head)
        {
            using (var buf = new MemoryStream())
            {
                // 首先写入4字节的magic字符串
                byte[] magicBytes = head.Magic;
                buf.Write(magicBytes, 0, 4);
                buf.Write(head.Checksum, 0, head.Checksum.Length);
                WriteUInt32(buf, head.EntityCount);
                WriteUInt32(buf, head.Unknown2);
                WriteUInt32(buf, head.DataSize);
                WriteUInt32(buf, head.GroupIndexCount);
                WriteUInt32(buf, head.HashSize);
                WriteUInt32(buf, head.StrSize);

                return buf.ToArray();
            }
        }

        private byte[] PackEntrys()
        {
            using (var buf = new MemoryStream())
            {
                foreach (var entry in FileList.Keys)
                {
                    WriteInt32(buf, FileList[entry].FileEntity.NameOffset);
                    WriteInt32(buf, FileList[entry].FileEntity.PathOffset);
                    WriteUInt32(buf, FileList[entry].FileEntity.GroupIndex);
                    WriteUInt32(buf, FileList[entry].FileEntity.InnerOffset);
                    WriteUInt32(buf, FileList[entry].FileEntity.Size);
                    WriteUInt32(buf, (uint)FileList[entry].FileEntity.Type);

                }
                return buf.ToArray();
            }
        }


        public static byte[] Merge(byte[] first, byte[] second)
        {
            if (first == null) throw new ArgumentNullException(nameof(first));
            if (second == null) throw new ArgumentNullException(nameof(second));

            byte[] result = new byte[first.Length + second.Length];
            Array.Copy(first, 0, result, 0, first.Length);
            Array.Copy(second, 0, result, first.Length, second.Length);
            return result;
        }
        private byte[] PackGroupData()
        {
            if(FileList == null)
                return null;
            using (var new_Data = new MemoryStream())
            using (var group_index_data = new MemoryStream())
            {
                foreach (var file in FileList)
                {
                    FileList[file.Key].FileEntity.Size = (uint)FileList[file.Key].FileEntity.FileDataInGroup.Length;
                    FileList[file.Key].FileEntity.GroupIndex = (uint)new_groups.Count;
                    FileList[file.Key].FileEntity.InnerOffset = (uint)group_index_data.Length;
                    group_index_data.Write(FileList[file.Key].FileEntity.FileDataInGroup, 0, (int)FileList[file.Key].FileEntity.Size);
                    if (group_index_data.Length > 100000)
                    {
                        byte[] source = group_index_data.ToArray();
                        int sourceLen = source.Length;

                        byte[] dest = new byte[sourceLen + 100]; // 假设压缩后的数据最多比原数据多100字节
                        int destLen = dest.Length;

                        int result = compress(dest, ref destLen, source, sourceLen);

                        if (result != 0)
                        {
                            Console.WriteLine("压缩文件失败....");
                            Console.WriteLine("按任意键继续...");
                            Environment.Exit(0);
                        }
                        byte[] compressedData = new byte[destLen];
                        Array.Copy(dest, compressedData, destLen);

                        PvfAlgorithmHelper.PvfDecrypt(compressedData, AppSetting.Instance.pvfPackKey.BodyKey);

                        new_Data.Write(compressedData, 0, compressedData.Length);

                        RDARGroup new_group = new RDARGroup();
                        //if (group_index_data.Length > new_Data.Length)
                        //{
                        //    Logger.Error($"PackGroup出错，文件名{FileList[file.Key].FileEntity}" );
                        //    return new byte [0];
                        //}
                        new_group.ChunkOffset = (uint)new_Data.Length;
                        new_group.DecSize = (uint)group_index_data.Length;
                        new_groups.Add(new_group);
                        group_index_data.SetLength(0);
                    }
                }
                if (group_index_data.Length > 0)
                {

                    byte[] source = group_index_data.ToArray();
                    int sourceLen = source.Length;

                    byte[] dest = new byte[sourceLen + 100]; // 假设压缩后的数据最多比原数据多100字节
                    int destLen = dest.Length;

                    int result = compress(dest, ref destLen, source, sourceLen);

                    if (result != 0)
                    {
                        //Console.WriteLine("压缩文件失败....");
                        //Console.WriteLine("按任意键继续...");
                        //Environment.Exit(0);
                    }
                    byte[] compressedData = new byte[destLen];
                    Array.Copy(dest, compressedData, destLen);

                    PvfAlgorithmHelper.PvfDecrypt(compressedData, AppSetting.Instance.pvfPackKey.BodyKey);

                    new_Data.Write(compressedData, 0, compressedData.Length);


                    //if (new_Data == null)
                    //{
                    //    new_Data = compressedData;
                    //}
                    //else
                    //{
                    //    new_Data = Merge(new_Data, compressedData);
                    //}

                    if (group_index_data.Length > new_Data.Length)
                    {
                        Logger.Error($"PackGroup出错");
                        return new byte[0];
                    }
                    RDARGroup new_group = new RDARGroup();
                    new_group.ChunkOffset = (uint)new_Data.Length;
                    new_group.DecSize = (uint)group_index_data.Length;
                    new_groups.Add(new_group);
                    group_index_data.SetLength(0);
                }
                NewPvfDatas = new_Data.ToArray();
                using (var group_buffer = new MemoryStream())
                {
                    foreach (var group in new_groups)
                    {
                        WriteUInt32(group_buffer, group.ChunkOffset);
                        WriteUInt32(group_buffer, group.DecSize);
                    }
                    return group_buffer.ToArray();
                }


            }

        }
        public byte[] PackStringStream(ref int nValue, int nMaxValue, IProgress<double> progress)
        {
            using (var buf = new MemoryStream())
            {
                // ---------- stringA ----------
                var strA = new MemoryStream();
                foreach (var str in stringA)
                {
                    strA.Write(str, 0, str.Length);

                    // 每处理一个字符串就加进度
                    nValue++;
                    if ((nValue & 0xFF) == 0) // 每 256 次报一次，避免卡 UI
                        progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));
                }

                byte[] strABytes = strA.ToArray();
                byte[] dest = new byte[strABytes.Length + 100];
                int destLen = dest.Length;

                int result = compress(dest, ref destLen, strABytes, strABytes.Length);
                if (result != 0)
                {
                    Console.WriteLine("压缩文件失败....");
                    Console.WriteLine("按任意键继续...");
                    Environment.Exit(0);
                }
                byte[] compressedData = new byte[destLen];
                Array.Copy(dest, compressedData, destLen);

                PvfAlgorithmHelper.pvfDecrypt2(compressedData, AppSetting.Instance.pvfPackKey.StringAKey);

                uint compSizeA = (uint)compressedData.Length;
                uint decSizeA = (uint)strABytes.Length;

                WriteUInt32(buf, compSizeA ^ AppSetting.Instance.pvfPackKey.StringValue2);
                WriteUInt32(buf, decSizeA ^ compSizeA);
                WriteUInt32(buf, compSizeA ^ AppSetting.Instance.pvfPackKey.StringValue2);
                WriteUInt32(buf, decSizeA ^ compSizeA);
                buf.Write(compressedData, 0, compressedData.Length);

                // ---------- stringW ----------
                using (var buffer = new MemoryStream())
                {
                    foreach (var value1 in stringW)
                    {
                        foreach (var value in value1)
                        {
                            WriteUInt16(buffer, value);
                        }

                        // 每处理一组 stringW，当成一个单位
                        nValue++;
                        if ((nValue & 0xFF) == 0)
                            progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));
                    }

                    byte[] bufW = buffer.ToArray();
                    byte[] destW = new byte[bufW.Length + 100];
                    int destLenW = destW.Length;

                    int resultW = compress(destW, ref destLenW, bufW, bufW.Length);
                    if (resultW != 0)
                    {
                        Console.WriteLine("压缩文件失败....");
                        Console.WriteLine("按任意键继续...");
                        Environment.Exit(0);
                    }

                    byte[] compressedDataW = new byte[destLenW];
                    Array.Copy(destW, compressedDataW, destLenW);

                    PvfAlgorithmHelper.pvfDecrypt2(compressedDataW, AppSetting.Instance.pvfPackKey.StringWKey);

                    uint compSizeW = (uint)compressedDataW.Length;
                    uint decSizeW = (uint)bufW.Length;

                    WriteUInt32(buf, compSizeW ^ AppSetting.Instance.pvfPackKey.StringValue1);
                    WriteUInt32(buf, decSizeW ^ compSizeW);
                    buf.Write(compressedDataW, 0, compressedDataW.Length);
                }

                // 最后再报一次，保证不落后
                progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));

                return buf.ToArray();
            }
        }
        private byte[] PackHashStream(ref int nValue, int nMaxValue, IProgress<double> progress)
        {
            using (var buf = new MemoryStream())
            {
                // 写 hashs 长度
                WriteUInt32(buf, (uint)hash_map.Count);

                foreach (var kv in hash_map)
                {
                    WriteInt32(buf, kv.Value.NameOffset);
                    WriteInt32(buf, kv.Value.PathOffset);

                    nValue++;
                    if ((nValue & 0x3F) == 0) // 每 64 个报一次
                        progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));
                }

                var sortedList = hash_unused_map.ToList();
                sortedList.Sort((x, y) => string.Compare(x.Key, y.Key, StringComparison.Ordinal));

                WriteUInt32(buf, (uint)sortedList.Count);

                foreach (var kv in sortedList)
                {
                    WriteUInt32(buf, (uint)kv.Value.PathOffset);

                    nValue++;
                    if ((nValue & 0x3F) == 0)
                        progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));
                }

                byte[] byteStrA = buf.ToArray();
                PvfAlgorithmHelper.PvfDecrypt(byteStrA, AppSetting.Instance.pvfPackKey.HashKey);

                progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));
                return byteStrA;
            }
        }

        private byte[] PackGroupData(ref int nValue, int nMaxValue, IProgress<double> progress)
{
    if (FileList == null)
        return null;

    using (var new_Data = new MemoryStream())
    using (var group_index_data = new MemoryStream())
    {
        foreach (var kv in FileList)
        {
            var file = kv.Value;

            file.FileEntity.Size       = (uint)file.FileEntity.FileDataInGroup.Length;
            file.FileEntity.GroupIndex = (uint)new_groups.Count;
            file.FileEntity.InnerOffset = (uint)group_index_data.Length;

            group_index_data.Write(file.FileEntity.FileDataInGroup, 0, (int)file.FileEntity.Size);

            // 每处理一个文件，加进度
            nValue++;
            if ((nValue & 0x1FF) == 0) // 每 512 个报一次
                progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));

            if (group_index_data.Length > 100000)
            {
                byte[] source = group_index_data.ToArray();
                int sourceLen = source.Length;

                byte[] dest = new byte[sourceLen + 100];
                int destLen = dest.Length;

                int result = compress(dest, ref destLen, source, sourceLen);
                if (result != 0)
                {
                    Console.WriteLine("压缩文件失败....");
                    Console.WriteLine("按任意键继续...");
                    Environment.Exit(0);
                }

                byte[] compressedData = new byte[destLen];
                Array.Copy(dest, compressedData, destLen);

                PvfAlgorithmHelper.PvfDecrypt(compressedData, AppSetting.Instance.pvfPackKey.BodyKey);

                new_Data.Write(compressedData, 0, compressedData.Length);

                RDARGroup new_group = new RDARGroup
                {
                    ChunkOffset = (uint)new_Data.Length,
                    DecSize     = (uint)group_index_data.Length
                };
                new_groups.Add(new_group);

                group_index_data.SetLength(0);
            }
        }

        if (group_index_data.Length > 0)
        {
            byte[] source = group_index_data.ToArray();
            int sourceLen = source.Length;

            byte[] dest = new byte[sourceLen + 100];
            int destLen = dest.Length;

            int result = compress(dest, ref destLen, source, sourceLen);
            if (result != 0)
            {
                Logger.Error("PackGroup 压缩失败");
                // 不直接退出，返回空
                return new byte[0];
            }

            byte[] compressedData = new byte[destLen];
            Array.Copy(dest, compressedData, destLen);

            PvfAlgorithmHelper.PvfDecrypt(compressedData, AppSetting.Instance.pvfPackKey.BodyKey);

            new_Data.Write(compressedData, 0, compressedData.Length);

            if (group_index_data.Length > new_Data.Length)
            {
                Logger.Error("PackGroup 出错");
                return new byte[0];
            }

            RDARGroup new_group = new RDARGroup
            {
                ChunkOffset = (uint)new_Data.Length,
                DecSize     = (uint)group_index_data.Length
            };
            new_groups.Add(new_group);
            group_index_data.SetLength(0);
        }

        NewPvfDatas = new_Data.ToArray();

        using (var group_buffer = new MemoryStream())
        {
            foreach (var group in new_groups)
            {
                WriteUInt32(group_buffer, group.ChunkOffset);
                WriteUInt32(group_buffer, group.DecSize);
            }

            progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));
            return group_buffer.ToArray();
        }
    }
}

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
            Logger.CloseLoadingWindow(loadingWin);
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
        //private async Task<ResultData> SavePvfPackTask(string filePath, IProgress<double> progress, bool notButtonClick)
        //{
        //    ResultData re = new ResultData();
        //    try
        //    {
        //        using (await _mutex2.LockAsync())
        //        {
        //            //裁剪后无法进入游戏 取消此功能
        //            //if (!notButtonClick)
        //            //{
        //            //    if (!AppSetting.Instance.PvfConfig.NotPromptSavePvfPackOptionsDialog)
        //            //    {
        //            //        //弹窗提示是否裁剪
        //            //        AppSetting.Instance.GetIlogger()?.ShowSavePvfPackOptionsDialog();
        //            //    }
        //            //    //裁剪StringBin
        //            //    if (AppSetting.Instance.PvfConfig.SavePvfPackTrimmableStringBinFile)
        //            //    {
        //            //        //裁剪
        //            //        await this.Strtable.DeletingInvalidReferences(this);
        //            //    }
        //            //    //裁剪stringView
        //            //    if (AppSetting.Instance.PvfConfig.SavePvfPackTrimmableStringViewFile)
        //            //    {
        //            //        await this.Strview.TrimmableStringView(this);
        //            //    }
        //            //}

        //            using (Stream stream = File.Create(filePath))
        //            {
        //                if (Strtable.IsStringTableUpdated)
        //                {
        //                    GetFile("stringtable.bin")?.WriteFileData(Strtable.CreateStringTable());
        //                }
        //                //测试加密
        //                //GetFile("stringtable.bin")?.WriteFileData(Strtable.CreateStringTable());
        //                var fileList = FileList.Values.OrderBy(x => x.FileNameBytesChecksum).ToList();
        //                var fileCount = fileList.Count;
        //                using (var bWriter = new BinaryWriter(stream))
        //                {
        //                    bWriter.Write(BitConverter.GetBytes(_guidLen), 0, 4);
        //                    bWriter.Write(Guid, 0, _guidLen);
        //                    bWriter.Write(BitConverter.GetBytes(FileVersion), 0, 4);
        //                    var fileTreeBytes = CreateNewFileTree(fileList, progress);
        //                    _fileTreeChecksum =
        //                        PvfAlgorithmHelper.CreateBuffKey(fileTreeBytes, _fileTreeLength, (uint)FileList.Count);
        //                    bWriter.Write(BitConverter.GetBytes(_fileTreeLength), 0, 4);
        //                    bWriter.Write(BitConverter.GetBytes(_fileTreeChecksum), 0, 4);
        //                    bWriter.Write(BitConverter.GetBytes(FileList.Count), 0, 4);
        //                    bWriter.Write(PvfAlgorithmHelper.EncryptionPvf(fileTreeBytes, _fileTreeLength,
        //                        _fileTreeChecksum), 0, _fileTreeLength);

        //                    var nValue = 0;
        //                    foreach (var file in fileList)
        //                    {
        //                        var trueLen = file.GetBlockLength();
        //                        if (trueLen > 0)
        //                            // if (!isFastMode || file.IsUpdated)
        //                            //测试加密
        //                            bWriter.Write(PvfAlgorithmHelper.EncryptionPvf(file.Data, trueLen,
        //                                file.Checksum), 0, trueLen);

        //                        // else
        //                        //     bWriter.Write(_sourceFile, file.Offset, trueLen);

        //                        if (nValue % 512 == 0)
        //                            progress?.Report(Utools.ProgressHelper.GetProgressNum(fileCount + nValue, fileCount * 2));
        //                        nValue++;
        //                    }

        //                    bWriter.Write(_endingcontent);
        //                    bWriter.Flush();
        //                    progress?.Report(100);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        re.Msg = ex.Message;
        //    }
        //    return re;
        //}
        private async Task<ResultData> SavePvfPackTask(string filePath, IProgress<double> progress, bool notButtonClick)
        {
            ResultData re = new ResultData();

            try
            {
                using (await _mutex2.LockAsync())
                {
                    if (VersionType != PvfVersionType.V70_85)
                    {
                        if (FileList == null)
                            return re;

                        NewPvfDatas = new byte[0];
                        new_groups = new List<RDARGroup>();
                        int startTickCount = Environment.TickCount;

                        // ========= 计算总进度上限 =========
                        int nMaxValue = 0;
                        if (stringA != null) nMaxValue += stringA.Count;
                        if (stringW != null) nMaxValue += stringW.Count;
                        if (hash_map != null) nMaxValue += hash_map.Count;
                        if (hash_unused_map != null) nMaxValue += hash_unused_map.Count;
                        if (FileList != null) nMaxValue += FileList.Count;
                        if (nMaxValue <= 0) nMaxValue = 1; // 防止除零

                        int nValue = 0; // 当前进度计数

                        using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                        {
                            PackHeadCN head = new PackHeadCN();

                            // 这三个函数里会递增 nValue 并汇报进度
                            byte[] strings_bin = PackStringStream(ref nValue, nMaxValue, progress);
                            byte[] hash_bin = PackHashStream(ref nValue, nMaxValue, progress);
                            byte[] group_data = PackGroupData(ref nValue, nMaxValue, progress);

                            if (group_data == null || group_data.Length == 0)
                            {
                                re.Msg = "group_data length is zero";
                                return re;
                            }

                            // 到这里大概率 nValue 已经接近 nMaxValue
                            progress?.Report(Utools.ProgressHelper.GetProgressNum(nValue, nMaxValue));

                            byte[] entrys_bin = PackEntrys();

                            head.StrSize = (uint)strings_bin.Length;
                            head.HashSize = (uint)hash_bin.Length;
                            head.Checksum = headCN.Checksum;
                            head.Magic = headCN.Magic;
                            head.EntityCount = (uint)FileList.Count;
                            head.Unknown2 = headCN.Unknown2;
                            head.DataSize = (uint)NewPvfDatas.Length;
                            head.GroupIndexCount = (uint)new_groups.Count;

                            byte[] head_bin = PackHead(head);
                            PvfAlgorithmHelper.PvfDecrypt(head_bin, AppSetting.Instance.pvfPackKey.HeadKey);

                            fileStream.Write(head_bin, 0, head_bin.Length);
                            fileStream.Write(entrys_bin, 0, entrys_bin.Length);
                            fileStream.Write(hash_bin, 0, hash_bin.Length);
                            fileStream.Write(strings_bin, 0, strings_bin.Length);

                            PvfAlgorithmHelper.PvfDecrypt(group_data, AppSetting.Instance.pvfPackKey.GroupWKey);
                            fileStream.Write(group_data, 0, group_data.Length);
                            fileStream.Write(NewPvfDatas, 0, NewPvfDatas.Length);

                            // 直接拉满
                            progress?.Report(100);
                        }
                        return re;
                    }
                    else {
                        using (Stream stream = File.Create(filePath))
                        {
                            if (Strtable.IsStringTableUpdated)
                            {
                                GetFile("stringtable.bin")?.WriteFileData(Strtable.CreateStringTable());
                            }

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
                                    {
                                        bWriter.Write(PvfAlgorithmHelper.EncryptionPvf(file.Data, trueLen, file.Checksum), 0, trueLen);
                                    }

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
        static HashSet<string> s_loggedExtType = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static HashSet<string> s_loggedExt = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static Dictionary<string, int> s_extCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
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
                    PvfPackFilePath = path;
                    if (VersionType == PvfVersionType.V70_85)
                    {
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

                                if (item.FileName.Split(new[] { '\\', '/' }, options: StringSplitOptions.RemoveEmptyEntries)[0].Contains("506807329_"))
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
                    }
                    if (VersionType != PvfVersionType.V70_85)
                    {
                        
                        using (var reader = new BinaryReader(File.OpenRead(path)))
                        {
                            var diffLst = new HashSet<PvfFile>();
                            var isEditedbyPu = IsEditbyPu(reader.BaseStream);

                            byte[] tempBytes = reader.ReadBytes(0x30);


                            PvfAlgorithmHelper.PvfDecrypt(tempBytes, AppSetting.Instance.pvfPackKey.HeadKey);

                            headCN = PackHeadCN.FromBytes(tempBytes);

                            PvfEntities = new List<RDAREntity>();

                            for (int i = 0; i < headCN.EntityCount; i++)
                            {
                                PvfEntities.Add(reader.ReadRDAREntity());
                            }

                            tempBytes = reader.ReadBytes((int)headCN.HashSize);

                            PvfAlgorithmHelper.PvfDecrypt(tempBytes, AppSetting.Instance.pvfPackKey.HashKey);

                            BuildHashStream(tempBytes);

                            tempBytes = reader.ReadBytes((int)headCN.StrSize);

                            BuildStringStream(tempBytes);

                            tempBytes = reader.ReadBytes((int)(8 * headCN.GroupIndexCount));

                            PvfAlgorithmHelper.PvfDecrypt(tempBytes, AppSetting.Instance.pvfPackKey.GroupWKey);

                            var compressedStream = new MemoryStream(tempBytes);

                            var reader_ = new BinaryReader(compressedStream);

                            pvfGroup = new List<RDARGroup>();

                            for (int i = 0; i < headCN.GroupIndexCount; i++)

                            {

                                pvfGroup.Add(reader_.ReadRDARGroup());

                            }

                            pvfDatas = reader.ReadBytes((int)headCN.DataSize);
                            FileList = new Dictionary<string, PvfFile>();


                            int index = 0;
                            foreach (var entry in PvfEntities)
                            {

                                //Logger.Debug("处理文件中：[" + index.ToString() + "/" + PvfEntities.Count + "]");
                                var file_full_path = "";
                                index++;
                                if (entry.PathOffset == -1)
                                {

                                    var file_path = GetStringByOffset(entry.PathOffset);
                                    var file_name = GetStringByOffset(entry.NameOffset);
                                    file_full_path = file_name;
                                }
                                else
                                {
                                    var file_path = GetStringByOffset(entry.PathOffset);
                                    var file_name = GetStringByOffset(entry.NameOffset);
                                    file_full_path = file_path + "/" + file_name;
                                }


                                var gropdata = GetGroupData(entry.GroupIndex);
                                entry.FileDataInGroup = new byte[entry.Size];
                                entry.file_full_path = file_full_path;
                                Array.Copy(gropdata, (int)entry.InnerOffset, entry.FileDataInGroup, 0, (int)entry.Size);

                                var item = new PvfFile(entry);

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
                                //Strtable.Loadstringtable();
                                if (entry.Type == 1)
                                {
                                    for (int i = 0; i < entry.FileDataInGroup.Length; i += 5)
                                    {
                                        byte type = entry.FileDataInGroup[i];
                                        switch (type)
                                        {

                                            case 3:
                                            case 5:
                                            case 6:
                                            case 7:
                                            case 8:
                                                int stroff2 = BitConverter.ToInt32(entry.FileDataInGroup, i + 1);
                                                string str2 = GetStringByOffset(stroff2);
                                                if (!Strtable.all_string_info.ContainsKey(str2))
                                                {
                                                    Strtable.all_string_info.Add(str2, (uint)stroff2);
                                                    //Strtable.AddStringItem(str2, (uint)stroff2);
                                                }
                                                break;
                                        }
                                    }
                                }
                                //if (entry.Type != 1 && entry.Type != 3) {
                                //    Logger.Error("entry.Type: "+ entry.Type + " "+ entry.file_full_path);
                                //}
                                string ext = Path.GetExtension(entry.file_full_path);
                                if (string.IsNullOrEmpty(ext))
                                    ext = "<无后缀>";
                                if (entry.Type != 1)
                                {
                                    string key = entry.Type + "|" + ext;

                                    if (s_loggedExtType.Add(key))
                                    {
                                        Logger.Error("entry.Type: " + entry.Type + " ext: " + ext + " path: " + entry.file_full_path);
                                    }
                                }
                             

                                // 统计后缀数量
                                if (s_extCount.ContainsKey(ext))
                                    s_extCount[ext]++;
                                else
                                    s_extCount[ext] = 1;

                                // 每个后缀只打印一次
                                //if (s_loggedExt.Add(ext))
                                //{
                                //    Logger.Error("entry.Type: " + entry.Type + " ext: " + ext + " path: " + entry.file_full_path);
                                //}
                                if (index % 512 == 0) {
                                    progress.Report(Utools.ProgressHelper.GetProgressNum(index, PvfEntities.Count));
                                }
                                //if (index % 5120 == 0)
                                //{
                                //    Logger.Debug("处理文件中：[" + index.ToString() + "/" + PvfEntities.Count + "]");
                                //}
                            }

                            //if (Strtable.all_string_info.ContainsKey("[name]"))
                            //{
                            //    Strtable.SetNameLable((int)Strtable.all_string_info["[name]"]);

                            //    //Strview?.InitStringData(GetFile(Config.Instance.pvfPackKey.StringLstFileName), this, EncodingType.UTF8);
                            //}





                            foreach (var hash in pvfFilePathHash)
                            {
                                var file_path = GetStringByOffset(hash.PathOffset);
                                var file_name = GetStringByOffset(hash.NameOffset);
                                if (!file_path_map.ContainsKey(file_path))
                                {
                                    file_path_map.Add(file_path, (uint)hash.PathOffset);
                                }
                                if (!file_name_map.ContainsKey(file_name))
                                {
                                    file_name_map.Add(file_name, (uint)hash.NameOffset);
                                }
                                var file_full_path = file_path + "/" + file_name;
                                hash_map.Add(file_full_path, hash);//初始化添加

                            }
                            foreach (var hash in pvfAllPathHash)
                            {
                                var file_path = GetStringByOffset(hash.PathOffset);
                                hash_unused_map.Add(file_path, hash);

                            }
                            //Task.Run(() =>
                            //{
                            //    //Strtable.Loadstringtable(GetFile("stringtable.bin").Data, OverAllEncodingType);
                            //    //Strview.InitStringData(GetFile(AppSetting.Instance.pvfPackKey.StringLstFileName), this, EncodingType.UTF8);
                            //    //ListFileTable.Init(this);
                            //});
                        }
                        progress.Report(100);
                    }
                    foreach (var kv in s_extCount.OrderByDescending(x => x.Value))
                    {
                        Logger.Debug("ext: " + kv.Key + " count: " + kv.Value);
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
                        if (VersionType != PvfVersionType.V70_85)
                        {
                            byte[] stBytes = null;
                            Strtable.Loadstringtable(stBytes, OverAllEncodingType, this);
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
                var myindex = 3;
                if (AppSetting.Instance.PvfConfig.DefaultVersionType != Models.Pvf.Enums.PvfVersionType.V70_85)
                {
                    if (sections[5].Item.Type != ScriptType.Int) {
                        myindex = 4;
                    }
                }
                int currentLen = 0;
                Dictionary<string, EquipmentPartSet> items = new();
                EquipmentPartSet equipmentPartSet = new EquipmentPartSet();
                for (int index = myindex; index < count; index++)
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
                        if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                        {
                            if (NEXT != null)
                            {
                                index += 1;
                            }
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
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < DataLen - 4; index += 5)
            {
                var type = Data[index];
                //HashSet<byte> accepted = new() { (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection, };

                if (type == (byte)AppSetting.Instance.PvfConfig.G_ScriptTypeSection)
                {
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
                //switch (type)
                //{
                //    case 5:
                //        int currentIndex = index + 1;
                //        if (BitConverter.ToInt32(Data, currentIndex) == sectionId)
                //        {
                //            for (int i = index + 5; i < DataLen - 4; i += 5)
                //            {
                //                var type2 = (ScriptType)Data[i];
                //                if (type2 == ScriptType.Section)
                //                {
                //                    return items.Count > 0;
                //                }

                //                var cmd = this.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 1));

                //                if (cmd == "[SKILL_LEVEL]")
                //                {
                //                    if (i + 15 < DataLen)
                //                    {
                //                        if (Data[i + 5] != (int)ScriptType.String) return items.Count > 0;
                //                        if (Data[i + 10] != (int)ScriptType.Int) return items.Count > 0;
                //                        if (Data[i + 15] != (int)ScriptType.Int) return items.Count > 0;

                //                        string job = this.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 6));
                //                        int skillId = BitConverter.ToInt32(Data, i + 11);
                //                        int level = BitConverter.ToInt32(Data, i + 16);
                //                        var item = new avatar_select_ability_Skill(cmd, job, skillId, level);

                //                        this.GetJobSkillName(job, skillId, out string skillName);
                //                        item.SkillName = skillName;
                //                        items.Add(item);

                //                        i += 15;
                //                    }
                //                }
                //                else
                //                {
                //                    if (i + 10 < DataLen)
                //                    {
                //                        if (Data[i + 5] != (int)ScriptType.String) return items.Count > 0;
                //                        if (Data[i + 10] != (int)ScriptType.Int) return items.Count > 0;

                //                        string addType = this.Strtable.GetStringItem(BitConverter.ToInt32(Data, i + 6));
                //                        int value = BitConverter.ToInt32(Data, i + 11);
                //                        items.Add(new avatar_select_ability(cmd, addType, value));
                //                        i += 10;
                //                    }
                //                }
                //            }
                //            return items.Count > 0;
                //        }

                //        break;
                //}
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
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < file.DataLen - 9; i += 5)
            {
                if (file.Data[i] != AppSetting.Instance.PvfConfig.G_ScriptTypeSection || BitConverter.ToInt32(file.Data, i + 1) != nameLable)
                //if (file.Data[i] != 5 || BitConverter.ToInt32(file.Data, i + 1) != nameLable)
                    continue;
                if (i < file.DataLen - 14 && file.Data[i + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeStringLinkIndex )
                //if (i < file.DataLen - 14 && file.Data[i + 5] == 9 && file.Data[i + 10] == 10)
                {
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                    {
                        if (file.Data[i + 10] == 10) {
                            return Strview.GetStrText(file.Data[i + 6], Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 11)));
                        } 
                    }
                    else {
                        var strname = Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 6));
                        int tableId = -1;
                        string key = null;
                        // 必须是 <xxx::yyy> 格式
                        if (!string.IsNullOrEmpty(strname) &&
                            strname.StartsWith("<") &&
                            strname.EndsWith(">"))
                        {
                            string inner = strname[1..^1];  // 去掉两侧 <>
                            int pos = inner.IndexOf("::", StringComparison.Ordinal);

                            if (pos > 0)
                            {
                                string idPart = inner.Substring(0, pos);
                                string keyPart = inner.Substring(pos + 2);
                                int.TryParse(idPart, out tableId);
                                key = keyPart;
                            }
                        }
                        return Strview.GetStrText(tableId, key);
                    }
                }
                if (file.Data[i + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                //if (file.Data[i + 5] == 7)
                {
                    return Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 6));
                }
            }
            return null;
        }

        private string GetItemName(HashSet<int> nameLables, PvfFile file)
        {
            for (var i = AppSetting.Instance.PvfConfig.DefaultcodeOffset; i < file.DataLen - 9; i += 5)
            {
                
                //if (file.Data[i] != 5 || !nameLables.Contains(BitConverter.ToInt32(file.Data, i + 1)))
                if (file.Data[i] != AppSetting.Instance.PvfConfig.G_ScriptTypeSection || !nameLables.Contains(BitConverter.ToInt32(file.Data, i + 1)))
                    continue;
                if (i < file.DataLen - 14 && file.Data[i + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeStringLinkIndex)
                //if (i < file.DataLen - 14 && file.Data[i + 5] == 9 && file.Data[i + 10] == 10)
                {
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                    {
                        if(file.Data[i + 10] == 10) {
                            return Strview.GetStrText(file.Data[i + 6], Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 11)));
                        }
                    }
                    else {
                        var strname = Strtable.GetStringItem(BitConverter.ToInt32(file.Data, i + 6));
                        int tableId = -1;
                        string key = null;
                        // 必须是 <xxx::yyy> 格式
                        if (!string.IsNullOrEmpty(strname) &&
                            strname.StartsWith("<") &&
                            strname.EndsWith(">"))
                        {
                            string inner = strname[1..^1];  // 去掉两侧 <>
                            int pos = inner.IndexOf("::", StringComparison.Ordinal);

                            if (pos > 0)
                            {
                                string idPart = inner.Substring(0, pos);
                                string keyPart = inner.Substring(pos + 2);
                                int.TryParse(idPart, out tableId);
                                key = keyPart;
                            }
                        }
                        return Strview.GetStrText(tableId, key);
                    }
                }
                if (file.Data[i + 5] == AppSetting.Instance.PvfConfig.G_ScriptTypeString)
                //if (file.Data[i + 5] == 7)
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
            this.InitFileEntity(file);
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
                InitFileEntity(file);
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
            if (VersionType == PvfVersionType.V70_85)
            {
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
            else {
                
                if (!file.IsType3Files) //脚本文件检测
                {
                    if (fileText.Length >= 9 && fileText.Substring(0, 9) == "#PVF_File")
                        return SaveFileAsScript(file, fileText); //保存为脚本文件

                    var dr = Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveAsScript")) == DevExpress.Mvvm.MessageResult.Yes;
                    return !dr ? SaveFileAsTextFile(file, fileText, encoding.Value) : SaveFileAsScript(file, fileText);
                }
                else {
                    return SaveFileAsTextFile(file, fileText, encoding.Value);
                }

                   
            }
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
            var bytes = new ScriptFileCompilerOl(this).Compile(file, fileText);
            if (bytes != null)
            {
                file.WriteFileData(bytes);
                if (file.FileType == PvfFileType.lst)
                {
                    //nstring.lst有更改时应刷新
                    if (file.FileName == AppSetting.Instance.PvfConfig.StringLstFileName)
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
            if (VersionType == PvfVersionType.V70_85)
            {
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
            else {
                if (file.IsType3Files)
                {
                    encoding = EncodingType.Unicode;
                }
                switch (encoding)
                {
                    case EncodingType.TW:
                        fileText = ChineseHelper.ToTraditional(fileText);
                        if (file.IsType3Files)
                        {
                            var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                            file.WriteFileData(bytesTW);
                        }

                        else
                        {
                            var bytesTW = new ScriptFileCompilerOl(this).Compile(file, fileText);
                            if (bytesTW != null)
                                //var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                                file.WriteFileData(bytesTW);
                        }
                        break;
                    case EncodingType.CN:
                        if (file.IsType3Files)
                        {
                            var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                            file.WriteFileData(bytesTW);
                        }

                        else
                        {
                            var bytesTW = new ScriptFileCompilerOl(this).Compile(file, fileText);
                            if (bytesTW != null)
                                //var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                                file.WriteFileData(bytesTW);
                        }
                        break;
                    case EncodingType.KR:
                        break;
                    case EncodingType.JP:
                        break;
                    case EncodingType.UTF8:
                        // if (Config.Instance.EditorConvertTraditionalChinese)
                        //     fileText = ChineseHelper.ToTraditional(fileText);
                        if (file.IsType3Files)
                        {
                            var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                            file.WriteFileData(bytesTW);
                        }

                        else
                        {
                            var bytesTW = new ScriptFileCompilerOl(this).Compile(file, fileText);
                            if (bytesTW != null)
                                //var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                                file.WriteFileData(bytesTW);
                        }
                        break;
                    case EncodingType.Unicode:
                        if (file.IsType3Files)
                        {
                            var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                            file.WriteFileData(bytesTW);
                        }

                        else
                        {
                            var bytesTW = new ScriptFileCompilerOl(this).Compile(file, fileText);
                            if (bytesTW != null)
                                //var bytesTW = Encoding.GetEncoding((int)encoding).GetBytes(fileText);
                                file.WriteFileData(bytesTW);
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(encoding), encoding, null);
                }

                //var bytesC = Encoding.GetEncoding((int) encoding).GetBytes(fileText);
                //file.WriteFileData(bytesC);

                if (file.FileName.IndexOf(".str", StringComparison.OrdinalIgnoreCase) > 0) //reload Str
                    this.Strview.ReloadstrFile(file.FileName, fileText, this);
                return true;
            }
            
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
            Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportError"), fileName));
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
            var result = this.ImportUpdateFile(file, stream, filePath, compileScript, compileBinaryAni, convertChinese);
            if (result)
            {
                filePath = file.FileName;
                lock (this)
                {
                    this.InitFileEntity(file);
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
                        while (GetFile(newName) != null) newName = "(copy)" + newName;
                        obj.Rename(newName);
                        FileList.Remove(path);
                        this.InitFileEntity(obj);
                        FileList.Add(newName, obj);
                        name = newName;
                        
                    }
                    else
                    {
                        var obj = GetFile(path);
                        if (obj == null) return null;
                        var newName = newPath + obj.ShortName;
                        var newFile = new PvfFile();
                        while (GetFile(newName) != null) newName = "(copy)" + newName;
                        newFile.InitNewCopyFile(obj.Data, newName);
                        this.InitFileEntity(newFile);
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
                            while (GetFile(newName) != null) newName = "(copy)" + newName;
                            FileList.Remove(x.FileName);
                            x.Rename(newName);
                            lst.Add(newName);
                            this.InitFileEntity(x);
                            FileList.Add(newName, x);
                         
                        }
                    else
                        foreach (var x in GetFileObjs(path))
                        {
                            var newName = string.Concat(newPath, x.FileName.Remove(0, delPath));
                            while (GetFile(newName) != null) newName = "(copy)" + newName;
                            var newFile = new PvfFile();
                            newFile.InitNewCopyFile(x.Data, newName);
                            lst.Add(newFile.FileName);
                            this.InitFileEntity(newFile);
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
            var testfile = new PvfFile(testPath);
            this.InitFileEntity(testfile);
            this.FileList.Add(testPath, testfile);
            this.SaveFileText(testPath, "//测试文件，请删除\r\n//Test file, please delete\r\n//테스트 파일, 삭제해 주세요\r\n//テストファイル、削除してください");

            string stringBin = "stringtable.bin";
            var stringfile = new PvfFile(stringBin);
            this.InitFileEntity(stringfile);
            this.FileList.Add(stringBin, stringfile);
            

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
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
            {
                notDelFiles.Add("list/equipment.lst");
                notDelFiles.Add("string/equipment.kor.str");
            }
            else
            {
                notDelFiles.Add("equipment/equipment.lst");
                notDelFiles.Add("equipment/equipment.kor.str");
            }
         
            foreach (var item in equFiles)
            {
                var itemCode = item.ItemCode;
                if (itemCode != null)
                {
                    notDelFiles.Add(item.FileName);
                }
            }
            var stkFiles = this.GetFileObjs("stackable");
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
            {
                notDelFiles.Add("string/stackable.kor.str");
                notDelFiles.Add("list/stackable.lst");
            }
            else {
                notDelFiles.Add("stackable/stackable.kor.str");
                notDelFiles.Add("stackable/stackable.lst");
            }
               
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
            notDelFiles.Add(AppSetting.Instance.PvfConfig.StringLstFileName);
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