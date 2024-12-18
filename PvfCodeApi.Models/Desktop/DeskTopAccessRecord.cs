using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// pvfUtility桌面端访问记录
    /// </summary>
    [SugarTable("aesktop_access_record", "pvfUtility桌面端访问记录")]
    public class DeskTopAccessRecord : BaseId
    {
        public int UseId { get; set; }

        public DateTime Create { get; set; }

        [SugarColumn(IsNullable = true)]
        public string? Mac { get; set; }

        [SugarColumn(IsNullable = true)]
        public string? IP { get; set; }
    }
}