using PvfCode.Services.PvfParsingNew.CustomNotSectionFormat;
using PvfCode.Services.PvfParsingNew.CustomSectionFormat;

namespace PvfCode.Services.PvfParsingNew
{
    /// <summary>
    /// 脚本解析配置快照，用于保证已打开文档不受后续热重载影响。
    /// </summary>
    public sealed class ScriptParserConfigSnapshot
    {
        internal ScriptParserConfigSnapshot(
            Dictionary<string, Dictionary<string, List<CustomSectionFormatBase>>> config,
            List<KeyValuePair<string, CustomNotSectionFormatBase>> notSectionFormatConfig)
        {
            Config = config;
            NotSectionFormatConfig = notSectionFormatConfig;
        }

        internal Dictionary<string, Dictionary<string, List<CustomSectionFormatBase>>> Config { get; }

        internal List<KeyValuePair<string, CustomNotSectionFormatBase>> NotSectionFormatConfig { get; }
    }
}
