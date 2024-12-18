using System;
using System.Linq;
using System.Text;
using GMTool.SqlModel.Enums;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_2nd
{
    /// <summary>
    /// 宠物表 单线程或其查询备份等调用
    /// </summary>
    [SugarTable("taiwan_cain_2nd.creature_items")]
    public class Creature_Items
    {
        public Creature_Items()
        {
        }

        /// <summary>
        /// 宠物编号
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ui_id { get; set; }

        public int charac_no { get; set; }

        /// <summary>
        /// 位置？
        /// </summary>
        public byte slot { get; set; }

        /// <summary>
        /// 宠物ID
        /// </summary>
        public int it_id { get; set; }

        /// <summary>
        /// 宠物注册日期 自动设置 无须赋值
        /// </summary>
        [SugarColumn(InsertServerTime = true)]
        public DateTime reg_date { get; set; }

        /// <summary>
        /// 胃 食欲 欲望
        /// </summary>
        public int stomach { get; set; }

        /// <summary>
        /// 经验
        /// </summary>
        public int exp { get; set; }

        /// <summary>
        /// 耐力 应该是指宠物的肚子有几成饱
        /// </summary>
        public byte endurance { get; set; }

        /// <summary>
        /// 宠物类型
        /// </summary>
        public Creature_ItemsStyle creature_type { get; set; }

        /// <summary>
        /// 不收费\免费
        /// </summary>
        public byte no_charge { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public bool stat { get; set; }

        /// <summary>
        /// 物品锁
        /// </summary>
        public byte item_lock_key { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime expire_date { get; set; }

        /// <summary>
        /// 删除日期
        /// </summary>
        public DateTime delete_date { get; set; }
    }

    /// <summary>
    /// 宠物表 批量发送时调用 不能拥有自增列
    /// </summary>
    [SugarTable("taiwan_cain_2nd.creature_items")]
    public class Creature_ItemsArray
    {
        public Creature_ItemsArray()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = false)]
        public int ui_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int charac_no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte slot { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int it_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0000-00-00 00:00:00
        /// Nullable:False
        /// </summary>
        public DateTime reg_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int stomach { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public int exp { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte endurance { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public Creature_ItemsStyle creature_type { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte no_charge { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public bool stat { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:False
        /// </summary>
        public byte item_lock_key { get; set; }

        /// <summary>
        /// Desc:
        /// Default:9999-12-31 23:59:59
        /// Nullable:False
        /// </summary>
        public DateTime expire_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:9999-12-31 23:59:59
        /// Nullable:False
        /// </summary>
        public DateTime delete_date { get; set; }
    }
}