using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    //************* 使用第一个值去确认数组长度 长度终结后 使用下一个值推断后面的长度

    /// <summary>
    /// 设计图 int data 格式化
    /// </summary>
    public class CustomSectionFormat_Stk_Blueprint : CustomSectionFormatBase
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
            int? firstLineLen = null;
            int len = 2;
            int firstNum = 0;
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

                    if (firstLineLen == null)
                    {
                        firstLineLen = int.TryParse(value, out int val) ? val : 10;
                        firstLineLen = firstLineLen * 2;
                        firstNum = 0;
                        this.AppNewLine = true;

                        nowLenght = 0;
                        //AddNewLine(sb, layer);
                    }
                    else
                    {
                        nowLenght++;
                        firstNum++;
                        if (nowLenght == len)
                        {
                            if (firstNum == firstLineLen)
                            {
                                firstLineLen = null;
                            }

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