using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomNotSectionFormat
{
    internal class CustomNotSectionFormatConfig : CustomNotSectionFormatBase
    {
        public CustomNotSectionFormatConfig(int groupLen, string? rootPath) : base(rootPath)
        {
            this.GroupLength = groupLen;
        }

        public int GroupLength { get; set; }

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

            this.CurrentGroupLnegth++;
            if (CurrentGroupLnegth == this.GroupLength)
            {
                CurrentGroupLnegth = 0;
                appEndLine = true;
            }
            AppEndTabNew(bui, appEndLine);
            i = index;
        }
    }
}