using System.Text;
using Utools;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// 商城需要转换字符串名称的
    /// </summary>
    public class CustomSectionFormat_etc_shp : CustomSectionFormatBase
    {
        /// <summary>
        /// 从1开始
        /// </summary>
        public int ItemCodeIndex { get; set; }

        public int ItemNameIndex { get; set; }

        public int MaxLen { get; set; }
        public List<string> LstNames { get; set; }

        public CustomSectionFormat_etc_shp(int convertIndex, List<string> lstNames, int maxLen, int itemNameIndex)
        {
            ItemCodeIndex = convertIndex;
            LstNames = lstNames;
            MaxLen = maxLen;
            ItemNameIndex = itemNameIndex;
        }

        public override string ProcessSectionText(PvfGroup pvf, PvfFile file, SectionBase section, int layer, Dictionary<string, List<CustomSectionFormatBase>>? dic = null, string? ParentSectionName = null)
        {
            var sb = new StringBuilder();
            var count = section.Children.Count;
            if (section.HasEndSection()) count--;
            sb.Append(Environment.NewLine);
            for (var i = 0; i < layer - 1; i++) sb.Append("\t");
            //取标签名
            string sectionName = section.GetSectionName();
            sb.Append(sectionName);
            sb.Append(Environment.NewLine);
            for (var i = 0; i < layer; i++) sb.Append("\t");
            int nowLenght = 0;

            int sectionLen = count - 1;
            int itemCode = 0;
            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    var config = PraserInfoProviderConfiger.GetConfig(dic, file, pvf, item.GetSectionName(), ParentSectionName);
                    sb.Append(config.ProcessSectionText(pvf, file, item, 1, dic, ParentSectionName));
                }
                else
                {
                    ScriptItem? nextItem = null;
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                    {
                        nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                        if (nextItem != null)
                        {
                            index += 1;
                        }
                    }
                    string value = item.Item.GetItemText(pvf, nextItem);

                    nowLenght++;
                    if (nowLenght == ItemCodeIndex)
                    {
                        itemCode = value.ToInt();
                    }
                    if (nowLenght == ItemNameIndex && item.Item.Type == ScriptType.String)
                    {
                        string? path = pvf.ListFileTable.ItemCodeConvertFilePath(this.LstNames, itemCode);
                        if (path != null)
                        {
                            value = $"`{pvf.GetItemName(path)}`";
                        }
                    }
                    sb.Append(value);

                    if (nowLenght == MaxLen)
                    {
                        this.AppNewLine = true;
                        nowLenght = 0;
                    }
                    this.AppEndTabNew(sb, sectionLen, index, layer);
                }
            }

            if (section.HasEndSection())
            {
                sb.Append(Environment.NewLine);
                for (var i = 0; i < layer - 1; i++) sb.Append("\t");
                sb.Append(section.Children[count].GetType() == typeof(PvfSection)
                    ? ProcessSectionText(pvf, file, section.Children[count], layer + 1)
                    : section.Children[count].Item.GetItemText(pvf, section.Children[count].Item));
            }

            return sb.ToString();
        }
    }
}