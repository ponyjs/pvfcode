using PvfCode.Dot.Desktop.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 商店请求保存数据
    /// </summary>
    public class StoreListRes : ModelBase, ICloneable
    {
        /// <summary>
        /// 商店类型
        /// </summary>
        private StoreType _Type;

        public StoreType Type
        {
            get { return _Type; }
            set { _Type = value; this.DoNotify(nameof(Type)); }
        }

        /// <summary>
        /// 宏类型
        /// </summary>
        public MacroType? MacroType { get; set; }

        private string _Title;

        public string Title
        {
            get { return _Title; }
            set { _Title = value; this.DoNotify(nameof(Title)); }
        }

        /// <summary>
        /// 数据 Json
        /// </summary>
        public object Data { get; set; }

        private string _Description;

        public string Description
        {
            get { return _Description; }
            set { _Description = value; this.DoNotify(nameof(Description)); }
        }

        private string _DetailedInstructions;

        public string DetailedInstructions
        {
            get
            {
                if (string.IsNullOrEmpty(_DetailedInstructions))
                {
                    _DetailedInstructions = "//您的书签详细说明\r\n//为鼓励作者共享 该处允许适当投放广告";
                }
                return _DetailedInstructions;
            }
            set
            {
                _DetailedInstructions = value;
                this.DoNotify(nameof(DetailedInstructions));
            }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public StoreListRes CloneData()
        {
            return (StoreListRes)this.Clone();
        }

        public StoreListRes CloneData(object data)
        {
            var newData = (StoreListRes)this.Clone();
            newData.Data = data;
            return newData;
        }
    }
}