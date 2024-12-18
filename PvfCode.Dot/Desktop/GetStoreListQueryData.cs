using PvfCode.Dot.Desktop.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 获取商店列表数据 查询参数
    /// </summary>
    public class GetStoreListQueryData : ModelBase
    {
        private string _Keyword;

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string Keyword
        {
            get { return _Keyword; }
            set { _Keyword = value; this.DoNotify(nameof(Keyword)); }
        }

        private StoreType _Type;

        /// <summary>
        /// 商店数据类型
        /// </summary>
        public StoreType Type
        {
            get { return _Type; }
            set { _Type = value; this.DoNotify(nameof(Type));
                StoreTypeChanged?.Invoke(value);
            }
        }
        public delegate void StoreTypeChangedDelegate(StoreType storeType);
        public event StoreTypeChangedDelegate StoreTypeChanged;
    }
}