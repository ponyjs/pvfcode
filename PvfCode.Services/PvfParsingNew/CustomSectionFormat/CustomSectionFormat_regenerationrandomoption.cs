using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// 属性数量增加几率提升：etc/randomoption/regenerationrandomoption.etc
    /// </summary>
    internal class CustomSectionFormat_regenerationrandomoption : CustomSectionFormatBase
    {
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

            bool endLine = false;
            bool addFi = false;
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
                    ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                    string value = item.Item.GetItemText(pvf, nextItem);
                    nowLenght++;
                    sb.Append(value);

                    if (index == 1 || index == 2)
                    {
                        nowLenght = 0;

                        this.AppNewLine = true;
                    }
                    else
                    {
                        if (nowLenght == 1)
                        {
                            if (value == "80")
                            {
                                endLine = true;
                            }
                            else if (addFi)
                            {
                                nowLenght = 0;

                                this.AppNewLine = true;

                                endLine = false;
                                addFi = false;
                            }
                        }
                        else if (nowLenght == 3)
                        {
                            nowLenght = 0;

                            this.AppNewLine = true;

                            if (endLine)
                            {
                                addFi = true;
                            }
                        }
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