namespace Utools
{
    public class ProgressNumBase
    {
        /// <summary>
        /// 计算进度
        /// </summary>
        /// <param name="nValue"></param>
        /// <param name="nMaxValue"></param>
        /// <returns></returns>
        public static int GetProgressNum(int nValue, int nMaxValue)
        {
            var num = nValue * 100 / nMaxValue;
            return num;
        }
    }
}