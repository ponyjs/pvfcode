namespace pvfUtility.WebApi.Dto
{
    /// <summary>
    /// 批量删除文件返回结果
    /// </summary>
    public class DeleteFilesResultDto
    {
        /// <summary>
        /// 删除成功的文件集合
        /// </summary>
        public IEnumerable<string> SuccessFiles { get; set; }

        /// <summary>
        /// 文件不存在的文件集合
        /// </summary>
        public IEnumerable<string> ErrorFiles { get; set; }
    }
}