using PvfCode.Dot;

namespace PvfCode.Services.PvfRelease
{
    /// <summary>
    /// 发布PVF封包服务器模式
    /// </summary>
    public class ServicePvfReleaseToServer : PvfReleaseBase
    {
        public ServicePvfReleaseToServer(PvfGroup pvf) : base(pvf)
        {
        }

        public override async Task<ResultData> Start()
        {
            var status = await DeleteNutFiles(); if (status.IsError) return status;
            await ClearFilesData(Pvf.GetFiles(PvfFileType.obj).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.til).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.als).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.atk).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.act).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.ai).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.ptl).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.ani).ToArray());
            await ClearFilesData(Pvf.GetFiles(PvfFileType.ani).ToArray());

            return new ResultData();
        }

        //删除nut文件夹
        private Task<ResultData> DeleteNutFiles()
        {
            var nutFiles = Pvf.GetFiles("sqr");
            if (nutFiles != null)
            {
                Pvf.DeleteFiles(nutFiles);
            }
            return Task.FromResult(new ResultData());
        }

        private Task ClearFilesData(IEnumerable<string> fileList)
        {
            if (fileList == null)
            {
                return Task.CompletedTask;
            }
            lock (this)
            {
                foreach (var filePath in fileList)
                {
                    if (this.Pvf.FileList.TryGetValue(filePath, out var file))
                    {
                        Pvf.FileList.Remove(filePath);
                        var files = new PvfFile(filePath);
                        Pvf.InitFileEntity(files);
                        Pvf.FileList.Add(filePath, files);
                    }
                }
            }
            return Task.CompletedTask;
        }

        public override async Task<ResultData> Start(PvfReleaseClientOptions options)
        {
            //修复服务器模式发布时报错
            return await Start();
        }
    }
}