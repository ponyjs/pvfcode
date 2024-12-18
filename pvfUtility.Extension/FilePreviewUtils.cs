using pvfUtility.Extension.Models;
using PvfUtility.Extension.Base.Abstract;
using PvfUtility.Extension.Base.Models;
using PvfUtility.Extension.Base.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.Extension
{
    public class FilePreviewUtils : FilePreviewUtilsBase
    {
        /// <summary>
        /// 获取文件预览数据
        /// </summary>
        public override ResultDataExtension<IFilePreviewData> DocumentTextChanged(string newFileText, FileTypeExtension fileType)
        {
            //判断文件类型是否需要加载预览页面 若不需要则返回 Status = 0
            switch (fileType)
            {
                case FileTypeExtension.ani:
                case FileTypeExtension.未知:
                case FileTypeExtension.str:
                case FileTypeExtension.txt:
                    return new ResultDataExtension<IFilePreviewData>() { Status = 0 };
            }
            if (string.IsNullOrEmpty(newFileText))
                return new ResultDataExtension<IFilePreviewData>() { Status = 0 };

            //处理newFileText文本 将其转换为预览数据

            //按行分割文本 或你可以使用其他方法进行分割
            //或你可以使用正则表达式来进行处理都行 看你怎么做方便
            string[] arr = newFileText.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            foreach (string str in arr)
            {
            }

            FilePreviewData filePreviewData = new FilePreviewData()
            {
                UsableJob = UsableJobTypeEx.圣职者
            };

            //需要预览 Status = 1 并赋值 Data = filePreviewData;
            return new ResultDataExtension<IFilePreviewData>
            {
                Status = 1,
                Data = filePreviewData
            };
        }
    }
}