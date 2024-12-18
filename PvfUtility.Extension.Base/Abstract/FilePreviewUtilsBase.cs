using PvfUtility.Extension.Base.Models;
using PvfUtility.Extension.Base.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfUtility.Extension.Base.Abstract
{
    public abstract class FilePreviewUtilsBase
    {
        /// <summary>
        /// 当文件更改时返回 若发生错误请赋值 Msg=错误信息 Status=1为显示预览 0不显示预览
        /// </summary>
        /// <param name="newFileText"></param>
        /// <param name="fileType"></param>
        public abstract ResultDataExtension<IFilePreviewData> DocumentTextChanged(string newFileText, FileTypeExtension fileType);
    }
}