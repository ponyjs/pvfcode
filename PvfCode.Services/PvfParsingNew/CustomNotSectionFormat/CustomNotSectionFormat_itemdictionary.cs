using System.Text;

namespace PvfCode.Services.PvfParsingNew.CustomNotSectionFormat
{
    /// <summary>
    /// 装备词典：etc/itemdictionary/(r)itemdictionary.etc格式化
    /// </summary>
    internal class CustomNotSectionFormat_itemdictionary : CustomNotSectionFormatBase
    {
        public CustomNotSectionFormat_itemdictionary(string? rootPath) : base(rootPath)
        {
        }

        private readonly List<string> LstNames = new List<string>() { "equipment", "stackable" };
        private int itemCode = -1;

        public override void Format(StringBuilder bui, List<SectionBase> sections, SectionBase section, PvfGroup pvf, int index, out int i)
        {
            //ScriptItem? nextItem = section.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
            //if (nextItem != null)
            //{
            //    index += 1;
            //}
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
            bool appEndLine = false;
            CurrentGroupLnegth++;
            if (CurrentGroupLnegth == 1)
            {
                if (!int.TryParse(value, out itemCode))
                {
                    itemCode = -1;
                }
            }
            switch (section.Item.Type)
            {
                case ScriptType.String:
                case ScriptType.StringLinkIndex:
                case ScriptType.StringLink:
                    CurrentGroupLnegth = 0;
                    appEndLine = true;
                    if (itemCode == -1)
                    {
                        value = $"`{AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_StringLinkFirstColumnError")}`";
                    }
                    else
                    {
                        string? filePath = pvf.ListFileTable.ItemCodeConvertFilePath(LstNames, itemCode);
                        if (filePath == null)
                        {
                            value = $"`{string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_CannotFindCode"), itemCode)}`";
                        }
                        else
                        {
                            value = $"`{pvf.GetItemName(filePath)}`";
                        }
                    }

                    break;
            }

            bui.Append(value);
            AppEndTabNew(bui, appEndLine);
            i = index;
        }
    }
}