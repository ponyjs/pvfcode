using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels
{
    public class ItemCodeHoverInfoDefault : ItemCodeHoverInfoBase
    {
        public override XmlNode CreateXml(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file)
        {
            var val = doc.CreateElement("Section");
            val.SetAttribute("SectionName", item.Key);
            if (item.Value.IndexList != null)
            {
                val.SetAttribute("Index", string.Join(",", item.Value.IndexList));
            }
            if (item.Value.LstFileNames != null)
            {
                val.SetAttribute("LstFileName", string.Join(",", item.Value.LstFileNames));
            }
            val.SetAttribute("Description", item.Value.Description);

            if (item.Value.IgnoreItemCodeList != null && item.Value.IgnoreItemCodeList.Any())
            {
                val.SetAttribute("IgnoreItemCode", string.Join(",", item.Value.IgnoreItemCodeList));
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

        public override void CreateXmlElement(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file)
        {
            CreateXml(item, doc, file);
        }

        //public override bool EqualsData(KeyValuePair<string, ItemCodeHoverInfoBase> item, XmlDocument doc, XmlNode file, KeyValuePair<string, ItemCodeHoverInfoBase> item2)
        //{
        //    throw new NotImplementedException();
        //}

        public override ItemCodeHoverInfoBase Get(int index, int itemCode)
        {
            if (this.IgnoreItemCodeList != null)
            {
                //忽略代码
                if (this.IgnoreItemCodeList.Contains(itemCode))
                {
                    return null;
                }
            }
            if (this.IndexList != null && this.IndexList.Any())
            {
                if (!this.IndexList.Contains(index))
                {
                    return null;
                }
            }
            return this;
        }
    }
}