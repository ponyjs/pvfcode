using System;
using System.Text;

namespace Utools
{
    public static class CodingHelper
    {

        public static string BytesToBase64Img(byte[] bytes)
        {
            try
            {
                var base64 = Convert.ToBase64String(bytes);
                return "data:image/jpeg;base64," + base64;
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static string B64encode(string str)
        {

            try
            {
                byte[] by = Encoding.Default.GetBytes(str.ToCharArray());
                str = Convert.ToBase64String(by);
            }
            catch
            {
            }
            return str;
        }
        /// <summary>
        /// URL编码
        /// </summary>
        /// <param name="str">要进行编码的字符串</param>
        /// <returns></returns>
        public static string UrlEncode(this string str)
        {
            StringBuilder sb = new StringBuilder();
            byte[] byStr = System.Text.Encoding.UTF8.GetBytes(str); //默认是System.Text.Encoding.Default.GetBytes(str)
            for (int i = 0; i < byStr.Length; i++)
            {
                sb.Append(@"%" + Convert.ToString(byStr[i], 16));
            }

            return (sb.ToString());
        }

        /// <summary>
        /// URL解码
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string UrlDecode(this string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            return System.Web.HttpUtility.UrlDecode(text, System.Text.Encoding.UTF8);
        }

        public static string SqlGbkToLatin1(string gbkStr)
        {
            Encoding iso = Encoding.GetEncoding("ISO-8859-1");
            Encoding utf8 = Encoding.UTF8;
            byte[] utfBytes = utf8.GetBytes(gbkStr);
            byte[] isoBytes = Encoding.Convert(utf8, iso, utfBytes);
            string msg = iso.GetString(isoBytes);
            return msg;
        }

        public static string Gb2312ToLatin1(string str)
        {
            if (str == null || str.Length == 0)
            {
                return string.Empty;
            }
            var en = Encoding.GetEncoding("iso-8859-1");
            return en.GetString(Encoding.UTF8.GetBytes(str));
        }

        public static string Latin1ToGbkNew(string str)
        {
            //var utf8 = Encoding.UTF8;
            //return string.IsNullOrEmpty(str) ? null :
            //Encoding.UTF8.GetString(Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("windows-1252"), utf8.GetBytes(str)));
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }
            return Encoding.UTF8.GetString(Encoding.GetEncoding("windows-1252").GetBytes(str));
        }

        ///// <summary>
        ///// 需要进行 latin1编码的插入或更新语句时进行编码 就不需要 set latin1了
        ///// </summary>
        ///// <param name="Context"></param>
        //public static void CodeSql(SqlSugarClient Context)
        //{
        //    Context.Aop.OnExecutingChangeSql = (sql, pars) => //可以修改SQL和参数的值
        //    {
        //        sql = StrHelper.GbkToLatin1New(sql);
        //        return new KeyValuePair<string, SugarParameter[]>(sql, pars);
        //    };
        //}

        public static string GbkToLatin1New(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            Encoding utf8 = Encoding.UTF8;
            Encoding win = Encoding.GetEncoding("windows-1252");
            return win.GetString(utf8.GetBytes(str));
        }

        public static string Latin1_gb2312(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            return Encoding.UTF8.GetString(Encoding.GetEncoding("iso-8859-1").GetBytes(str));
        }
    }
}