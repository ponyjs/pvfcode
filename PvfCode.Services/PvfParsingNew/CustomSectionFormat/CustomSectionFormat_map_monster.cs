using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// *.map中的 Monster
    /// </summary>
    public class CustomSectionFormat_map_monster : CustomSectionFormatBase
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
            int lineMaxLen = 10;
            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    var config = PraserInfoProviderConfiger.GetConfig(dic, file, pvf, item.GetSectionName(), ParentSectionName);
                    sb.Append(config.ProcessSectionText(pvf, file, item, 1, dic, ParentSectionName));
                    sb.Append(Environment.NewLine);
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
                    sb.Append(value);
                    nowLenght++;
                    if (nowLenght >= 10)
                    {
                        if (nowLenght == 10)
                        {
                            switch (value)
                            {
                                case "`[normal]`":
                                case "`[boss]`":
                                    this.AppNewLine = true;
                                    nowLenght = 0;
                                    lineMaxLen = 10;
                                    break;

                                case "`[NPC]`":
                                    lineMaxLen = 12;
                                    break;

                                case "`[champion]`":
                                case "`[super champion]`":
                                    //使用下一个参数的值来确定后边需要追加几个值
                                    if (index + 1 < section.Children.Count)
                                    {
                                        int rig = section.Children[index + 1].Item.Data;
                                        lineMaxLen += rig == 0 ? 1 : rig;
                                    }
                                    break;

                                default:
                                    break;
                            }
                        }

                        if (nowLenght == lineMaxLen)
                        {
                            this.AppNewLine = true;
                            nowLenght = 0;
                            lineMaxLen = 10;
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