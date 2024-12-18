namespace PvfCode.Services.PvfParsingNew
{
    public class SectionBase
    {
        public ScriptItem Item { get; set; }

        public SectionBase(ScriptItem item)
        {
            this.Item = item;
            //Children = new List<SectionBase>();
        }

        public SectionBase()
        {
        }

        public List<SectionBase> Children { get; set; }

        public virtual bool HasEndSection()
        {
            return false;
        }

        public virtual string GetSectionName()
        {
            return null;
        }

        public virtual void SetSectionName(string sectionName)
        {
        }

        public virtual bool HasIsRootSection()
        {
            return false;
        }

        /// <summary>
        /// 获取该节点下 的值数量不包含子标签
        /// </summary>
        /// <returns></returns>
        public virtual int GetValueCount()
        {
            return 0;
        }

        /// <summary>
        /// 获取标签下的值 不包含子标签
        /// </summary>
        /// <returns></returns>
        public virtual List<string> GetValues(PvfGroup pvf)
        {
            return new List<string>();
        }

        /// <summary>
        /// 判断子节点下是否还存在标签
        /// </summary>
        /// <returns></returns>
        public bool HasChildrenSection()
        {
            if (this.Children == null || this.Children.Count == 0)
            {
                return false;
            }
            return Children.Any(it => it is PvfSection);
        }
    }
}