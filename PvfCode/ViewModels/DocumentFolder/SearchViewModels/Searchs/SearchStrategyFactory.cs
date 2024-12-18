using PvfCode.Dot;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Enums;
using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels.Searchs
{
    /// <summary>
    /// 为ISearchStrategies提供工厂方法。
    /// </summary>
    public static class SearchStrategyFactory
    {
        public static async Task<ResultData<ISearchStrategy>> Create(SearchConfig config)
        {
            ResultData<ISearchStrategy> re = new ResultData<ISearchStrategy>();
            if (config.NameConvertCode)
            {
                var codestatus = await config.ItemNameConvertItemCode();
                if (codestatus.IsError)
                {
                    re.Msg = codestatus.Msg;
                }
                else
                {
                    //名称 代码 转换结果
                    AppCore.Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NameConvertCodeResult"), config.FindKeyword, codestatus.Data));

                    re.Data = Create(codestatus.Data.ToString(), !config.CaseSensitive, config.WholeWordMatch, config.RegularExpression ? SearchMode.RegEx : SearchMode.Normal);
                }
            }
            else
            {
                re.Data = Create(config.FindKeyword, !config.CaseSensitive, config.WholeWordMatch, config.RegularExpression ? SearchMode.RegEx : SearchMode.Normal);
            }
            return re;
        }

        /// <summary>
        /// 使用给定的参数创建一个默认的ISearchStrategy。
        /// </summary>
        public static ISearchStrategy Create(string searchPattern, bool ignoreCase, bool matchWholeWords, SearchMode mode)
        {
            if (searchPattern == null)
                throw new ArgumentNullException("searchPattern");
            RegexOptions options = RegexOptions.Compiled | RegexOptions.Multiline;
            if (ignoreCase)
                options |= RegexOptions.IgnoreCase;

            switch (mode)
            {
                case SearchMode.Normal:
                    searchPattern = Regex.Escape(searchPattern);
                    break;

                case SearchMode.Wildcard:
                    searchPattern = ConvertWildcardsToRegex(searchPattern);
                    break;

                case SearchMode.RegEx:
                    //searchPattern = ConvertWildcardsToRegex(searchPattern);
                    //searchPattern = Transform(searchPattern);
                    //var s = searchPattern;
                    break;
            }
            try
            {
                Regex pattern = new Regex(searchPattern, options);
                return new RegexSearchStrategy(pattern, matchWholeWords);
            }
            catch (ArgumentException ex)
            {
                ////等待完善
                //throw new SearchPatternException(ex.Message, ex);

                throw new Exception(ex.Message);
            }
        }

        private static string ConvertWildcardsToRegex(string searchPattern)
        {
            if (string.IsNullOrEmpty(searchPattern))
                return "";

            StringBuilder builder = new StringBuilder();

            foreach (char ch in searchPattern)
            {
                switch (ch)
                {
                    case '?':
                        builder.Append(".");
                        break;

                    case '*':
                        builder.Append(".*");
                        break;

                    default:
                        builder.Append(Regex.Escape(ch.ToString()));
                        break;
                }
            }

            return builder.ToString();
        }
    }
}