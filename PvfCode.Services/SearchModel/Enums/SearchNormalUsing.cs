namespace PvfCode.Services.SearchModel
{
    public enum SearchNormalUsing
    {
        /// <summary>
        /// 普通
        /// </summary>
        None,

        /// <summary>
        /// 模糊搜索
        /// </summary>
        Like,

        /// <summary>
        /// 正则表达式
        /// </summary>
        Regex
    }
}