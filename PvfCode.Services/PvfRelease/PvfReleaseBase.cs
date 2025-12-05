using PvfCode.Dot;

namespace PvfCode.Services.PvfRelease
{
    /// <summary>
    /// PVF发布基类
    /// </summary>
    public abstract class PvfReleaseBase
    {
        public readonly PvfGroup Pvf;

        public PvfReleaseBase(PvfGroup pvf)
        {
            Pvf = pvf;
        }

        public abstract Task<ResultData> Start();

        public abstract Task<ResultData> Start(PvfReleaseClientOptions options);

        /// <summary>
        /// 在根节点写入10W个空白文件
        /// 
        /// 
        /// 
        /// 
        /// 
        /// 
        /// </summary>
        /// <returns></returns>
        /// 

        public Task WriteBlankFiles()
        {
            return Task.CompletedTask;

            for (int i = 0; i < 2000000; i++)
            {
                string root = Utools.StrHelper.GetRandomString(12, true, true);
                string name = Utools.StrHelper.GetRandomString(8, true, true) + ".txt";
                string filePath = $"{root}/{name}";
                Pvf.InitFileEntity(new PvfFile(filePath));
                Pvf.FileList.Add(filePath, new PvfFile(filePath));
               
            }
            return Task.CompletedTask;
        }
    }
}