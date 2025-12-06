using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// etc/premiumlist_new.etc [tream]标签
    /// </summary>
    internal class CustomSectionFormat_premiumlist_new_tream : CustomSectionFormatBase
    {
        public override string ProcessSectionText(PvfGroup pvf, PvfFile file, SectionBase section, int layer, Dictionary<string, List<CustomSectionFormatBase>>? dic = null, string? ParentSectionName = null)
        {
            if (ParentSectionName != "[item]")
            {
                layer = 1;//这个标签有点乱 layer固定到从0开始
            }
            var sb = new StringBuilder();
            var count = section.Children.Count;
            if (section.HasEndSection()) count--;
            sb.Append(Environment.NewLine);
            for (var i = 0; i < layer - 1; i++) sb.Append("\t");
            //取标签名
            string sectionName = section.GetSectionName();
            //sb.Append(GetItemText(section.Children[0].Item, null));
            sb.Append(sectionName);
            int sectionLen = count - 1;

            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    //if (!item.HasIsRootSection())
                    //{
                    //    sb.Append(Environment.NewLine);
                    //}
                    var config = PraserInfoProviderConfiger.GetConfig(dic, file, pvf, item.GetSectionName(), ParentSectionName);
                    sb.Append(config.ProcessSectionText(pvf, file, item, layer + 1, dic, sectionName));
                    //if (!section.HasIsRootSection() && section.HasEndSection())
                    //{
                    //    sb.AppendLine();
                    //}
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

                    //if (index == 1)
                    //{
                    //    //sb.Append(Environment.NewLine);
                    //    //for (var i = 0; i < layer; i++) sb.Append("\t");
                    //    this.AppNewLine = true;
                    //}
                    //else
                    //{
                    //    if (index + 1 < count)
                    //    {
                    //        switch (section.Children[index + 1].Item.Type)
                    //        {
                    //            case ScriptType.Int:
                    //            case ScriptType.Float:

                    //                break;

                    //            default:
                    //                this.AppNewLine = true;

                    //                break;
                    //        }
                    //    }
                    //}

                    //if (AppNewLine)
                    //{
                    //    sb.Append(Environment.NewLine);
                    //    for (var i = 0; i < layer; i++) sb.Append("\t");
                    //}
                    //sb.Append(value);
                    //this.AppEndTabNew(sb, sectionLen, index, layer);

                    AppNewLine = false;

                    if (index + 1 < count)
                    {
                        var se = section.Children[index + 1];
                        if (se.Item != null)
                        {
                            switch (section.Children[index + 1].Item.Type)
                            {
                                case ScriptType.Int:
                                case ScriptType.Float:

                                    break;

                                default:
                                    this.AppNewLine = true;

                                    break;
                            }
                        }
                    }
                    if (index == 1)
                    {
                        sb.Append(Environment.NewLine);
                        for (var i = 0; i < layer; i++) sb.Append("\t");
                        sb.Append(value);
                        this.AppEndTabNew(sb, sectionLen, index, layer);
                    }
                    else if (item.Item.Type == ScriptType.Int || item.Item.Type == ScriptType.Float)
                    {
                        sb.Append(value);
                        this.AppEndTabNew(sb, sectionLen, index, layer);
                    }
                    else
                    {
                        sb.Append(Environment.NewLine);
                        for (var i = 0; i < layer; i++) sb.Append("\t");
                        sb.Append(value);
                        this.AppEndTabNew(sb, sectionLen, index, layer);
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

        public override void AppEndTabNew(StringBuilder sb, int count, int index, int layer)
        {
            if (this.AppNewLine || count == index)
            {
                //在行尾是否添加一个tab制表符
                if (AppSetting.Instance.EditConfig.AddEndTab)
                {
                    sb.Append("\t");
                }
            }
            else
            {
                sb.Append("\t");
            }
            this.AppNewLine = false;
        }
    }
}