using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// *.map文件的 [special passive object]
    /// </summary>
    internal class CustomSectionFormat_Map_special_passive_object : CustomSectionFormatBase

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

            if (section.Children != null && section.Children.Count > 7
                && section.Children[6].Item.GetItemText(pvf, section.Children[6].Item) == "`[hellparty]`")
            {
                return Process(pvf, file, section, layer, dic, ParentSectionName, sb);
            }

            int nowLenght = 0;
            int sectionLen = count - 1;
            bool isStart = true;
            int groupLen = 5;
            int currentGroup = 0;

            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    var config = PraserInfoProviderConfiger.GetConfig(dic, file, pvf, item.GetSectionName(), ParentSectionName);
                    sb.Append(config.ProcessSectionText(pvf, file, item, layer + 1, dic, sectionName));
                    //当下一个节点不是标签且 index也不等于1时就可能出问题 这时候需要添加一个换行
                    if (index < sectionLen && !(section.Children[index + 1] is PvfSection))
                    {
                        sb.Append(Environment.NewLine);
                        this.AddEndTab(sb, sectionLen, index);
                    }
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
                    //if (item.Item.Type == ScriptType.String)
                    //{
                    //    nowLenght = 0;
                    //    currentGroup = 0;
                    //    this.AppNewLine = true;
                    //    this.AppEndTabNew(sb, 1, nowLenght, layer);
                    //    continue;
                    //}
                    if (isStart)
                    {
                        if (nowLenght == 5)
                        {
                            groupLen = item.Item.Data;
                            isStart = false;
                            this.AppNewLine = true;
                            nowLenght = 0;
                            if (groupLen == 0)
                            {
                                isStart = true;
                            }
                        }
                        this.AppEndTabNew(sb, 5, nowLenght, layer);
                    }
                    else
                    {
                        if (nowLenght == 6)
                        {
                            nowLenght = 0;
                            if (!(index == sectionLen))
                            {
                                this.AppNewLine = true;
                            }
                            currentGroup++;
                            if (currentGroup == groupLen)
                            {
                                currentGroup = 0;
                                isStart = true;
                                groupLen = 0;
                            }
                        }
                        this.AppEndTabNew(sb, 6, nowLenght, layer);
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
                //sb.Append(Environment.NewLine);
            }

            return sb.ToString();
        }

        private enum hellpartyType
        {
            _0,
            hellparty,
            hellpartyContent,
            _3,
            _3Content,
        }

        private string Process(PvfGroup pvf, PvfFile file, SectionBase section, int layer, Dictionary<string, List<CustomSectionFormatBase>>? dic = null, string? ParentSectionName = null, StringBuilder sb = null)
        {
            var count = section.Children.Count;
            if (section.HasEndSection()) count--;

            int nowLenght = 0;
            int sectionLen = count - 1;
            var t = hellpartyType._0;
            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    var config = PraserInfoProviderConfiger.GetConfig(dic, file, pvf, item.GetSectionName(), ParentSectionName);
                    sb.Append(config.ProcessSectionText(pvf, file, item, layer + 1, dic, section.GetSectionName()));
                    //当下一个节点不是标签且 index也不等于1时就可能出问题 这时候需要添加一个换行
                    if (index < sectionLen && !(section.Children[index + 1] is PvfSection))
                    {
                        sb.Append(Environment.NewLine);
                        this.AddEndTab(sb, sectionLen, index);
                    }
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
                    if (t == hellpartyType._0 && nowLenght == 5)
                    {
                        this.AppNewLine = true;
                        nowLenght = 0;
                        AddNewLine(sb, layer);
                        t = hellpartyType.hellparty;
                    }
                    else if (t == hellpartyType.hellparty)
                    {
                        nowLenght = 0;
                        AddNewLine(sb, layer);
                        t = hellpartyType.hellpartyContent;
                    }
                    else if (t == hellpartyType.hellpartyContent)
                    {
                        if (nowLenght == 3)
                        {
                            this.AppNewLine = true;
                            nowLenght = 0;

                            AddNewLine(sb, layer);
                        }
                        else if (value == "`[/hellparty]`")
                        {
                            this.AppNewLine = true;
                            nowLenght = 0;

                            AddNewLine(sb, layer);
                            t = hellpartyType._3Content;
                        }
                        else
                        {
                            this.AddEndTab(sb, 3, layer);
                        }
                    }
                    else if (t == hellpartyType._3)
                    {
                        this.AppNewLine = true;
                        nowLenght = 0;
                        AddNewLine(sb, layer);
                        t = hellpartyType._3Content;
                    }
                    else if (t == hellpartyType._3Content)
                    {
                        if (nowLenght == 5)
                        {
                            this.AppNewLine = true;
                            nowLenght = 0;
                            AddNewLine(sb, layer);
                        }
                        else if (item.Item.Type == ScriptType.String)
                        {
                            this.AppNewLine = true;
                            nowLenght = 0;

                            AddNewLine(sb, layer);
                        }
                        else
                        {
                            this.AddEndTab(sb, 5, layer);
                        }
                    }
                    else
                    {
                        this.AppEndTabNew(sb, 0, nowLenght, layer);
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
                //sb.Append(Environment.NewLine);
            }

            return sb.ToString();
        }
    }
}