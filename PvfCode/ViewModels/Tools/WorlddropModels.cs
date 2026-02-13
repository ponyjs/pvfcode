using DevExpress.Mvvm;
using Swordfish.NET.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows.Media;

namespace PvfCode.ViewModels.Tools
{
    /// <summary>
    /// 全局掉落等级数据
    /// </summary>
    public class WorlddropLevelData : ViewModelBase
    {
        /// <summary>
        /// 等级
        /// </summary>
        public int Level
        {
            get { return GetProperty(() => Level); }
            set { SetProperty(() => Level, value); }
        }

        /// <summary>
        /// 掉落物品列表
        /// </summary>
        public ConcurrentObservableCollection<WorlddropItemData> Items { get; set; }

        /// <summary>
        /// 物品数量
        /// </summary>
        public int ItemCount => Items?.Count ?? 0;

        public WorlddropLevelData()
        {
            Items = new ConcurrentObservableCollection<WorlddropItemData>();
            Items.CollectionChanged += Items_CollectionChanged;
        }

        private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged(nameof(ItemCount));
        }

        public WorlddropLevelData(int level) : this()
        {
            Level = level;
        }

        public WorlddropLevelData(int level, List<WorlddropItemData> items) : this(level)
        {
            if (items != null)
            {
                Items.AddRange(items);
            }
        }

        /// <summary>
        /// 更新物品数量
        /// </summary>
        public void UpdateItemCount()
        {
            RaisePropertyChanged(nameof(ItemCount));
        }
    }

    /// <summary>
    /// 全局掉落物品数据
    /// </summary>
    public class WorlddropItemData : ViewModelBase
    {
        /// <summary>
        /// 物品代码
        /// </summary>
        public int ItemCode
        {
            get { return GetProperty(() => ItemCode); }
            set
            {
                SetProperty(() => ItemCode, value);
                RaisePropertyChanged(nameof(ItemName));
                RaisePropertyChanged(nameof(ItemImage));
            }
        }

        /// <summary>
        /// 掉落权重
        /// </summary>
        public int DropWeight
        {
            get { return GetProperty(() => DropWeight); }
            set { SetProperty(() => DropWeight, value); }
        }

        /// <summary>
        /// 物品名称
        /// </summary>
        public string ItemName
        {
            get
            {
                var pvf = AppCore.ViewModelBase.PVF;
                var lstNames = new List<string> { "equipment", "stackable" };
                string filePath = pvf.ListFileTable.ItemCodeConvertFilePath(lstNames, ItemCode);
                if (filePath == null)
                {
                    return $"[未知代码:{ItemCode}]";
                }
                string name = pvf.GetItemName(filePath);
                return string.IsNullOrEmpty(name) ? "[无名称]" : name.Replace("\r\n", string.Empty);
            }
        }

        /// <summary>
        /// 物品图标
        /// </summary>
        public ImageSource ItemImage
        {
            get
            {
                var pvf = AppCore.ViewModelBase.PVF;
                var lstNames = new List<string> { "equipment", "stackable" };
                string filePath = pvf.ListFileTable.ItemCodeConvertFilePath(lstNames, ItemCode);
                if (filePath == null) return null;
                if (pvf.FileList.TryGetValue(filePath, out var file))
                {
                    return ImagePack2Service.Instance.TreeGetIcon(pvf, file, out var source) ? source : null;
                }
                return null;
            }
        }

        public WorlddropItemData()
        {
        }

        public WorlddropItemData(int itemCode, int dropWeight)
        {
            ItemCode = itemCode;
            DropWeight = dropWeight;
        }

        /// <summary>
        /// 复制
        /// </summary>
        public WorlddropItemData Clone()
        {
            return new WorlddropItemData(ItemCode, DropWeight);
        }
    }
}
