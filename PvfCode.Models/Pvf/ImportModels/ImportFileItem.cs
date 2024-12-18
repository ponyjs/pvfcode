namespace PvfCode.Models.Pvf.ImportModels
{
    /// <summary>
    /// 要导入的本地文件信息
    /// </summary>
    public class ImportFileItem
    {
        /// <summary>
        /// 目录名称
        /// </summary>
        public readonly string DirPath;

        private readonly int DirLight;

        /// <summary>
        /// 文件在磁盘的完整路径
        /// </summary>
        public readonly string FullPath;

        /// <summary>
        /// 7Z文件的 文件索引
        /// </summary>
        public int? IndexForm7zip { get; set; }

        public ImportFileItem(string fullPath, string dirPath, int? indexForm7zip = null)
        {
            this.FullPath = fullPath;
            this.DirPath = dirPath;
            DirLight = DirPath.Length;
            IndexForm7zip = indexForm7zip;

        }


        /// <summary>
        /// 文件名
        /// </summary>
        public string FilePath
        {
            get
            {
                return FullPath.Remove(0, DirLight);
            }
        }

        /// <summary>
        /// 要导入的完整路径
        /// </summary>
        public string TreeFullPath { get; set; }
        /// <summary>
        /// 扩展名
        /// </summary>
        public string Extension
        {

            get
            {
                return System.IO.Path.GetExtension(TreeFullPath);
            }
        }

    }
}