using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.Dot
{
    public class ItemCodeFindRes : ViewModelBase
    {
        private string _Keyword;

        public string Keyword
        {
            get
            {
                if (_Keyword == null)
                {
                    _Keyword = string.Empty;
                }
                return _Keyword;
            }
            set
            {
                _Keyword = value;
            }
        }

        /// <summary>
        /// 全词匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get
            {
                return GetProperty(() => WholeWordMatch);
            }
            set
            {
                SetProperty(() => WholeWordMatch, value);
            }
        }

        /// <summary>
        /// 开头匹配
        /// </summary>
        public bool IsStartMatch
        {
            get
            {
                return GetProperty(() => IsStartMatch);
            }
            set
            {
                SetProperty(() => IsStartMatch, value);
            }
        }
    }
}