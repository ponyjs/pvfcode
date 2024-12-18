namespace PvfCode.Models.Pvf.Enums
{
    /// <summary>
    /// 文件冲突处理枚举
    /// </summary>
    public enum FileOperation
    {
        /// <summary>
        /// 覆盖
        /// </summary>
        Cover,

        /// <summary>
        /// 重命名
        /// </summary>
        Rename,

        /// <summary>
        /// 跳过
        /// </summary>
        Skip,

        /// <summary>
        /// 终止
        /// </summary>
        Cancel
    }
}