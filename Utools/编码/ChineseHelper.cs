namespace Utools
{
    public static class ChineseHelper
    {
        //private static OpenCC.NET.OpenChineseConverter OpenChineseConverter = new OpenCC.NET.OpenChineseConverter();

        /// <summary>
        ///     将字符转换成简体中文
        /// </summary>
        /// <param name="source">输入要转换的字符串</param>
        /// <returns>转换完成后的字符串</returns>
        public static string ToSimplified(string source)
        {
            if (source == null) return null;
            return StrConvert.Convert(source, StrConvert.ConvertType.ToSimplified);

            //这个用的是OpenCC.NET1.0.1
            //return OpenChineseConverter.ToSimplifiedFromTaiwan(source);
        }

        /// <summary>
        ///     将字符转换为繁体中文
        /// </summary>
        /// <param name="source">输入要转换的字符串</param>
        /// <returns>转换完成后的字符串</returns>
        public static string ToTraditional(string source)
        {
            if (source == null) return null;
            return StrConvert.Convert(source, StrConvert.ConvertType.ToTraditional);

            //这个用的是OpenCC.NET1.0.1
            //return OpenChineseConverter.ToTaiwanFromSimplified(source);
        }
    }
}