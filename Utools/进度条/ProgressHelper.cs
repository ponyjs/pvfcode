namespace Utools
{
    public class ProgressHelper
    {
        public static float GetProgressNum(int nValue, int nMaxValue)
        {
            var num = nValue / (float)nMaxValue;
            return num;
        }
    }
}