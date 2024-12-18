using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Utools
{
    public static class StrHelper
    {
        public static float ToFloat(this string value)
        {
            return float.TryParse(value, out float val) ? val : 0;
        }
        // 方法 如果字符串是浮点数 则保留两位小数
        public static string ToFloat2(this string value)
        {
            if(value == null)return value;
            return float.TryParse(value, out float val) ? val.ToString("f2") : value;
        }
        public static double ToDouble(this string value)
        {
            return double.TryParse(value, out double val) ? val : 0;
        }

        /// <summary>
        /// 字符串掩码
        /// </summary>
        /// <param name="s">字符串</param>
        /// <param name="mask">掩码符</param>
        /// <returns></returns>
        public static string Mask(this string s, char mask = '*')
        {
            if (string.IsNullOrWhiteSpace(s?.Trim()))
            {
                return s;
            }
            s = s.Trim();
            string masks = mask.ToString().PadLeft(4, mask);
            return s.Length switch
            {
                >= 11 => Regex.Replace(s, "(.{3}).*(.{4})", $"$1{masks}$2"),
                10 => Regex.Replace(s, "(.{3}).*(.{3})", $"$1{masks}$2"),
                9 => Regex.Replace(s, "(.{2}).*(.{3})", $"$1{masks}$2"),
                8 => Regex.Replace(s, "(.{2}).*(.{2})", $"$1{masks}$2"),
                7 => Regex.Replace(s, "(.{1}).*(.{2})", $"$1{masks}$2"),
                6 => Regex.Replace(s, "(.{1}).*(.{1})", $"$1{masks}$2"),
                _ => Regex.Replace(s, "(.{1}).*", $"$1{masks}")
            };
        }

        /// <summary>
        /// 判断字符串中是否包含中文
        /// </summary>
        /// <param name="str">需要判断的字符串</param>
        /// <returns>判断结果</returns>
        public static bool HasChinese(this string str)
        {
            return Regex.IsMatch(str, @"[\u4e00-\u9fa5]");
        }

        #region 服务端加解密

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="encryptStr"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string TextEncrypt(this string encryptStr, string key)
        {
            var bt = Encoding.Default.GetBytes(encryptStr);
            var base64Str = Convert.ToBase64String(bt);
            key = EncryptToMD5string(key);
            byte[] keyArray = Encoding.UTF8.GetBytes(key);
            byte[] toEncryptArray = Encoding.UTF8.GetBytes(base64Str);
            //RijndaelManaged rDel = new RijndaelManaged();
            SymmetricAlgorithm rDel = Aes.Create();
            rDel.Key = keyArray;
            rDel.Mode = CipherMode.ECB;
            rDel.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = rDel.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="decryptStr"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string TextDecrypt(this string decryptStr, string key)
        {
            key = EncryptToMD5string(key);
            byte[] keyArray = UTF8Encoding.UTF8.GetBytes(key);
            byte[] toEncryptArray = Convert.FromBase64String(decryptStr);
            //RijndaelManaged rDel = new RijndaelManaged();
            SymmetricAlgorithm rDel = Aes.Create();
            rDel.Key = keyArray;
            rDel.Mode = CipherMode.ECB;
            rDel.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = rDel.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            var td = UTF8Encoding.UTF8.GetString(resultArray);
            var str = Convert.FromBase64String(td);
            var sd = Encoding.Default.GetString(str);
            return sd;
        }

        private static byte[] EncryptToMD5(string str)
        {
            MD5 md5 = MD5.Create();
            byte[] str1 = System.Text.Encoding.UTF8.GetBytes(str);
            byte[] str2 = md5.ComputeHash(str1, 0, str1.Length);
            md5.Clear();
            (md5 as IDisposable).Dispose();
            return str2;
        }

        private static string EncryptToMD5string(string str)
        {
            byte[] bytHash = EncryptToMD5(str);
            string sTemp = "";
            for (int i = 0; i < bytHash.Length; i++)
            {
                sTemp += bytHash[i].ToString("X").PadLeft(2, '0');
            }
            return sTemp.ToLower();
        }

        #endregion 服务端加解密

        /// <summary>
        /// （批量）截取字符串中开始和结束字符串中间的字符串
        /// </summary>
        /// <param name="source">源字符串</param>
        /// <param name="startStr">开始字符串</param>
        /// <param name="endStr">结束字符串</param>
        /// <returns>中间字符串</returns>
        public static IEnumerable<string> SubstringMultiple(string source, string startStr, string endStr)
        {
            Regex rg = new Regex("(?<=(" + startStr + "))[.\\s\\S]*?(?=(" + endStr + "))", RegexOptions.Multiline | RegexOptions.Singleline);
            MatchCollection matches = rg.Matches(source);
            List<string> resList = new List<string>();
            foreach (Match item in matches)
                resList.Add(item.Value);
            return resList;
        }

        /// <summary>
        /// 特征查找替换
        /// </summary>
        /// <param name="text"></param>
        /// <param name="startText"></param>
        /// <param name="endText"></param>
        /// <param name="replaceText"></param>
        /// <returns></returns>
        private static bool TraitFindReplce(int startIndex, out int outStartIndex, string text, StringComparison stringComparison, string startText, string endText, string replaceText, out string newText)
        {
            if (text == null || text.Length == 0)
            {
                newText = null;

                outStartIndex = -1;
                return false;
            }
            if (startIndex > text.Length)
            {
                outStartIndex = -1;
                newText = text;
                return false;
            }

            outStartIndex = text.IndexOf(startText, startIndex, stringComparison);
            if (outStartIndex != -1)
            {
                int endIndex = text.IndexOf(endText, outStartIndex + startText.Length, stringComparison);
                if (endIndex != -1)
                {
                    endIndex += endText.Length;
                    text = text.Remove(outStartIndex, endIndex - outStartIndex);
                    newText = text.Insert(outStartIndex, replaceText);
                    return true;
                }
            }
            newText = text;

            return false;
        }

        public static bool TraitFindReplceMain(string text, StringComparison stringComparison, string startText, string endText, string replaceText, out string newText)
        {
            int startIndexMain = 0;
            bool success = TraitFindReplce(0, out startIndexMain, text, stringComparison, startText, endText, replaceText, out newText);
            int num = 0;
            while (success)
            {
                num++;
                success = TraitFindReplce(startIndexMain + replaceText.Length, out startIndexMain, newText, stringComparison, startText, endText, replaceText, out newText);
            }
            return num > 0;
        }

        public static string Transform(string data)
        {
            var result = data;
            const char nullChar = (char)0;
            const char cr = (char)13;
            const char lf = (char)10;
            const char tab = (char)9;

            result = result.Replace("\\r\\n", Environment.NewLine);
            result = result.Replace("\\r", cr.ToString());
            result = result.Replace("\\n", lf.ToString());
            result = result.Replace("\\t", tab.ToString());
            result = result.Replace("\\0", nullChar.ToString());

            return result;
        }

        /// <summary>
        /// 取文本右边内容
        /// </summary>
        /// <param name="str">文本</param>
        /// <param name="s">标识符</param>
        /// <returns>右边内容</returns>
        public static string GetRight(string str, string s)
        {
            string temp = str.Substring(str.IndexOf(s), str.Length - str.Substring(0, str.IndexOf(s)).Length);
            return temp;
        }

        /// <summary>
        /// 时间戳转为 "yyyy-MM-dd HH:mm:ss" 格式时间
        /// </summary>
        /// <param name=”timeStamp”></param>
        /// <returns></returns>
        public static DateTime ConvertStringToDateTime2(string timeStamp)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(timeStamp + "0000");
            TimeSpan toNow = new TimeSpan(lTime);

            DateTime data1 = dtStart.Add(toNow);
            return data1;
        }

        ///<summary>
        ///取出文本中间内容
        ///<summary>
        ///<param name="left">左边文本</param>
        ///<param name="right">右边文本</param>
        ///<param name="text">全文本</param>
        ///<return>完事返回成功文本|没有找到返回空</return>
        public static string Between(string text, string left, string right)
        {
            if (text == "" || text == null)
            {
                return "";
            }
            //判断是否为null或者是empty
            if (string.IsNullOrEmpty(left))
                return "";
            if (string.IsNullOrEmpty(right))
                return "";
            if (string.IsNullOrEmpty(text))
                return "";
            //判断是否为null或者是empty

            int Lindex = text.IndexOf(left); //搜索left的位置

            if (Lindex == -1)
            { //判断是否找到left
                return "";
            }

            Lindex += left.Length; //取出left右边文本起始位置

            int Rindex = text.IndexOf(right, Lindex);//从left的右边开始寻找right

            if (Rindex == -1)
            {//判断是否找到right
                return "";
            }

            return text[Lindex..Rindex];//返回查找到的文本
        }

        /// <summary>
        /// 生成指定长度的随机字母数字组合
        /// </summary>
        /// <returns></returns>
        public static string GetRandomStr(int lengTh)
        {
            string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            Random randrom = new Random((int)DateTime.Now.Ticks);
            string str = "";
            for (int i = 0; i < lengTh; i++)
            {
                str += chars[randrom.Next(chars.Length)];
            }
            return str;
        }

        ///<summary>
        ///生成真随机字符串
        ///</summary>
        ///<param name="length">目标字符串的长度</param>
        ///<param name="useNum">是否包含数字，1=包含，默认为包含</param>
        ///<param name="useLow">是否包含小写字母，1=包含，默认为包含</param>
        ///<param name="useUpp">是否包含大写字母，1=包含，默认为包含</param>
        ///<param name="useSpe">是否包含特殊字符，1=包含，默认为不包含</param>
        ///<param name="custom">要包含的自定义字符，直接输入要包含的字符列表</param>
        ///<returns>指定长度的随机字符串</returns>
        public static string GetRandomString(int length, bool useNum = false, bool useLow = false, bool useUpp = false, bool useSpe = false, string custom = null)
        {
            byte[] b = new byte[4];
#pragma warning disable SYSLIB0023 // 类型或成员已过时
            new RNGCryptoServiceProvider().GetBytes(b);
#pragma warning restore SYSLIB0023 // 类型或成员已过时
            Random r = new Random(BitConverter.ToInt32(b, 0));
            string s = null, str = custom;
            if (useNum == true) { str += "0123456789"; }
            if (useLow == true) { str += "abcdefghijklmnopqrstuvwxyz"; }
            if (useUpp == true) { str += "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; }
            if (useSpe == true) { str += "_*"; }
            for (int i = 0; i < length; i++)
            {
                s += str.Substring(r.Next(0, str.Length - 1), 1);
            }
            return s;
        }

        /// <summary>
        /// 取中间文本 + static string GetMiddleStr(string oldStr,string preStr,string nextStr)
        /// </summary>
        /// <param name="oldStr">原文</param>
        /// <param name="strLeft">前文</param>
        /// <param name="strRight">后文</param>
        /// <returns></returns>
        public static string GetMiddleStr(string oldStr, string strLeft, string strRight)
        {
            if (oldStr == null || oldStr.Length == 0)
            {
                return string.Empty;
            }

            int indexLeft = oldStr.IndexOf(strLeft);
            if (indexLeft == -1) return string.Empty;
            int indexRight = oldStr.IndexOf(strRight, indexLeft + 1);
            if (indexRight == -1) return string.Empty;
            int length = indexRight - indexLeft - 1;
            if (length < 0)
            {
                return string.Empty;
            }
            return oldStr.Substring(indexLeft + 1, length);
        }

        /// <summary>
        /// 确定指定字符在字符串出现的次数
        /// </summary>
        /// <returns></returns>
        public static int IndexOfCharIsStrNumber(string Str, string Search)
        {
            int count = 0; //计数器
            for (int i = 0; i < Str.Length - Search.Length; i++)
            {
                if (Str.Substring(i, Search.Length) == Search)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// 从字符串提取数字
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string ExtractANumberFromString(string str)
        {
            string result = System.Text.RegularExpressions.Regex.Replace(str, @"[^0-9]+", "");
            return result;
        }
    }
}