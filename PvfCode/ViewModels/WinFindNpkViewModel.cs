using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.NPK.Utils.Models;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WinCopies.Linq;

namespace PvfCode.ViewModels
{
    public class WinFindNpkViewModel : ViewModelBase
    {
        public string Keyword
        {
            get { return GetProperty(() => Keyword); }
            set { SetProperty(() => Keyword, value); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public NpkFindResult SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set { SetProperty(() => SelectedItem, value); }
        }

        public NpkFindResult SelectedItem2
        {
            get { return GetProperty(() => SelectedItem2); }
            set { SetProperty(() => SelectedItem2, value); }
        }

        public ObservableCollection<NpkFindResult> SelectedItems { get; set; }
        public ConcurrentObservableCollection<NpkFindResult> Items { get; set; }

        public WinFindNpkViewModel()
        {
            SelectedItems = new ObservableCollection<NpkFindResult>();
            Items = new();
        }

        [Command]
        public void OnFind()
        {
            if (string.IsNullOrEmpty(Keyword)) return;
            var findResult = ImagePack2Service.Instance.NpkImgDIC.Where(it => it.Key.Contains(Keyword));
            if (findResult != null)
            {
                List<NpkFindResult> items = new List<NpkFindResult>();
                foreach (var item in findResult)
                {
                    items.Add(new NpkFindResult(item.Value, item.Key));
                }
                Items.AddRange(items);
            }
        }
    }

    public class NpkFindResult : ViewModelBase
    {
        public string ImagePath { get; set; }

        public string ImageFileName
        {
            get
            {
                return string.IsNullOrEmpty(ImagePath) ? ImagePath : System.IO.Path.GetFileName(ImagePath);
            }
        }

        public UtImgFile ImgFile { get; set; }

        public string NpkFilePath
        {
            get
            {
                return ImagePack2Service.Instance.GetNpkFilePath(this.ImgFile);
            }
        }

        public string NpkFileName
        {
            get
            {
                return string.IsNullOrEmpty(NpkFilePath) ? NpkFilePath : System.IO.Path.GetFileName(NpkFilePath);
            }
        }

        public NpkFindResult(UtImgFile utImgFile, string imagePath)
        {
            ImgFile = utImgFile;
            this.ImagePath = imagePath;
        }

        [Command]
        public void OnGoToNpkFile()
        {
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (!isCtrl)
            {
                return;
            }
            if (string.IsNullOrEmpty(NpkFilePath) || !System.IO.File.Exists(this.NpkFilePath))
            {
                AppCore.ShowMsg("NPK文件不存在");
                return;
            }
            Utools.FileHelper.OpenFolderAndSelectFile(NpkFilePath);
            //ImagePack2Service.Instance.ImgGoToNpkFile(this.ImagePath);
        }
    }
}