using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfParsingNew;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Services.PreviewPvfFileFolder.NpcShop
{
    public class NpcShopPreviewViewModel : FilePreviewDataBase
    {
        public NpcShopPreviewViewModel(PvfGroup pvf, PvfFile file, ImageSource? imageSource = null) : base(pvf, file, imageSource)
        {
            NpcId = -1;
            this.Items = new();
        }

        public int NpcId { get; set; }

        public string NpcName
        {
            get
            {
                if (this.NpcId == -1) return "未设定NPC";
                var npcFile = Pvf.ListFileTable.ItemCodeConvertPvfFile(this.Pvf, this.NpcId, new string[] { "npc" });
                if (npcFile == null) return $"未知NPC：{this.NpcId}";
                return Pvf.GetItemName(npcFile);
            }
        }

        public ConcurrentObservableCollection<NpcTabItemViewModel> Items { get; set; }

        //预览页面初始化
        [Command]
        public void OnPreviewLoaded()
        {
            Task.Run(Init);
        }

        [Command]
        public void OnOpenNpcShopEditor()
        {
            var logger = AppSetting.Instance.GetIlogger();
            if (this.File == null) return;

            logger?.OpenNpcShopEditor(this.File.FileName);
        }

        private void Init()
        {
            if (this.Items?.Any() == true) return;

            var logger = AppSetting.Instance.GetIlogger();
            if (this.File == null)
            {
                logger.Error("NPC商店预览创建失败 文件不能为NULL");
                return;
            }

            var sectionId = this.Pvf.Strtable.GetStringTableId("[sell item]");
            if (sectionId == -1 || !File.FindSectionIndex(sectionId, out int index))
            {
                this.Items = new();
                return;
            }

            var data = File.Data;
            var itemCodes = new List<int>();
            StringBuilder err = new StringBuilder();
            for (int i = index + 5; i < File.DataLen; i += 5)
            {
                var type = data[i];
                if (data[i] == 5)
                {
                    break;
                }
                else if (type == 2 && i < File.DataLen)
                {
                    itemCodes.Add(BitConverter.ToInt32(File.Data, i + 1));
                }
                else
                {
                    err.AppendLine($"商店物品数据类型只能是int 已忽略该值类型：{type} file://{File.FileName}");
                    //不是INT
                    //return false;
                }
            }
            if (err.Length > 0)
            {
                logger.Error(err.ToString());
            }
            //获取NPCID
            if (File.GetNpcId(this.Pvf, out var npcId))
            {
                this.NpcId = npcId;
                this.RaisePropertyChanged(nameof(NpcName));
            }

            //获取tabNames

            if (!File.GetSectionTypeIsStrArray(this.Pvf, "[tab name]", out var tabNames))
            {
                tabNames = new List<string>();
            }

            int tabIndex = 0;

            ConcurrentObservableCollection<NpcShopPreviewItem> items = new();
            List<NpcTabItemViewModel> shopData = new();

            shopData.Add(new NpcTabItemViewModel(CreateTabName(tabNames, tabIndex), items) { IsSelected = true });

            itemCodes.ForEach(code =>
            {
                if (code == -2)//翻页
                {
                    items = new();
                    tabIndex += 1;
                    shopData.Add(new NpcTabItemViewModel(CreateTabName(tabNames, tabIndex), items));
                }
                else
                {
                    items.Add(new NpcShopPreviewItem(code, this.Pvf));
                }
            });
            this.Items.AddRange(shopData);
        }

        public static bool Create(PvfFile file, PvfGroup pvf, out NpcShopPreviewViewModel? npcShopPreviewViewModel)
        {
            npcShopPreviewViewModel = null;
            if (file == null) return false;
            npcShopPreviewViewModel = new NpcShopPreviewViewModel(pvf, file, null);
            return true;
        }

        private static string CreateTabName(List<string> tabNames, int index)
        {
            string name = "商店";
            if (tabNames?.Any() == true && index < tabNames.Count)
            {
                name = tabNames[index];
                if (string.IsNullOrEmpty(name))
                {
                    name = "商店";
                }
            }
            return name;
        }
    }

    public class NpcTabItemViewModel : ViewModelBase
    {
        public string Title { get; set; }

        public ConcurrentObservableCollection<NpcShopPreviewItem> Items { get; set; }

        public NpcShopPreviewItem CurrentItem { get; set; }

        public bool IsSelected
        {
            get { return GetProperty(() => IsSelected); }
            set { SetProperty(() => IsSelected, value); }
        }

        public NpcTabItemViewModel(string title, ConcurrentObservableCollection<NpcShopPreviewItem> items)
        {
            Title = title;
            Items = items;
            if (Items == null)
            {
                Items = new();
            }
        }
    }

    public class NpcShopPreviewItem : ViewModelBase
    {
        private readonly PvfGroup Pvf;

        private PvfFile? File
        {
            get
            {
                if (this.ItemCode == -1 || this.ItemCode == -2) return null;
                return Pvf.ListFileTable.ItemCodeConvertPvfFile(this.Pvf, ItemCode);
            }
        }

        public int ItemCode
        { get { return GetProperty(() => ItemCode); } set { SetProperty(() => ItemCode, value); } }

        public ImageSource ImageSource
        {
            get
            {
                var file = this.File;
                if (file == null) return null;
                ImagePack2Service.Instance.TreeGetIcon(this.Pvf, file, out var img);

                return img == null ? AppSetting.Instance.GetRes().ReadNull : img;
            }
        }

        /// <summary>
        /// 装备是否为封装
        /// </summary>
        public bool EquIsSealing
        {
            get
            {
                var file = this.File;
                if (file == null || file.FileType != PvfFileType.equ) return false;
                return file.GetAttachType(this.Pvf, out var val) && val == AttachType.sealing;
            }
        }

        public bool IsNull
        {
            get
            {
                return this.ItemCode == -1 || ItemCode == -2;
            }
        }

        public NpcShopPreviewItem(int itemCode, PvfGroup pvf)
        {
            this.ItemCode = itemCode; this.Pvf = pvf;
        }

        public NpcShopPreviewItem()
        {
            this.ItemCode = -1;
        }

        public FilePreviewDataBase? PreviewBase
        {
            get
            {
                if (this.IsNull) return null;
                var file = this.File;
                if (file == null) return null;
                ImagePack2Service.Instance.TreeGetIcon(this.Pvf, file, out var img);
                return FilePreviewDataBase.Create(this.Pvf, file, img);
            }
        }

        [Command]
        public void OnOpenFile()
        {
            if (this.ItemCode == -1) return;

            var logger = AppSetting.Instance.GetIlogger();
            var file = this.File;
            if (file == null)
            {
                logger.Error($"代码对应文件不存在：{this.ItemCode}");
                return;
            }
            logger.OpenPvfFileDocument(file.FileName);
        }
    }
}