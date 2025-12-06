namespace PvfCode.Services.PvfParsingNew
{
    public class PvfSection : SectionBase
    {
        public PvfSection(string sectionName, bool hasEndTag, bool isRootSection = false)
        {
            this.SectionName = sectionName;
            this.HasEndTag = hasEndTag;
            Items = new List<SectionBase>();
            Children = new List<SectionBase>();
            this.IsRootSection = isRootSection;
        }

        public string SectionName { get; set; }

        public bool HasEndTag { get; set; }

        /// <summary>
        /// 是否为根节点
        /// </summary>
        public bool IsRootSection { get; set; }

        public List<SectionBase> Items { get; set; }

        /// <summary>
        /// 是否有结束标签
        /// </summary>
        /// <returns></returns>
        public override bool HasEndSection()
        {
            return HasEndTag;
        }

        public override string GetSectionName()
        {
            return this.SectionName;
        }

        public override void SetSectionName(string sectionName)
        {
            this.SectionName = sectionName;
        }

        public override bool HasIsRootSection()
        {
            return IsRootSection;
        }

        /// <summary>
        /// 获取该节点下的值数量不包含标签
        /// </summary>
        /// <returns></returns>
        public override int GetValueCount()
        {
            if (Children == null)
            {
                return 0;
            }
            int count = 0;
            for (int i = 1; i < this.Children.Count; i++)
            {
                var section = this.Children[i];
                if (!(section is PvfSection))
                {
                    //ScriptItem? nextItem = section.Item.Type == ScriptType.StringLinkIndex ? Children[i + 1].Item : null;
                    //if (nextItem != null)
                    //{
                    //    i += 1;
                    //} 
                    ScriptItem? nextItem = null;
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                    {
                        nextItem = section.Item.Type == ScriptType.StringLinkIndex ? section.Children[i + 1].Item : null;
                        if (nextItem != null)
                        {
                            i += 1;
                        }
                    }
                    count++;
                }
            }
            return count;
        }

        public override List<string> GetValues(PvfGroup pvf)
        {
            List<string> strings = new List<string>();

            for (int i = 1; i < this.Children.Count; i++)
            {
                var section = this.Children[i];
                if (!(section is PvfSection))
                {
                    
                    ScriptItem? nextItem = null;
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                    {
                        nextItem = section.Item.Type == ScriptType.StringLinkIndex ? section.Children[i + 1].Item : null;
                        if (nextItem != null)
                        {
                            i += 1;
                        }
                    }
                    strings.Add(section.Item.GetItemText(pvf, nextItem));
                }
            }
            return strings;
        }
    }
}