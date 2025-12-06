using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomNotSectionFormat
{
    /// <summary>
    /// 项目组名称 格式化 etc/itemgroupname.tbl
    /// </summary>
    internal class CustomNotSectionFormat_itemgroupname_tbl : CustomNotSectionFormatBase
    {
        public CustomNotSectionFormat_itemgroupname_tbl(string? rootPath) : base(rootPath)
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
            CurrentGroupLnegth++;
            bool appEndLine = false;
            if (CurrentGroupLnegth == 2)
            {
                CurrentGroupLnegth = 0;
                appEndLine = true;
            }
            AppEndTabNew(bui, appEndLine);
            i = index;
        }
    }
}