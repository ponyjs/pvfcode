using PvfCode.Dot.Desktop.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 商店数据
    /// </summary>
    public class StoreListDto : StoreListRes
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string NickName { get; set; }

        public int DownLoadNumber { get; set; }

        public string Avatar { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Create { get; set; }

        /// <summary>
        /// 更新世间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        public T ToData<T>()
        {
            return Utools.ObjectConversion.JsonToObject<T>(this.Data.ToString());
        }
    }
}