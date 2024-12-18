using System.Text;
using System.Text.RegularExpressions;

namespace Utools
{
    public class CookieHelper
    {
        /// <summary>
        /// COOKIE名取值
        /// </summary>
        /// <param name="cookiesString"></param>
        /// <param name="cookieName"></param>
        /// <returns></returns>
        public static string GetCookieVlaue(string cookiesString, string cookieName)
        {
            if (string.IsNullOrEmpty(cookiesString))
            {
                return string.Empty;
            }
            return Regex.Match(cookiesString, "(^| )" + cookieName + "=([^;]*)(;|$)").Value;
        }

        public static string GetCookieValue2(string cookies, string cookieName)
        {
            return string.IsNullOrEmpty(cookies) ? "" : StrHelper.Between(cookies, cookieName + "=", ";");
        }

        /// <summary>
        /// 获取Cookies 提供COOKIE名 返回COOKIES
        /// </summary>
        /// <param name="cookie"></param>
        /// <param name="names"></param>
        /// <returns></returns>
        public static string ToCookie(string cookie, string[] names)
        {
            if (string.IsNullOrEmpty(cookie))
            {
                return string.Empty;
            }
            //先循环一次 去除空白Cookie

            foreach (var item in cookie)
            {
            }
            StringBuilder result = new StringBuilder();
            foreach (var name in names)
            {
                string str = StrHelper.Between(cookie, name + "=", ";");
                if (!string.IsNullOrEmpty(str))
                {
                    result.Append($"{name}={str}; ");
                }
            }
            return result.ToString(); ;
        }


    }
}
