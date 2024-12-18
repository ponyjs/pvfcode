using System.ComponentModel.DataAnnotations;
using System.Windows.Media;

namespace PvfCode.ViewModels.SearchPvf
{
    /// <summary>
    /// 代码搜索器 搜索结果
    /// </summary>
    public class ItemCodeSearchResult : ModelBase
    {
        private readonly PvfFile? File;

        public ItemCodeSearchResult(string fullPath)
        {
            this.FullPath = fullPath;
            File = AppCore.ViewModelBase.PVF.GetFile(fullPath);
        }

        public string ItemCode
        {
            get
            {
                if (this.File == null)
                {
                    return null;
                }
                return this.File.ItemCode == null ? null : this.File.ItemCode.ToString();
            }
        }

        public string ItemName
        {
            get
            {
                if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
                {
                    return null;
                }
                return AppCore.ViewModelBase.PVF.GetItemName(this.File);
            }
        }

        public ImageSource ItemImage
        {
            get
            {
                if (this.File == null) return null;
                return ImagePack2Service.Instance.TreeGetIcon(AppCore.ViewModelBase.PVF, this.File, out var source) ? source : null;
            }
        }

        public string FullPath { get; set; }
    }
}