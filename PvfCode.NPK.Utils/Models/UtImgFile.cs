using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.Models
{
    [JsonObject(MemberSerialization.OptOut)]

    public class UtImgFileTemp : UtImgFile
    {
        [JsonIgnore]

        public int? Offset { get; }

        public UtImgFileTemp(int offset, int fileNameId) : base(fileNameId)
        {
            this.Offset = offset;
        }
    }

    public class UtImgFile
    {
        public int Count { get; set; }

        //public string NpkFileName { get; set; }

        /// <summary>
        /// 文件名称编号 不储存字符串 节省内存
        /// </summary>
        public int FileNameId { get; }

        public UtImgFile(int fileNameId)
        {
            this.FileNameId = fileNameId;
        }
    }
}