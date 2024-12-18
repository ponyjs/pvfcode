using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PreviewPvfFileFolder.NpcShop;
using PvfCode.Services.PreviewPvfFileFolder.Stackable;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    /// <summary>
    /// 文件预览 基础数据
    /// </summary>
    public abstract class FilePreviewDataBase : ViewModelBase
    {
        private const string StackableHeader = "stackable";
        private const string ItemShopHeader = "itemshop";

        public FilePreviewDataBase(PvfGroup pvf, PvfFile file, ImageSource? imageSource = null)
        {
            this.Pvf = pvf;
            this.File = file;
            if (imageSource == null)
            {
                ImageSource = AppSetting.Instance.GetRes()?.ReadNull;
            }
            else
            {
                this.ImageSource = imageSource;
            }
        }

        public PvfFile File { get; set; }

        public PvfGroup Pvf { get; set; }
        public ImageSource ImageSource { get; set; }

        public string ValueX(string? obj, double f)
        {
            if (string.IsNullOrEmpty(obj)) return null;
            if (obj.Contains("."))
            {
                //var val = DataHelper.FormatFloat();

                return (float.Parse(obj) * (float)f).ToString("f2");
            }
            else
            {
                var val = (int.Parse(obj) * f).ToString();
                if (val.Contains("."))
                {
                    return Utools.StrHelper.ToFloat2(val);
                }
                return val;
            }
            return null;
        }

        public static FilePreviewDataBase? Create(PvfGroup pvf, PvfFile file, ImageSource? imagesource)
        {
            switch (file.FileType)
            {
                case PvfFileType.equ:
                    if (file.FilePathHeader == StackableHeader)
                    {
                        //可能是设计图吧
                        return new StackablePreviewBase(pvf, file, imagesource);
                    }
                    return new FilePreviewData_Equ(pvf, file, imagesource);

                case PvfFileType.stk:
                    return new StackablePreviewBase(pvf, file, imagesource);

                case PvfFileType.shp:
                    if (file.FilePathHeader == ItemShopHeader)
                    {
                        if (NpcShopPreviewViewModel.Create(file, pvf, out var npcShopPreviewViewModel))
                        {
                            return npcShopPreviewViewModel;
                        }
                    }
                    break;
            }
            return null;
        }
    }
}