namespace PvfCode.ViewModels.TreeFolder
{
    public enum TreeViewType
    {
        FileList,
        SearchResult,
        SelectFolder,
        ExtractFiles,
        SelectFiles,
        ImportFiles,

        /// <summary>
        /// 批处理
        /// </summary>
        BatchOperation,

        /// <summary>
        /// 批处理详情日志
        /// </summary>
        BatchOperationLog,

        PvfDiffLeft,

        /// <summary>
        /// PVF差异比较器
        /// </summary>
        PvfDiffRight,

        /// <summary>
        /// 文件资源管理器注释
        /// </summary>
        FileListDescription
    }
}