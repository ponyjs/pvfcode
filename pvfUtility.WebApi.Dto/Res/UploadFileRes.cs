namespace pvfUtility.WebApi.Dto.Res
{
    /// <summary>
    /// 导入文件请求数据
    /// </summary>
    public class ImportFileRes
    {
        /// <summary>
        /// Pvf文件路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// PVF文件内容
        /// </summary>
        public string FileContent { get; set; }
    }
}