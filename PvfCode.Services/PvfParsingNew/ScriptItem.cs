using PvfCode.Models.Pvf;

namespace PvfCode.Services.PvfParsingNew
{
    public class ScriptItem
    {
        public ScriptType Type { get; set; }

        public int Data { get; set; }

        public string GetItemText(PvfPack pvf, ScriptItem? nextItem = null)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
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
            else {
                try
                {
                    switch (this.Type)
                {
                    case ScriptType.Int:
                        return this.Data.ToString();
                    case ScriptType.IntEx:
                        return this.Data.ToString();
                    case ScriptType.Float:
                        return PvfCode.Models.Pvf.DataHelper.FormatFloat(BitConverter.ToSingle(BitConverter.GetBytes(this.Data), 0));
                    case ScriptType.Section:
                        return GetStringItem(pvf, this.Data);
                    case ScriptType.Command:
                    case ScriptType.CommandSeparator:
                        return $"{{{(int)this.Type}=`{GetStringItem(pvf, this.Data)}`}}";
                    case ScriptType.String:
                        return $"`{GetStringItem(pvf, this.Data)}`";
                    case ScriptType.StringLinkIndex:
                        var strname = GetStringItem(pvf,this.Data);
                        int tableId = -1;
                        string key = null;
                        // 必须是 <xxx::yyy> 格式
                        if (!string.IsNullOrEmpty(strname) &&
                            strname.StartsWith("<") &&
                            strname.EndsWith(">"))
                        {
                            string inner = strname[1..^1];  // 去掉两侧 <>
                            int pos = inner.IndexOf("::", StringComparison.Ordinal);
                            if (pos > 0)
                            {
                                string idPart = inner.Substring(0, pos);
                                string keyPart = inner.Substring(pos + 2);
                                int.TryParse(idPart, out tableId);
                                key = keyPart;
                            }
                        }
                        if (AppSetting.Instance.PvfConfig.AutoConvertStringLink)
                            return $"`{pvf.Strview.GetStrText(tableId, key).Replace("\\n", "\r\n")}`";
                        return $"<{tableId}::{key}`{pvf.Strview.GetStrText(tableId, key)}`>";
                    //case ScriptType.StringLink:
                    //    break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Error] Type = {this.Type}");
                    Console.WriteLine(ex.ToString());
                    throw; // 保持 Parallel.ForEach 行为一致：让它聚合异常
                }

                return "";
            }
            
        }
        public string GetItemTextNotChar(PvfPack pvf, ScriptItem? nextItem = null)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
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
            }
            else {
                switch (this.Type)
                {
                    case ScriptType.Int:
                        return this.Data.ToString();
                    case ScriptType.IntEx:
                        return this.Data.ToString();
                    case ScriptType.Float:
                        return PvfCode.Models.Pvf.DataHelper.FormatFloat(BitConverter.ToSingle(BitConverter.GetBytes(this.Data), 0));
                    case ScriptType.Section:
                        return GetStringItem(pvf, this.Data);
                    case ScriptType.Command:
                        return $"{{{(int)this.Type}=`{GetStringItem(pvf, this.Data)}`}}";
                    case ScriptType.String:
                        return GetStringItem(pvf, this.Data);
                    case ScriptType.StringWithBackTick:
                        return $"`{GetStringItem(pvf, this.Data)}`";
                    case ScriptType.CommandSeparator:
                        return GetStringItem(pvf, this.Data);
                    case ScriptType.StringLinkIndex:
                        var strname = GetStringItem(pvf, this.Data);
                        int tableId = -1;
                        string key = null;
                        // 必须是 <xxx::yyy> 格式
                        if (!string.IsNullOrEmpty(strname) &&
                            strname.StartsWith("<") &&
                            strname.EndsWith(">"))
                        {
                            string inner = strname[1..^1];  // 去掉两侧 <>
                            int pos = inner.IndexOf("::", StringComparison.Ordinal);
                            if (pos > 0)
                            {
                                string idPart = inner.Substring(0, pos);
                                string keyPart = inner.Substring(pos + 2);
                                int.TryParse(idPart, out tableId);
                                key = keyPart;
                            }
                        }
                        if (AppSetting.Instance.PvfConfig.AutoConvertStringLink)
                            return $"`{pvf.Strview.GetStrText(tableId, key).Replace("\\n", "\r\n")}`";
                        return $"<{tableId}::{key}`{pvf.Strview.GetStrText(tableId, key)}`>";
                    //case ScriptType.StringLink:
                    //    break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            return string.Empty;
        }
        private string GetStringItem(PvfPack pvf, int data)
        {
            return pvf.Strtable.GetStringItem(data, true);
        }
    }
}