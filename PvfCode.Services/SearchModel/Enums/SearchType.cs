namespace PvfCode.Services.SearchModel
{
    /// <summary>
    /// PVF全局搜索类型
    /// </summary>
    public enum SearchType
    {
        /// <summary>
        /// 整数  浮点数
        /// </summary>
        Num,

        /// <summary>
        /// 字符串 链接字符串
        /// </summary>
        Strings,

        /// <summary>
        /// 文件名
        /// </summary>
        FileName,

        /// <summary>
        /// 脚本文件内容
        /// </summary>
        ScriptContent,

        /// <summary>
        /// 名称
        /// </summary>
        Name
    }
}