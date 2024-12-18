using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.SqlModel.taiwan_cain_auction_gold
{
    [Serializable()]
    public class auction_main
    {
        /// <summary>
        ///
        /// </summary>
        public auction_main()
        {
        }

        /// <summary>
        /// 上架时间文本
        /// </summary>
        [Display(Name = "上架时间")]
        [SugarColumn(IsIgnore = true)]
        public string OccTimeStr
        { get { return occ_time.ToString("yyyy-MM-dd HH:mm:ss"); } }

        /// <summary>
        /// 上架时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime occ_time { get; set; }

        ///// <summary>
        ///// 下架时间文本
        ///// </summary>
        //[Display(Name = "下架时间")]
        //[SugarColumn(IsIgnore = true)]
        //public string expire_timeSt
        //{ get { return Utools.StrHelper.TimeStampToDateTime(expire_time).ToString("yyyy-MM-dd HH:mm:ss"); } }

        /// <summary>
        /// 下架时间 1591902826格式
        /// </summary>
        public int expire_time { get; set; }

        /// <summary>
        /// 上架者CID
        /// </summary>
        public int owner_id { get; set; }

        private string _owner_name { get; set; }

        /// <summary>
        /// 上架者名称
        /// </summary>
        [Display(Name = "上架人")]
        [SugarColumn(IsNullable = true)]
        public string owner_name
        {
            get
            {
                // return _owner_name;
                return Utools.StrConvert.Convert(Utools.CodingHelper.Latin1ToGbkNew(_owner_name), Utools.StrConvert.ConvertType.ToSimplified);
            }
            set { _owner_name = value; }
        }

        /// <summary>
        /// 上架时 CID+0999
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string owner_nexon_id { get; set; }

        /// <summary>
        /// 上架时 值为-1
        /// </summary>
        public int buyer_id { get; set; }

        /// <summary>
        /// 上架时保持空字符串即可
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string buyer_name { get; set; }

        /// <summary>
        /// 上架时保持-1
        /// </summary>
        public long price { get; set; }

        /// <summary>
        /// 总价格
        /// </summary>
        [Display(Name = "总价")]
        public long instant_price { get; set; }

        /// <summary>
        /// 封装 如果是装被那肯定是封装咯
        /// </summary>
        public bool seal_flag { get; set; }

        //[SugarColumn(IsIgnore = true)]
        //[Display(Name = "物品名称")]
        //public string ItemName
        //{
        //    get
        //    {
        //        return AppCore.GMToolGameData.GetItemName(this.item_id);
        //    }
        //}

        /// <summary>
        /// 道具代码
        /// </summary>
        [Display(Name = "物品代码")]
        public int item_id { get; set; }

        private int _add_info;

        /// <summary>
        /// 道具数量
        /// </summary>
        [Display(Name = "数量")]
        public int add_info
        {
            get
            {
                return _add_info;
            }
            set { _add_info = value; }
        }

        /// <summary>
        /// 强化
        /// </summary>
        [Display(Name = "强化")]
        public int upgrade { get; set; }

        /// <summary>
        /// 红字类型
        /// </summary>
        [Display(Name = "红字类型")]
        public Enums.Amplify_optionStyle amplify_option { get; set; }

        /// <summary>
        /// 红字数值
        /// </summary>
        [Display(Name = "红字数值")]
        public int amplify_value { get; set; }

        /// <summary>
        /// 上架时保持0即可
        /// </summary>
        public int seal_cnt { get; set; }

        /// <summary>
        /// 耐久
        /// </summary>
        [Display(Name = "耐久")]
        public int endurance { get; set; }

        /// <summary>
        /// 上架时保持0
        /// </summary>
        public int extend_info { get; set; }

        /// <summary>
        /// 单价
        /// </summary>
        [Display(Name = "单价")]
        public int unit_price { get; set; }

        /// <summary>
        /// 锻造等级
        /// </summary>
        [Display(Name = "锻造等级")]
        public int seperate_upgrade { get; set; }
    }

    /// <summary>
    /// 拍卖行商品模板
    /// </summary>
    [Serializable()]
    [SugarTable("auction_main")]
    public class AuctionMain_GMTool : auction_main
    {
        /// <summary>
        /// 拍卖ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int auction_id { get; set; }
    }

    /// <summary>
    /// 拍卖行商品
    /// </summary>
    [Serializable()]
    [SugarTable("auction_main")]
    public class AuctionMain : auction_main
    {
        /// <summary>
        /// 拍卖ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]
        public int auction_id { get; set; }
    }
}