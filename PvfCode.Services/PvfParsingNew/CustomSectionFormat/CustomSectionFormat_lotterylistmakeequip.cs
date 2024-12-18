using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// 装备词典：etc/itemdictionary/(r)lotterylistmakeequip.etc
    /// </summary>
    internal class CustomSectionFormat_lotterylistmakeequip : CustomSectionFormatBase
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

            int indexLen = count - 1;

            for (var i = 0; i < layer; i++) sb.Append("\t");
            int nowLenght = 0;
            int maxLineLen = 6;
            bool isNpc = false;
            bool isQuest = false;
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
                    nowLenght++;
                    if (nowLenght > 4)
                    {
                        //第4位是NPC数量
                        if (nowLenght == 5)
                        {
                            var npcNumber = int.TryParse(value, out int npcNumberValue) ? npcNumberValue : 0;

                            maxLineLen += npcNumber == 0 ? 0 : npcNumber;
                            isNpc = true;
                        }

                        if (nowLenght == maxLineLen)
                        {
                            if (isNpc)
                            {
                                //NPC结束 这里 value 是任务数量
                                isNpc = false;
                                isQuest = true;
                                var questNumber = int.TryParse(value, out int npcNumberValue) ? npcNumberValue : 0;
                                maxLineLen += questNumber;
                                if (maxLineLen == nowLenght)
                                {
                                    this.AppNewLine = true;
                                    isQuest = false;
                                    nowLenght = 0;
                                    maxLineLen = 6;
                                }
                            }
                            else if (isQuest)
                            {
                                isQuest = false;
                                nowLenght = 0;
                                this.AppNewLine = true;
                                maxLineLen = 6;
                            }
                        }
                        this.AppEndTabNew(sb, indexLen, index, layer);
                    }
                    else
                    {
                        this.AppEndTabNew(sb, indexLen, index, layer);
                    }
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