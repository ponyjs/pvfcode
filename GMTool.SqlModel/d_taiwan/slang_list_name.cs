using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///禁止取的名字
    ///</summary>
    [SugarTable("slang_list_name")]
    public partial class slang_list_name
    {
        public slang_list_name()
        {
        }

        [SugarColumn(IsPrimaryKey = true)]
        public string slang
        {
            get; set;
        }

        [SugarColumn(IsIgnore = true)]
        public string GridName
        {
            get
            {
                return Utools.StrConvert.Convert(Utools.CodingHelper.Latin1ToGbkNew(slang), Utools.StrConvert.ConvertType.ToSimplified);
            }
        }

        public void SetValue(string value)
        {
            slang = Utools.StrConvert.Convert(value, Utools.StrConvert.ConvertType.ToTraditional);
        }
    }
}