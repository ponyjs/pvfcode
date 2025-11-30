namespace PvfCode.Models.Pvf.Enums
{
    /// <summary>
    /// PVF编码
    /// </summary>
    public enum EncodingType
    {
        /// <summary>
        /// 中国台湾
        /// </summary>
        TW = 950,
        /// <summary>
        /// 中国大陆
        /// </summary>
        CN = 936,
        /// <summary>
        /// 韩国
        /// </summary>
        KR = 949,
        /// <summary>
        /// 日本
        /// </summary>
        JP = 932,
        /// <summary>
        /// UTF8
        /// </summary>
        UTF8 = 65001,
        /// <summary>
        /// Unicode
        /// </summary>
        Unicode = 1200
    }
    public enum PvfVersionType
    {
        V70_85 = 70,
        V86_90 = 86,
        V90_100 = 90,
        V110_NOW = 110,
        
    }
}