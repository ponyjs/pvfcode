using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels
{
    public abstract class ItemCodeHoverInfoBase
    {
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 要求父节点匹配
        /// </summary>
        public string? ParentSectionName { get; set; }

        /// <summary>
        /// LST文件列表 这里你看怎么方便怎么写 我解析就行了。
        /// </summary>
        public List<string> LstFileNames { get; set; }

        /// <summary>
        /// 索引位置集合
        /// </summary>
        public List<int>? IndexList { get; set; }

        /// <summary>
        /// 忽略代码集合
        /// </summary>
        public List<int>? IgnoreItemCodeList { get; set; }

        /// <summary>
        /// 验证节点内容
        /// </summary>
        public List<KeyValuePair<string, ValidationSectionData>> ValidationSectionList { get; set; }

        public abstract ItemCodeHoverInfoBase Get(int index, int itemCode);

        /// <summary>
        /// 创建XML子节点
        /// </summary>
        /// <param name="item"></param>
        /// <param name="doc"></param>
        /// <param name="file"></param>
        public abstract void CreateXmlElement(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file);

        public abstract XmlNode CreateXml(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file);

        /// <summary>
        /// 验证数据是否一致
        /// </summary>
        /// <param name="item"></param>
        /// <param name="doc"></param>
        /// <param name="file"></param>
        /// <param name="item2"></param>
        /// <returns></returns>
        public bool EqualsData(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file, KeyValuePair<string, ItemCodeHoverInfoBase> item2)
        {
            var xml = CreateXml(item, doc, file);
            var xml2 = CreateXml(item2, doc, file);
            return xml.InnerXml == xml2.InnerXml;
        }
    }
}