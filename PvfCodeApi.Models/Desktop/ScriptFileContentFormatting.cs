using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Models.Desktop
{
    public class ScriptFileContentFormatting : BaseId
    {
        public int UserId { get; set; }

        [SugarColumn(ColumnDataType = "LongText")]
        public string XML { get; set; }

        public DateTime UploadTime { get; set; }
    }
}