using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.Models.Enums
{
    /// <summary>
    ///     压缩类型
    /// </summary>
    public enum CompressMode
    {
        ZLIB = 0x06,
        NONE = 0x05,
        DDS_ZLIB = 0x07,
        UNKNOWN = 0x01
    }
}