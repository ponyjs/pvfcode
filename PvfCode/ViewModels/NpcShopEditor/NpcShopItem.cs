using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PreviewPvfFileFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Navigation;

namespace PvfCode.ViewModels.NpcShopEditor
{
    /// <summary>
    /// NPC商店物品
    /// </summary>
    public class NpcShopItem : ViewModelBase
    {
        public PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        public virtual PvfFile? File
        {
            get
            {
                if (this.ItemCode == -1 || this.ItemCode == -2) return null;
                return Pvf.ListFileTable.ItemCodeConvertPvfFile(this.Pvf, ItemCode);
            }
        }

        public virtual int ItemCode
        {
            get
            {
                return GetProperty(() => ItemCode);
            }

            set
            {
                SetProperty(() => ItemCode, value);

                this.RaisePropertyChanged(nameof(ItemName));
                this.RaisePropertyChanged(nameof(ImageSource));
                this.RaisePropertyChanged(nameof(EquIsSealing));
            }
        }

        public string? ItemName
        {
            get
            {
                var file = this.File;
                if (file == null) return null;
                return this.Pvf.GetItemName(file);
            }
        }

        public virtual ImageSource? ImageSource
        {
            get
            {
                if (this.ItemCode == -1) return null;
                var file = this.File;
                if (file == null) return Res.Instance.ReadNull;
                ImagePack2Service.Instance.TreeGetIcon(this.Pvf, file, out var img);
                return img == null ? Res.Instance.ReadNull : img;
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

        public NpcShopItem(int itemCode)
        {
            this.ItemCode = itemCode;
        }

        public NpcShopItem()
        {
            this.ItemCode = -1;
        }

        public FilePreviewDataBase? PreviewBase
        {
            get
            {
                //return null;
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

    /// <summary>
    /// 商店物品列表源使用
    /// </summary>
    public class NpcShopItemSource : NpcShopItem
    {
        public override int ItemCode
        {
            get
            {
                return this.File.ItemCode == null ? -1 : this.File.ItemCode.Value;
            }
        }

        public override PvfFile? File { get; }

        //public override ImageSource ImageSource
        //{
        //    get
        //    {
        //        var file = this.File;
        //        if (file == null) return null;
        //        ImagePack2Service.Instance.TreeGetIcon(this.Pvf, file, out var img);
        //        return img;
        //    }
        //}

        public NpcShopItemSource(PvfFile file)
        {
            this.File = file;
        }
    }
}