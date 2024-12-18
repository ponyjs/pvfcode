using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("taiwan_cain.charac_stat")]
    public partial class charac_stat
    {
        public charac_stat()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public int charac_no { get; set; }

        /// <summary>
        /// 所在城镇
        /// </summary>
        public int village { get; set; }

        /// <summary>
        /// 疲劳 没搞清干嘛的
        /// </summary>
        public int fatigue { get; set; }

        /// <summary>
        ///已使用疲劳
        /// </summary>
        public int used_fatigue { get; set; }

        /// <summary>
        /// 减少即为加疲劳 不能低于0
        /// </summary>
        public int premium_fatigue { get; set; }

        public void AddPremium(int addNumber)
        {
            var result = premium_fatigue - addNumber;
            if (result < 0)
            {
                result = 0;
            }
            premium_fatigue = result;
        }

        public long trade_gold_total { get; set; }

        private string _characName;

        public DateTime last_play_time { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CharacName
        {
            get { return Utools.CodingHelper.Latin1ToGbkNew(_characName); }
            set { _characName = value; }
        }
    }
}