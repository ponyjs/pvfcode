using DevExpress.Mvvm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options
{
    /// <summary>
    /// 语言选项
    /// </summary>

    [JsonObject(MemberSerialization.OptOut)]
    public class LuanguageOptions : ViewModelBase
    {
        [JsonIgnore]
        public string GoToStoreShareOption_BookMark
        {
            get
            {
                return $"{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_ShareSetting")}/{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_Bookmark")}";
            }
        }

        [JsonIgnore]
        public string GoToStoreShareOption_FileExplorerComment
        {
            get
            {
                return $"{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_ShareSetting")}/{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_FileExplorerComment")}";
            }
        }

        [JsonIgnore]
        public string GoToStoreShareOption_TagTranslation
        {
            get
            {
                return $"{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_ShareSetting")}/{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_TagTranslation")}";
            }
        }

        [JsonIgnore]
        public string GoToStoreShareOption_CodeIntelliSense
        {
            get
            {
                return $"{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_ShareSetting")}/{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_CodeIntelliSense")}";
            }
        }

        [JsonIgnore]
        public string GoToStoreShareOption_ShareSetting
        {
            get
            {
                return $"{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_Setting_ShareSetting")}";
            }
        }

        [JsonIgnore]
        public string GoToGameLoginOption_ShareSetting
        {
            get
            {
                return $"{AppSetting.Instance.GetIlogger()?.GetStr("ViewGlobalOptions_TreeMenu_StartGameConfig")}";
            }
        }
    }
}