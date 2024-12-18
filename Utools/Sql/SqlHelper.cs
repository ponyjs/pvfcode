namespace Utools
{
    public static class SqlHelper
    {
        /// <summary>
        /// mysql查询时 要查询的字段latin1转GBK
        /// </summary>
        /// <param name="label">字段名</param>
        /// <param name="left">是否为联表查询如果是 A.charac_name就写A.</param>
        /// <returns></returns>
        public static string SqlLatin1ToGbk(this string label, string left = "")
        {
            return $"convert(unhex(hex(convert({left}{label} using latin1))) using utf8)";
        }
    }
}