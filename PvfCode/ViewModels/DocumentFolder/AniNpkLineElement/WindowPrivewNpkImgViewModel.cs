using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.NPK.Utils;
using PvfCode.NPK.Utils.Models;

namespace PvfCode.ViewModels.DocumentFolder.AniNpkLineElement
{
    public class WindowPrivewNpkImgViewModel : ViewModelBase
    {
        public bool Loading
        {
            get { return GetProperty(() => Loading); }

            set { SetProperty(() => Loading, value); }
        }

        public string ImgPath { get; set; }
        public string NpkPath { get; set; }
        public int Index { get; set; }

        public ImgFile Sprite
        {
            get { return GetProperty(() => Sprite); }

            set { SetProperty(() => Sprite, value); }
        }

        public WindowPrivewNpkImgViewModel(string imgPath, string npkPath, int index)
        {
            ImgPath = imgPath;
            NpkPath = npkPath;
            Index = index;
        }

        [Command]
        public void Loaded()
        {
            Loading = true;
            var list = NpkCoder.ReadNpk(this.NpkPath);
            if (list == null || list.Count == 0)
            {
                Loading = false;
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NpkNotContainImg"), true);
                return;
            }
            if (!System.IO.File.Exists(this.NpkPath))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NpkNotExist"), NpkPath), true);
            }
            var img = list.Find(it => it.Name == System.IO.Path.GetFileName(this.ImgPath.ToLower()));
            if (img == null)
            {
                Loading = false;
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NpkNotContainImg"), true);
                return;
            }
            if (Index < img.Count)
            {
                this.Sprite = img.ImgList[this.Index];
                Loading = false;
            }
            else
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NpkNotContainImgIndex"), this.Index), true);
                Loading = false;
            }
        }
    }
}