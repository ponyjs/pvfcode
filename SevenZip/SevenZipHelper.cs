using PvfCode.Dot;
using System;
using System.IO;
using System.Linq;

namespace SevenZip
{
    /// <summary>
    ///
    /// </summary>
    public class SevenZipHelper
    {
        /// <summary>
        /// 获取7Z文件内指定的文件内容
        /// </summary>
        /// <param name="zipFilePath"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static ResultData<byte[]> Get7zipFileBytes(string zipFilePath, string filePath)
        {
            ResultData<byte[]> re = new ResultData<byte[]>();
            try
            {
                using (SevenZipExtractor extr = new SevenZipExtractor(zipFilePath))
                {
                    var arr = extr.ArchiveFileData.ToList();

                    var items = arr.Where(it => it.FileName == filePath);
                    if (items == null)
                    {
                        re.Msg = "压缩包内未能找到：" + filePath; return re;
                    }

                    var item = items.First();

                    using (var mem = new MemoryStream())
                    {
                        extr.ExtractFile(item.Index, mem);
                        re.Data = mem.ToArray();
                        //return re;
                    }
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }
    }
}