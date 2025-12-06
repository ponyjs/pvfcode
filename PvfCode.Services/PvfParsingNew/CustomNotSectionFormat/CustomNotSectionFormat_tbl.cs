using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomNotSectionFormat
{
    /// <summary>
    /// tbl文件没有标签的格式化
    /// </summary>
    internal class CustomNotSectionFormat_tbl : CustomNotSectionFormatBase
    {
        public CustomNotSectionFormat_tbl(string? rootPath) : base(rootPath)
        {
        }

        public override void Format(StringBuilder bui, List<SectionBase> sections, SectionBase section, PvfGroup pvf, int index, out int i)
        {
            ScriptItem? nextItem = null;
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                nextItem = section.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                if (nextItem != null)
                {
                    index += 1;
                }
            }
            string value = section.Item.GetItemText(pvf, nextItem);
            bui.Append(value);
            bool appEndLine = false;
            CurrentGroupLnegth++;
            if (CurrentGroupLnegth == 5)
            {
                CurrentGroupLnegth = 0;
                appEndLine = true;
            }
            AppEndTabNew(bui, appEndLine);
            i = index;
        }
    }
}