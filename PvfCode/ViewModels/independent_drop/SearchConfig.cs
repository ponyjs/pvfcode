using DevExpress.Mvvm;
using PvfCode.ViewModels.independent_drop.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.independent_drop
{
    public class SearchConfig : ViewModelBase
    {
        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string SearchKeyword
        {
            get { return GetProperty(() => SearchKeyword); }
            set { SetProperty(() => SearchKeyword, value); }
        }

        /// <summary>
        /// 搜索类型
        /// </summary>
        public SearchType SearchType
        {
            get { return GetProperty(() => SearchType); }
            set { SetProperty(() => SearchType, value); }
        }

        public bool WholeWordMatch
        {
            get { return GetProperty(() => WholeWordMatch); }
            set { SetProperty(() => WholeWordMatch, value); }
        }

        /// <summary>
        /// 同时搜索多个代码
        /// </summary>
        public HashSet<int> KeywordCodes { get; set; }

        public void KeywordConvertNumberList()
        {
            KeywordCodes = new HashSet<int>();
            if (string.IsNullOrEmpty(SearchKeyword))
            {
                return;
            }
            var keywords = SearchKeyword.Split(new char[] { ' ', ',', ';', '，', '；', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var keyword in keywords)
            {
                if (int.TryParse(keyword, out int code))
                {
                    KeywordCodes.Add(code);
                }
            }
        }
    }
}