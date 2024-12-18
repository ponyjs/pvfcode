using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomNotSectionFormat
{
    /// <summary>
    /// 没有标签的格式化
    /// </summary>
    internal abstract class CustomNotSectionFormatBase : ICloneable
    {
        internal int CurrentGroupLnegth { get; set; }

        public CustomNotSectionFormatBase(string? rootPath)
        {
            RootPath = rootPath;
        }

        public string? RootPath { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public abstract void Format(StringBuilder bui, List<SectionBase> sections, SectionBase section, PvfGroup pvf, int index, out int i);

        public virtual void AppEndTabNew(StringBuilder sb, bool appEndLine)
        {
            if (appEndLine)
            {
                //在行尾是否添加一个tab制表符
                if (AppSetting.Instance.EditConfig.AddEndTab)
                {
                    sb.Append("\t");
                }
                sb.Append(Environment.NewLine);
            }
            else
            {
                sb.Append("\t");
            }
        }
    }
}