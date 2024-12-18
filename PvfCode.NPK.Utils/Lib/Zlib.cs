using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

//using ZLibNet;

namespace PvfCode.NPK.Utils.Lib
{
    /// <summary>
    ///     FreeImage图片处理库封装
    /// </summary>
    public static class Zlib
    {
        /// <summary>
        ///     zlib压缩
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] Compress(byte[] data)
        {
            var size = (int)(data.LongLength * 1.001 + 12); //缓冲长度
            var target = new byte[size];

            Compress(target, ref size, data, data.Length);

            var temp = new byte[size];
            Buffer.BlockCopy(target, 0, temp, 0, size);
            return temp;
        }

        /// <summary>
        ///     zlib解压缩
        /// </summary>
        /// <param name="data"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static byte[] Decompress(byte[] data, int size)
        {
            return Ionic.Zlib.ZlibStream.UncompressBuffer(data);
            //var target = new byte[size];
            //Decompress(target, ref size, data, data.Length);
            //return target;
        }

        ////解压缩字节
        ////1.创建被压缩的数据流
        ////2.创建zipStream对象，并传入解压的文件流
        ////3.创建目标流
        ////4.zipStream拷贝到目标流
        ////5.返回目标流输出字节
        ///// <summary>
        ///// 解压缩字节
        ///// </summary>
        ///// <param name="bytes"></param>
        ///// <returns></returns>
        //public static byte[] Decompress(byte[] bytes, int? size = null)
        //{
        //    using (var compressStream = new MemoryStream(bytes))
        //    {
        //        using (var zipStream = new GZipStream(compressStream, CompressionMode.Decompress))
        //        {
        //            using (var resultStream = new MemoryStream())
        //            {
        //                zipStream.CopyTo(resultStream);
        //                zipStream.Dispose();
        //                compressStream.Dispose();
        //                // zipStream.Close();
        //                return resultStream.ToArray();
        //            }
        //        }
        //    }
        //}

        [DllImport("zlib64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "compress")]
        private static extern int Compress([In][Out] byte[] dest, ref int destLen, byte[] source, int sourceLen);

        [DllImport("zlib64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "uncompress")]
        private static extern int Decompress([In][Out] byte[] dest, ref int destLen, byte[] source, int sourceLen);
    }
}