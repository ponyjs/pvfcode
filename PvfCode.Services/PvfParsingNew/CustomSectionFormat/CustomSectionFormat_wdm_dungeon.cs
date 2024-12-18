using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// wdm的 [dungeon]
    /// </summary>
    public class CustomSectionFormat_wdm_dungeon : CustomSectionFormatBase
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

            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    ProcessSectionText2(pvf, file, item, sb);
                }
                else
                {
                    ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                    string value = item.Item.GetItemText(pvf, nextItem);
                    sb.Append(value);

                    nowLenght++;
                    if (nextItem != null && nextItem.Type == ScriptType.Section)
                    {
                        this.AppNewLine = true;
                        nowLenght = 0;
                    }
                    if (nowLenght == 2)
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

        //该数据暂不适用于缩进以及尾行TAB
        private void ProcessSectionText2(PvfGroup pvf, PvfFile file, SectionBase section, StringBuilder sb)
        {
            var count = section.Children.Count;
            if (sb.Length > 0 && sb[sb.Length - 1] != '\t')
            {
                sb.Append("\t");
            }
            sb.Append(section.GetSectionName());
            sb.Append("\t");
            int sectionLen = count - 1;

            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                string value = item.Item.GetItemText(pvf, nextItem);

                if (index == 2)
                {
                    sb.Append(Environment.NewLine);
                    sb.Append("\t");
                    sb.Append(value);
                }
                else
                {
                    sb.Append(value);
                }
                this.AppEndTabNew(sb, sectionLen, index, 0);
            }
        }
    }
}