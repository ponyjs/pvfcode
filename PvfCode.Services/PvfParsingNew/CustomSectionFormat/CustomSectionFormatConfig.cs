using System.CodeDom;
using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    internal class CustomSectionFormatConfig : CustomSectionFormatBase
    {
        public string Description;

        /// <summary>
        /// 分组长度
        /// </summary>
        public List<int> GroupLength;

        private int logNum { get; set; }

        public int GetGroupLnegth()
        {
            int result = GroupLength[logNum];
            if (logNum < GroupLength.Count - 1)
            {
                logNum++;
            }
            return result;
        }

        /// <summary>
        /// 获取当前长度
        /// </summary>
        /// <returns></returns>
        public int GetCurrentGroupLnegth()
        {
            return GroupLength[logNum];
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

                    var len = this.GetCurrentGroupLnegth();
                    nowLenght++;

                    sb.Append(value);

                    if (nowLenght == len)
                    {
                        this.GetGroupLnegth();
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
                //sb.Append(Environment.NewLine);
            }

            return sb.ToString();
        }
    }
}