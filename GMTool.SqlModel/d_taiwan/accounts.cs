using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    [SugarTable("d_taiwan.accounts")]
    public partial class accounts
    {
        public accounts()
        {
        }

        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public virtual int UID { get; set; }

        public virtual string accountname { get; set; }

        public virtual string password { get; set; }
    }
}