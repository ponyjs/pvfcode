using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utools.字符串
{
    public static class RegexHelper
    {
        /// <summary>
        /// 正则表达式转换器
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string StrConvertRegexStr(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }
            if (str.Length >= 2 && str.Substring(0, 2) == "$1")
            {
                bool convert = false;
                for (int i = 1; i < str.Length; i++)
                {
                    if (!int.TryParse(str[i].ToString(), out var val))
                    {
                        convert = false;
                    }
                }
                if (convert)
                {
                    str = str.Insert(2, "\t");
                }
            }
            return str;
        }
    }
}