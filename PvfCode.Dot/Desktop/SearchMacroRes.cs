using PvfCode.Dot.Desktop.Enums;

namespace PvfCode.Dot.Desktop
{
    /// <summary>
    /// 搜索宏请求数据
    /// </summary>
    public class SearchMacroRes : ModelBase
    {
        private string _Keyword;

        public string Keyword
        {
            get { return _Keyword; }
            set { _Keyword = value; this.DoNotify(nameof(Keyword)); }
        }

        private MacroType _MacroType;

        public MacroType MacroType
        {
            get { return _MacroType; }
            set { _MacroType = value; this.DoNotify(nameof(MacroType)); }
        }
    }
}