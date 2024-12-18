using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;

namespace PvfCode.Services.PreviewPvfFileFolder.Stackable.Models
{
    /// <summary>
    /// 可选属性的时装礼包
    /// </summary>
    public class Usable_cera_package : ViewModelBase
    {
        public List<package_data> Items { get; set; }
        private readonly PvfGroup Pvf;
        private readonly PvfFile File;

        public Usable_cera_package(List<int> datas, PvfFile file, PvfGroup pvf)
        {
            this.Pvf = pvf; this.File = file;
            if (datas == null || datas.Count == 0 || datas.Count % 2 != 0)
            {
                var logger = AppSetting.Instance.GetIlogger();
                logger.Error($"数据长度不正确 [package data] file://{file.FileName}");
                return;
            }
            Items = new List<package_data>();
            for (int i = 0; i < datas.Count; i += 2)
            {
                Items.Add(new package_data(datas[i], datas[i + 1], pvf));
            }
        }

        [Command]
        public void OnOpenAllFiles()
        {
            if (Items?.Any() == true)
            {
                List<PvfFile> files = new List<PvfFile>() { this.File };
                var logger = AppSetting.Instance.GetIlogger();
                Items.ForEach(it =>
                {
                    var file = it.GetFile();
                    if (file == null)
                    {
                        logger.Error($"找不到对应文件 代码：{it.ItemCode}");
                    }
                    else
                    {
                        files.Add(file);
                    }
                });
                if (files.Any())
                {
                    logger.AddFileListToNewSearchPanel(files.Select(it => it.FileName), this.Pvf.GetItemName(this.File));
                }
            }
        }
    }

    public class package_data : ViewModelBase
    {
        public string ItemName
        {
            get
            {
                var file = this.GetFile();
                if (file == null) return ItemCode.ToString();
                return this.Pvf.GetItemName(file);
            }
        }

        public int ItemCode { get; set; }

        public int ItemCount { get; set; }
        public int Rarity {
            get
            {
                var file = this.GetFile();
                if (file == null) return 0;
                file.GetRarity(this.Pvf, out int val);
                return val;
            }
        }
        public FilePreviewDataBase? PreviewBase
        {
            get
            {
                var file = this.GetFile();
                if (file == null) return null;

                ImagePack2Service.Instance.TreeGetIcon(this.Pvf, file, out var img);
                return FilePreviewDataBase.Create(this.Pvf, file, img);
            }
        }
        private readonly PvfGroup Pvf;

        public package_data(int itemCode, int itemCount, PvfGroup pvf)
        {
            ItemCode = itemCode;
            ItemCount = itemCount;
            Pvf = pvf;
        }

        public PvfFile? GetFile()
        {
            //将代码转换为文件路径
            return this.Pvf.ListFileTable.ItemCodeConvertPvfFile(this.Pvf, this.ItemCode);
        }

        [Command]
        public void OnOpenFile()
        {
            var file = this.GetFile();
            var logger = AppSetting.Instance.GetIlogger();
            if (file == null)
            {
                logger?.Error($"找不到文件：{this.ItemCode}");
                return;
            }
            logger?.OpenPvfFileDocument(file.FileName);
        }
    }
}