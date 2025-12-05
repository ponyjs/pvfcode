using PvfCode.Models.Pvf;

namespace PvfCode.Services.PvfParsingNew
{
    public class ScriptItem
    {
        public ScriptType Type { get; set; }

        public int Data { get; set; }

        public string GetItemText(PvfPack pvf, ScriptItem? nextItem = null)
        {
            switch (this.Type)
            {
                case ScriptType.Int:
                    return this.Data.ToString();

                case ScriptType.Float:
                    return PvfCode.Models.Pvf.DataHelper.FormatFloat(BitConverter.ToSingle(BitConverter.GetBytes(this.Data), 0));

                case ScriptType.IntEx:
                    return $"{{{(int)this.Type}={this.Data}}}";

                case ScriptType.Section:
                    return GetStringItem(pvf, this.Data);

                case ScriptType.String:
                    return $"`{GetStringItem(pvf, this.Data)}`";

                case ScriptType.Command:
                case ScriptType.CommandSeparator:
                    return $"{{{(int)this.Type}=`{GetStringItem(pvf, this.Data)}`}}";

                case ScriptType.StringLinkIndex:
                    var strname = GetStringItem(pvf, nextItem.Data);
                    if (AppSetting.Instance.PvfConfig.AutoConvertStringLink)
                        return $"`{pvf.Strview.GetStrText(this.Data, strname, true).Replace("\\n", "\r\n")}`";
                    return $"<{this.Data}::{strname}`{pvf.Strview.GetStrText(this.Data, strname, true)}`>";

                case ScriptType.StringLink:
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return "";
        }
        public string GetItemTextNotChar(PvfPack pvf, ScriptItem? nextItem = null)
        {
            switch (this.Type)
            {
                case ScriptType.Int:
                    return this.Data.ToString();

                case ScriptType.Float:
                    return PvfCode.Models.Pvf.DataHelper.FormatFloat(BitConverter.ToSingle(BitConverter.GetBytes(this.Data), 0));

                case ScriptType.IntEx:
                    return $"{{{(int)this.Type}={this.Data}}}";

                case ScriptType.Section:
                    return GetStringItem(pvf, this.Data);

                case ScriptType.String:
                    return $"{GetStringItem(pvf, this.Data)}";

                case ScriptType.Command:
                case ScriptType.CommandSeparator:
                    return $"{{{(int)this.Type}=`{GetStringItem(pvf, this.Data)}`}}";

                case ScriptType.StringLinkIndex:
                    var strname = GetStringItem(pvf, nextItem.Data);
                    if (AppSetting.Instance.PvfConfig.AutoConvertStringLink)
                        return $"{pvf.Strview.GetStrText(this.Data, strname, true).Replace("\\n", "\r\n")}";
                    return pvf.Strview.GetStrText(this.Data, strname, true);

                case ScriptType.StringLink:
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return string.Empty;
        }
        private string GetStringItem(PvfPack pvf, int data)
        {
            return pvf.Strtable.GetStringItem(data, true);
        }
    }
}