using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Services.PvfParsingNew
{
    public class WebApiFileRootSectionData
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string? SectionName { get; set; }

        public string? EndSectionName
        {
            get
            {
                if (!HasEndSection ||  string.IsNullOrEmpty(SectionName)) return null;
                return SectionName.Insert(1, "/");
            }
        }
        /// <summary>
        /// 数据类型
        /// </summary>
        public ScriptType DataType { get; set; }

        /// <summary>
        /// 是否为标签
        /// </summary>
        public bool IsSection
        {
            get
            {
                return this.DataType == ScriptType.Section;
            }
        }

        /// <summary>
        /// 是否具有结束标签
        /// </summary>
        public bool HasEndSection { get; set; }
    }

    public class WebApiFileData
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string? SectionName { get; set; }

        /// <summary>
        /// 是否为标签
        /// </summary>
        public bool IsSection
        {
            get
            {
                return this.DataType == ScriptType.Section;
            }
        }

        /// <summary>
        /// 是否具有结束标签
        /// </summary>
        public bool HasEndSection { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        public ScriptType DataType { get; set; }

        /// <summary>
        /// 数据值
        /// </summary>
        public object Value { get; set; }

        private List<WebApiFileData> _Children;

        /// <summary>
        /// 当数据类型为:Section  (IsSection=True) 时 标签内的数据存放在此处 若标签内还有子标签也会存放在此处
        /// </summary>
        public List<WebApiFileData> Children
        {
            get
            {
                if (_Children == null)
                {
                    _Children = new List<WebApiFileData>();
                }
                return _Children;
            }
            set
            {
                _Children = value;
            }
        }
    }
}