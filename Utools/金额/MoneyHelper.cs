using System;
using System.Text.RegularExpressions;

namespace Utools
{
    /// <summary>
    /// 金额操作类
    /// </summary>
    public static class MoneyHelper
    {
        /// <summary>
        /// decimal保留指定位数小数 金额字段必须转换
        /// </summary>
        /// <param name="num">原始数量</param>
        /// <param name="scale">保留小数位数</param>
        /// <returns>截取指定小数位数后的数量字符串</returns>
        public static decimal ToString(this decimal num, int scale)
        {
            string numToString = num.ToString();

            int index = numToString.IndexOf(".");
            int length = numToString.Length;

            if (index != -1)
            {
                string re = string.Format("{0}.{1}",
                    numToString.Substring(0, index),
                    numToString.Substring(index + 1, Math.Min(length - index - 1, scale)));
                return Convert.ToDecimal(re);
            }
            else
            {
                return Convert.ToDecimal(num.ToString());
            }
        }

        /// <summary>
        /// 计算收入 和手续费
        /// </summary>
        /// <param name="money">金额</param>
        /// <param name="commission">费率 千分比</param>
        /// <returns></returns>
        public static CalculationIncomeMoenyData CalculationIncomeMoeny(decimal money, decimal commission)
        {
            CalculationIncomeMoenyData result = new CalculationIncomeMoenyData();
            if (commission > 0)
            {
                result.Brokerage = (commission / 1000) * money;
                result.IncomeMoeny = money - result.Brokerage;
            }
            else
            {
                result.Brokerage = 0;
                result.IncomeMoeny = money;
            }

            return result;
        }

        /// <summary>
        /// 扣除手续费后的返回数据 记得接收字段必须处理 金额长度 避免四舍五入！！！！
        /// </summary>
        public class CalculationIncomeMoenyData
        {
            private decimal _IncomeMoeny;

            /// <summary>
            /// 扣除手续费后的收入金额
            /// </summary>
            public decimal IncomeMoeny
            {
                get { return _IncomeMoeny; }
                set { _IncomeMoeny = value.ToString(2); }
            }

            private decimal _Brokerage;

            /// <summary>
            /// 佣金
            /// </summary>
            public decimal Brokerage
            {
                get { return _Brokerage; }
                set { _Brokerage = value.ToString(2); }
            }
        }

        /// <summary>
        /// 数字转大写金额(壹、贰、叁)
        /// </summary>
        /// <param name="value">能转换成数字或者小数的任意类型</param>
        /// <returns>返回大写金额</returns>
        public static string ToRMB(object value)
        {
            try
            {
                string hash = double.Parse(value.ToString()).ToString("#L#E#D#C#K#E#D#C#J#E#D#C#I#E#D#C#H#E#D#C#G#E#D#C#F#E#D#C#.0B0A");
                string results = Regex.Replace(hash, @"((?<=-|^)[^1-9]*)|((?'z'0)[0A-E]*((?=[1-9])|(?'-z'(?=[F-L.]|$))))|((?'b'[F-L])(?'z'0)[0A-L]*((?=[1-9])|(?'-z'(?=[.]|$))))", "${b}${z}");
                hash = Regex.Replace(results, ".", delegate (Match m) { return "负圆空零壹贰叁肆伍陆柒捌玖空空空空空空空分角拾佰仟万億兆京垓秭穰"[m.Value[0] - '-'].ToString(); });
                if (hash.Substring(hash.Length - 1, 1) == "圆") { hash += "整"; }
                return hash;
            }
            catch (Exception)
            {
                return "零";
            }
        }

        /// <summary>
        /// 数字转大写数字(一、二、三)
        /// </summary>
        /// <param name="value">能转换成数字或者小数的任意类型</param>
        /// <returns>返回大写数字</returns>
        public static string ToUpper(object value)
        {
            try
            {
                string hash = double.Parse(value.ToString()).ToString("#L#E#D#C#K#E#D#C#J#E#D#C#I#E#D#C#H#E#D#C#G#E#D#C#F#E#D#C#.0B0A");
                string results = Regex.Replace(hash, @"((?<=-|^)[^1-9]*)|((?'z'0)[0A-E]*((?=[1-9])|(?'-z'(?=[F-L.]|$))))|((?'b'[F-L])(?'z'0)[0A-L]*((?=[1-9])|(?'-z'(?=[.]|$))))", "${b}${z}");
                hash = Regex.Replace(results, ".", delegate (Match m) { return "负点空〇一二三四五六七八九空空空空空空空分角十百千万亿兆京垓秭穰"[m.Value[0] - '-'].ToString(); });
                if (hash.Substring(hash.Length - 1, 1) == "点")
                {
                    hash = hash.Replace("点", "");
                    return hash;
                }
                else
                {
                    hash = hash.Replace("角", "").Replace("分", "");
                    return hash;
                }
            }
            catch (Exception)
            {
                return "〇";
            }
        }
    }
}