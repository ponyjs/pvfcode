using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("event_hinamatsuri_cnt")]
    public partial class event_hinamatsuri_cnt
    {
        public event_hinamatsuri_cnt()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int cnt { get; set; }
    }
}