using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// 称号簿
    /// </summary>
    public class CustomSectionFormatBookTitle : CustomSectionFormatBase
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

            bool init = false;
            int sectionLen = count - 1;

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
                    sb.Append(value);
                    //this.AddEndTab(sb, sectionLen, index);

                    nowLenght++;
                    if (!init)
                    {
                        if (nowLenght == 2)
                        {
                            init = true;
                            this.AppNewLine = true;
                            nowLenght = 0;
                        }
                    }
                    else
                    {
                        if (int.TryParse(value, out int val) && val == -1 && nowLenght == 2)
                        {
                            nowLenght = 0;
                            this.AppNewLine = true;
                        }
                        else if (nowLenght == 5)
                        {
                            nowLenght = 0;
                            this.AppNewLine = true;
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