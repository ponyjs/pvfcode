using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Utools
{
    public static class BytesHelper
    {
        public static Stream BytesToStream(this byte[] bytes)
        {
            Stream stream = new MemoryStream(bytes);

            return stream;
        }

        public static bool EqualBytes(this byte[] bytes1, byte[] bytes2)
        {
            var v1IsNull = bytes1 == null;
            var v2IsNull = bytes2 == null;
            if (v1IsNull == v2IsNull) return true;
            if (v1IsNull || v2IsNull) return false;

            if (bytes1.Length != bytes2.Length) return false;

            for (int i = 0; i < bytes1.Length; i++)
            {
                if (bytes1[i] != bytes2[i])
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 将流转换为字节数组  .NET5才可以使用AsMemory
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static async Task<byte[]> TreamToBytes(this Stream stream)
        {
            byte[] bytes = new byte[stream.Length];
            await stream.ReadAsync(bytes.AsMemory(0, bytes.Length));
            stream.Close();
            await stream.DisposeAsync();
            return bytes;
        }

        /// <summary>
        /// Stream转 bytes
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static byte[] ToByteArray(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            using (var ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }

        //压缩字节
        //1.创建压缩的数据流
        //2.设定compressStream为存放被压缩的文件流,并设定为压缩模式
        //3.将需要压缩的字节写到被压缩的文件流
        public static byte[] CompressBytes(this byte[] bytes)
        {
            using MemoryStream compressStream = new MemoryStream();
            using (var zipStream = new System.IO.Compression.GZipStream(compressStream, System.IO.Compression.CompressionMode.Compress))
                zipStream.Write(bytes, 0, bytes.Length);
            return compressStream.ToArray();
        }

        //解压缩字节
        //1.创建被压缩的数据流
        //2.创建zipStream对象，并传入解压的文件流
        //3.创建目标流
        //4.zipStream拷贝到目标流
        //5.返回目标流输出字节
        public static byte[] Decompress(this byte[] bytes)
        {
            using var compressStream = new MemoryStream(bytes);
            using var zipStream = new System.IO.Compression.GZipStream(compressStream, System.IO.Compression.CompressionMode.Decompress);
            using var resultStream = new MemoryStream();
            zipStream.CopyTo(resultStream);
            return resultStream.ToArray();
        }

        /// <summary>
        /// 将 Stream 转成 byte[]
        /// </summary>
        public static byte[] StreamToBytes(Stream stream)
        {
            byte[] bytes = new byte[stream.Length];
            stream.Read(bytes, 0, bytes.Length);

            // 设置当前流的位置为流的开始
            stream.Seek(0, SeekOrigin.Begin);
            return bytes;
        }

        public static byte[] StringToBytes(string str)
        {
            return string.IsNullOrEmpty(str) ? null : System.Text.Encoding.UTF8.GetBytes(str);
        }

        public static Stream StringToStream(string str)
        {
            return BytesToStream(StringToBytes(str));
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string BytesToString(byte[] bytes)
        {
            if (bytes == null)
            {
                return string.Empty;
            }
            return System.Text.Encoding.Default.GetString(bytes);
        }

        /// <summary>
        /// Bytes转 base64图片
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static string BytesToBase64Img(this byte[] bytes)
        {
            try
            {
                var base64 = Convert.ToBase64String(bytes);
                return "data:image/jpeg;base64," + base64;
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 将一个数组按固定大小分割
        /// </summary>
        /// <param name="ary"></param>
        /// <param name="subSize">数组长度</param>
        /// <returns></returns>
        public static List<byte[]> SplitAry(byte[] ary, int subSize)
        {
            int count = ary.Length % subSize == 0 ? ary.Length / subSize : ary.Length / subSize + 1;
            List<byte[]> subAryList = new List<byte[]>();
            for (int i = 0; i < count; i++)
            {
                int index = i * subSize;
                byte[] subary = ary.Skip(index).Take(subSize).ToArray();
                subAryList.Add(subary);
            }
            return subAryList;
        }

        /// <summary>
        /// 将byte[]转换成int
        /// </summary>
        /// <param name="data">需要转换成整数的byte数组</param>
        public static int BytesToInt32(byte[] data)
        {
            //如果传入的字节数组长度小于4,则返回0
            if (data.Length < 4)
            {
                return 0;
            }

            //定义要返回的整数
            int num = 0;

            //如果传入的字节数组长度大于4,需要进行处理
            if (data.Length >= 4)
            {
                //创建一个临时缓冲区
                byte[] tempBuffer = new byte[4];

                //将传入的字节数组的前4个字节复制到临时缓冲区
                Buffer.BlockCopy(data, 0, tempBuffer, 0, 4);

                //将临时缓冲区的值转换成整数，并赋给num
                num = BitConverter.ToInt32(tempBuffer, 0);
            }

            //返回整数
            return num;
        }
    }
}