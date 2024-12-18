using System;

namespace Utools
{
    public static class TimeHelper
    {
        /// <summary>
        /// 获取时间戳毫秒
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalMilliseconds).ToString();
        }
        /// <summary>
        /// 获取时间是多久以前
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static string DateStringFromNow(this DateTime dt)
        {
            TimeSpan span = DateTime.Now - dt;
            if (span.TotalDays > 60)
            {
                return dt.ToShortDateString();
            }
            else
            if (span.TotalDays > 30)
            {
                return "1个月前";
            }
            else
            if (span.TotalDays > 14)
            {
                return "2周前";
            }
            else
            if (span.TotalDays > 7)
            {
                return "1周前";
            }
            else
            if (span.TotalDays > 1)
            {
                return string.Format("{0}天前", (int)Math.Floor(span.TotalDays));
            }
            else
            if (span.TotalHours > 1)
            {
                return string.Format("{0}小时前", (int)Math.Floor(span.TotalHours));
            }
            else
            if (span.TotalMinutes > 1)
            {
                return string.Format("{0}分钟前", (int)Math.Floor(span.TotalMinutes));
            }
            else
            if (span.TotalSeconds >= 1)
            {
                return string.Format("{0}秒前", (int)Math.Floor(span.TotalSeconds));
            }
            else
            {
                return "1秒前";
            }
        }

        /// <summary>
        /// 数字类型的时间转换 20210425202144
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static DateTime NumTimeToTime(this string str)
        {
            try
            {
                return Convert.ToDateTime($"{str[0]}{str[1]}{str[2]}{str[3]}-{str[4]}{str[5]}-{str[6]}{str[7]} {str[8]}{str[9]}:{str[10]}{str[11]}:{str[12]}{str[13]}");
            }
            catch (Exception)
            {
                return DateTime.Now.AddDays(-10000);
            }
        }

        /// <summary>
        /// 转换成数字类型的时间 20210425202144
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ToNumTime(this DateTime date)
        {
            return date.ToString("yyyMMddHHmmss");
        }

        /// <summary>
        /// 10位时间戳转为C#格式时间
        /// </summary>
        /// <param name=”timeStamp”></param>
        /// <returns></returns>
        public static DateTime ConvertStringToDateTime2(this string timeStamp)
        {
            Int64 begtime = Convert.ToInt64(timeStamp) * 10000000;
            DateTime dt_1970 = new DateTime(1970, 1, 1, 8, 0, 0);
            long tricks_1970 = dt_1970.Ticks;//1970年1月1日刻度
            long time_tricks = tricks_1970 + begtime;//日志日期刻度
            DateTime dt = new DateTime(time_tricks);//转化为DateTime
            return dt;
        }

        /// <summary>
        /// 将秒 转换为 天 时 分 秒
        /// </summary>
        /// <param name="SS"></param>
        /// <returns></returns>
        public static string TimeSStoDay(this string SS)
        {
            if (SS == "")
            {
                return "0";
            }
            try
            {
                int SSint = Convert.ToInt32(SS);
                TimeSpan ts = new TimeSpan(0, 0, SSint);
                if (ts.TotalHours > 24)
                {
                    int day = SSint / (3600 * 24);
                    int hour = SSint % (3600 * 24) / 3600;
                    int min = SSint % 3600 / 60;
                    int sec = SSint % 60;
                    return $"{day}天{hour}小时{min}分钟{sec}秒";
                }
                else
                {
                    return (int)ts.TotalHours + "小时" + ts.Minutes + "分钟" + ts.Seconds + "秒";
                }
            }
            catch (Exception)
            {
                return "计算出错";
            }
        }

        /// <summary>
        /// 将时间转换为 小时制 HH:mm:ss
        /// </summary>
        /// <returns></returns>
        public static string ToHoursStr(DateTime time)
        {
            return time.ToString("[HH:mm:ss]");
        }

        /// <summary>
        /// 取得日志时间 yyy_MM_dd_HH_mm_ss
        /// </summary>
        /// <returns></returns>
        public static string ToLogTime(this DateTime time)
        {
            return time.ToString("yyy_MM_dd_HH_mm_ss");
        }

        /// <summary>
        /// 将时间转换为：yyy-MM-dd HH:mm:ss
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToTimeStr(this DateTime time)
        {
            return time.ToString("yyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 获取当天时间：yyyy-MM-dd
        /// </summary>
        /// <returns></returns>
        public static string ToDayStr(this DateTime time)
        {
            return time.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 时间 增加天数 返回yyyy-MM-dd HH:mm:ss
        /// </summary>
        /// <param name="strtime"></param>
        /// <param name="X"></param>
        /// <returns></returns>
        public static string AddDayNumber(this DateTime time, int X)
        {
            DateTime XMinutesrLater = time.AddDays(X); // X天以后的时间，即在当前时间基础上增加X天
            return XMinutesrLater.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 当前日期 年-月-日
        /// </summary>
        public static string DayNow
        {
            get
            {
                return DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        /// <summary>
        /// 当前时间 时:分:秒
        /// </summary>
        public static string HourNow
        {
            get
            {
                return DateTime.Now.ToString("HH:mm:ss");
            }
        }
    }
}