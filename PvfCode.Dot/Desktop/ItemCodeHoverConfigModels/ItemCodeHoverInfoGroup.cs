using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels
{
    public class ItemCodeHoverInfoGroup : ItemCodeHoverInfoBase
    {
        /// <summary>
        /// 分组数据 例如  index1=物品代码 index2=任务ID
        /// </summary>
        public Dictionary<int, ItemCodeHoverInfoBase> ChildNodes { get; set; }

        public override ItemCodeHoverInfoBase Get(int index, int itemCode)
        {
            if (this.ChildNodes == null || !this.ChildNodes.Any())
            {
                return null;
            }

            if (this.IgnoreItemCodeList != null)
            {
                //忽略代码
                if (this.IgnoreItemCodeList.Contains(itemCode))
                {
                    return null;
                }
            }

            if (this.ChildNodes.TryGetValue(index, out var val))
            {
                if (val.IgnoreItemCodeList!= null)
                {
                    //忽略代码
                    if (val.IgnoreItemCodeList.Contains(itemCode))
                    {
                        return null;
                    }
                }
                return val;
            }
            return null;
        }

        public override void CreateXmlElement(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file)
        {
            CreateXml(item, doc, file);
        }

        public override XmlNode CreateXml(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file)
        {
            var val = doc.CreateElement("SectionGroup");
            val.SetAttribute("SectionName", item.Key);

            foreach (var childItem in this.ChildNodes)
            {
                var index = doc.CreateElement("Index");
                if (childItem.Value.IndexList != null && childItem.Value.IndexList.Count > 0)
                {
                    index.SetAttribute("Value", childItem.Value.IndexList[0].ToString());
                }
                if (childItem.Value.LstFileNames != null)
                {
                    index.SetAttribute("LstFileName", string.Join(",", childItem.Value.LstFileNames));
                }
                index.SetAttribute("Description", childItem.Value.Description);
                if (childItem.Value.IgnoreItemCodeList != null && childItem.Value.IgnoreItemCodeList.Any())
                {
                    index.SetAttribute("IgnoreItemCode", string.Join(",", childItem.Value.IgnoreItemCodeList));
                }

                val.AppendChild(index);
            }

            if (!string.IsNullOrEmpty(item.Value.ParentSectionName))
            {
                val.SetAttribute("ParentSectionName", item.Value.ParentSectionName);
            }

            if (item.Value.ValidationSectionList != null && item.Value.ValidationSectionList.Any())
            {
                foreach (var validatItem in item.Value.ValidationSectionList)
                {
                    var validat = doc.CreateElement("ValidationSection");
                    validat.SetAttribute("Name", validatItem.Key);
                    validat.SetAttribute("Value", validatItem.Value.Value);
                    if (validatItem.Value.Index != null)
                    {
                        validat.SetAttribute("Index", validatItem.Value.Index.Value.ToString());
                    }
                    if (validatItem.Value.CurrentLine != null)
                    {
                        validat.SetAttribute("CurrentLine", validatItem.Value.CurrentLine.Value.ToString());
                    }
                    val.AppendChild(validat);
                }
            }

            file.AppendChild(val);
            return val;
        }

        //public bool EqualsData(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file, KeyValuePair<string, ItemCodeHoverInfoBase> item2)
        //{
        //    var xml = CreateXml(item, doc, file);
        //    var xml2 = CreateXml(item2, doc, file);
        //    return xml.InnerXml == xml2.InnerXml;
        //}
    }
}