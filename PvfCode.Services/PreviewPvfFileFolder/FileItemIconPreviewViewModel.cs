using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    /// <summary>
    /// 文件预览 二次弹窗 显示的物品图标列表数据
    /// </summary>
    public class FileItemIconPreviewViewModel
    {
        //private ImageSource? _ImageSource;

        public ImageSource? ImageSource
        {
            get
            {
                //return null;
                ImagePack2Service.Instance.TreeGetIcon(this.Pvf, this.File, out var _ImageSource);
                return _ImageSource;
            }
        }

        public int ItemCount { get; set; }

        public readonly PvfFile File;

        private readonly PvfGroup Pvf;

        public FilePreviewDataBase PreviewBase
        {
            get
            {
                return FilePreviewDataBase.Create(Pvf, File, ImageSource);
            }
        }

        public FileItemIconPreviewViewModel(PvfGroup pvf, PvfFile file, int itemCount)
        {
            this.Pvf = pvf; this.File = file;
            this.ItemCount = itemCount;
        }

        /// <summary>
        /// 创建 物品列表预览 LIST
        /// </summary>
        /// <param name="files"></param>
        /// <param name="pvf"></param>
        /// <returns></returns>
        public static List<FileItemIconPreviewViewModel> Create(List<KeyValuePair<int, PvfFile>> files, PvfGroup pvf)
        {
            List<FileItemIconPreviewViewModel> result = new List<FileItemIconPreviewViewModel>();
            if (files == null)
            {
                return result;
            }
            files.ForEach(file =>
            {
                result.Add(new FileItemIconPreviewViewModel(pvf, file.Value, file.Key));
            });
            return result;
        }

    }
}