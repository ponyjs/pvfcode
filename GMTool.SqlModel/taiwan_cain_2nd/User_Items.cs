using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_2nd
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("taiwan_cain_2nd.user_items")]
    public partial class User_Items
    {
        public User_Items()
        {
        }

        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ui_id { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int charac_no { get; set; }

        /// <summary>
        /// 位置？
        /// </summary>
        public int slot { get; set; }

        /// <summary>
        ///物品ID
        /// </summary>
        public int it_id { get; set; }

        /// <summary>
        ///到期时间
        /// </summary>
        public DateTime expire_date { get; set; }

        /// <summary>
        ///从哪里获得？
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int obtain_from { get; set; }

        /// <summary>
        ///时装注册日期 自动设置时间 无须赋值
        /// </summary>
        [SugarColumn(InsertServerTime = true)]
        public DateTime reg_date { get; set; }

        ///// <summary>
        ///// 机构\编号
        ///// </summary>
        //public string ipg_agency_no { get; set; }

        /// <summary>
        /// 能力 干嘛的暂时未知
        /// </summary>
        public byte ability_no { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int stat { get; set; }

        /// <summary>
        /// 清除ID？
        /// </summary>
        public int clear_avatar_id { get; set; }

        ///// <summary>
        ///// ipg机构编号
        ///// </summary>
        //public string to_ipg_agency_no { get; set; }

        /// <summary>
        /// 不知道干嘛的时间
        /// </summary>
        public DateTime m_time { get; set; }

        /// <summary>
        /// 时装潜能
        /// </summary>
        public short hidden_option { get; set; }

        /// <summary>
        /// 标志 耐久性？
        /// </summary>
        public short emblem_endurance { get; set; }

        ///// <summary>
        ///// 宝石插座
        ///// </summary>
        //public byte[] jewel_socket { get; set; }

        /// <summary>
        /// 物品\锁定\钥匙
        /// </summary>
        public byte item_lock_key { get; set; }

        /// <summary>
        /// 这个好像是 染色剂？
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int color1 { get; set; }

        /// <summary>
        /// 这个好像是 染色剂？
        /// </summary>

        [SugarColumn(IsNullable = true)]
        public int color2 { get; set; }

        /// <summary>
        /// 贸易限制
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int trade_restrict { get; set; }
    }

    /// <summary>
    /// 时装批量发送表 不能拥有自增列
    /// </summary>
    [SugarTable("taiwan_cain_2nd.user_items")]
    public partial class User_ItemsArray
    {
        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]
        public int ui_id { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int charac_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int slot { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int it_id { get; set; }

        /// <summary>
        ///
        /// </summary>
        public DateTime expire_date { get; set; }

        /// <summary>
        ///
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int obtain_from { get; set; }

        /// <summary>
        ///
        /// </summary>
        public DateTime reg_date { get; set; }

        //[SugarColumn(IsNullable = true)]
        //public string ipg_agency_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte ability_no { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int stat { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int clear_avatar_id { get; set; }

        //[SugarColumn(IsNullable = true)]
        //public string to_ipg_agency_no { get; set; }

        public DateTime m_time { get; set; }

        public short hidden_option { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        // public byte[] jewel_socket { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte item_lock_key { get; set; }
    }
}