using PvfCode.Models.Options.Editor;
using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomSectionFormat
{
    /// <summary>
    /// 自定义格式化
    /// </summary>
    public abstract class CustomSectionFormatBase : ICloneable
    {
        public bool AppNewLine { get; set; }

        /// <summary>
        /// 验证父标签名称
        /// </summary>
        public string? ParentSectionName { get; set; }

        /// <summary>
        /// 验证节点内容
        /// </summary>
        public List<KeyValuePair<string, ValidationSectionData>>? ValidationSectionList { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        /// <summary>
        /// 验证父节点
        /// </summary>
        /// <param name="sectionName"></param>
        /// <returns></returns>
        public bool CheckParentSectionName(string sectionName)
        {
            if (string.IsNullOrEmpty(ParentSectionName))
            {
                return true;
            }
            return ParentSectionName == sectionName;
        }

        /// <summary>
        /// 验证节点
        /// </summary>
        /// <param name="file"></param>
        /// <param name="pvf"></param>
        /// <returns></returns>
        public bool ValidationSection(PvfFile file, PvfGroup pvf)
        {
            if (ValidationSectionList == null)
            {
                return true;
            }
            ScriptFileCompilerOl comp = new ScriptFileCompilerOl(pvf);
            var dic = comp.DecompileDic(file);
            int success = 0;
            foreach (var item in this.ValidationSectionList)
            {
                if (dic.TryGetValue(item.Key, out var val))
                {
                    if (item.Value.Index != null)
                    {
                        if (!string.IsNullOrEmpty(val))
                        {
                            var arr = val.Split("\t", options: StringSplitOptions.RemoveEmptyEntries);
                            if (arr != null && arr.Any())
                            {
                                if (item.Value.Index.Value < arr.Count() && arr[item.Value.Index.Value] == item.Value.Value)
                                {
                                    success++;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (item.Value.Value == val.Replace("\t", string.Empty))
                        {
                            success++;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            return ValidationSectionList.Count == success;
        }

        /// <summary>
        /// 解析单节
        /// </summary>
        /// <param name="section"></param>
        /// <param name="layer"></param>
        /// <param name="dic"></param>
        /// <param name="ParentSectionName"></param>
        /// <returns></returns>
        public abstract string ProcessSectionText(PvfGroup pvf, PvfFile file, SectionBase section, int layer, Dictionary<string, List<CustomSectionFormatBase>>? dic = null, string? ParentSectionName = null);

        /// <summary>
        /// 检查当前是否合格
        /// </summary>
        /// <returns></returns>
        public virtual bool Check()
        {
            return true;
        }

        /// <summary>
        /// 添加尾行Tab 不同的用户需求不一样故此在这里单独设定
        /// </summary>
        public virtual void AddEndTab(StringBuilder sb, int count, int index)
        {
            if (count == index)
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
        }

        public virtual void AppEndTabNew(StringBuilder sb, int count, int index, int layer)
        {
            bool end = count == index;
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
            if (AppNewLine && !end)
            {
                AddNewLine(sb, layer);
            }
            this.AppNewLine = false;
        }

        internal void AddNewLine(StringBuilder sb, int layer)
        {
            sb.Append(Environment.NewLine);
            for (var i = 0; i < layer; i++) sb.Append("\t");
        }
    }
}