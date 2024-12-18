using DevExpress.Mvvm;
using PvfCode;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Text;
using System.Windows.Media;

namespace PvfCode.ViewModels.SearchPvf.SearchName
{
    public class ItemNameSearchResultBase : ViewModelBase
    {
        public ItemNameSearchResultBase()
        {
        }

        public ItemNameSearchResultBase(string filePath)
        {
            FilePath = filePath;
        }

        /// <summary>
        /// 默认没有SET参数 请重写
        /// </summary>
        public virtual int? ItemCode
        {
            get
            {
                return GetItemCode();
            }
            set
            {
            }
        }

        public ImageSource ItemImage
        {
            get
            {
                var pvf = AppCore.ViewModelBase.PVF;
                if (pvf != null)
                {
                    string? filePath = null;
                    if (this.FilePath == null)
                    {
                        var lstNames = new List<string>() { "equipment", "stackable" };
                        if (ItemCode == null) return null;

                         filePath = pvf.ListFileTable.ItemCodeConvertFilePath(lstNames, this.ItemCode.Value);
                       
                    }
                    else
                    {
                        filePath = this.FilePath;
                    }
                    if (filePath == null) return null;

                    if (pvf.FileList.TryGetValue(filePath, out var file))
                    {
                        return ImagePack2Service.Instance.TreeGetIcon(pvf, file, out var source) ? source : null;
                    }
                }
                return null;
            }
        }

        public virtual string ItemName
        {
            get { return GetItemName(); }
        }

        public virtual string FilePath
        {
            get { return GetProperty(() => FilePath); }
            set { SetProperty(() => FilePath, value); }
        }

        public int? GetItemCode()
        {
            var file = AppCore.ViewModelBase.PVF.GetFile(this.FilePath);
            return file == null ? null : file.ItemCode;
        }

        public string GetItemName()
        {
            var file = AppCore.ViewModelBase.PVF.GetFile(this.FilePath);
            return file == null ? string.Empty : AppCore.ViewModelBase.PVF.GetItemName(file);
        }
    }
}