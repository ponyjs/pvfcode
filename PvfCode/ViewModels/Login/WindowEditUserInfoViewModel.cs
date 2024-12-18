using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Dot.Desktop;
using SqlSugar;
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PvfCode.ViewModels.Login
{
    public class WindowEditUserInfoViewModel : ViewModelBase
    {
        private readonly Action Close;
        public EditUserInfoRes UserInfo { get; set; }

        public bool AllowEditPhone
        {
            get { return GetProperty(() => AllowEditPhone); }
            set { SetProperty(() => AllowEditPhone, value); }
        }

        public ImageSource AvatarImageSource
        {
            get { return GetProperty(() => AvatarImageSource); }
            set { SetProperty(() => AvatarImageSource, value); }
        }

        public WindowEditUserInfoViewModel(Action close)
        {
            UserInfo = new EditUserInfoRes();
            this.Close = close;
            if (ServiceCloud.Instance.User != null)
            {
                this.UserInfo.NickName = ServiceCloud.Instance.User.NickName;

                this.UserInfo.Phone = ServiceCloud.Instance.User.Phone;
                AllowEditPhone = this.UserInfo.Phone == 0;
            }
            var imageUrl = ServiceCloud.Instance.User?.Avatar;
            if (imageUrl != null)
            {
                if (imageUrl.ToLower().Contains("http://") || imageUrl.ToLower().Contains("https://"))
                {
                    this.AvatarImageSource = UrlToImageSource(imageUrl);
                }
                else
                {
                    var bytes = Utools.ImageHelper.Base64ImageToBytes(imageUrl);
                    this.AvatarImageSource = ImageSourceUtils.ConvertByteArrayToBitmapImage(bytes);
                }
            }
        }

        [Command]
        public async void Save()
        {
            var bytes = ImageSourceUtils.ConvertBitmapSourceToByteArray(this.AvatarImageSource);
            this.UserInfo.AvatarBytes = bytes;

            var status = await ServiceCloud.Instance.SaveUserInfo(this.UserInfo);
            if (status.IsError)
            {
                AppCore.ShowMsg(status.Msg, true);
            }
            else
            {
                ServiceCloud.Instance.User.NickName = this.UserInfo.NickName;
                ServiceCloud.Instance.User.Avatar = Utools.ImageHelper.BytesToBase64Image(this.UserInfo.AvatarBytes);
                ServiceCloud.Instance.User.Phone = this.UserInfo.Phone;
                this.Close();
            }
        }

        [Command]
        public void ChangedAvatarImageSource()
        {
            var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
            {
                Title = AppSetting.Instance.GetIlogger().GetStr("SelectAvatarWindowTitle"),
                IsFolderPicker = false,
                Multiselect = false,
                AllowPropertyEditing = true,
                EnsurePathExists = true,
                EnsureValidNames = true,
            };

            dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger()?.GetStr("Luanguage_ImageName"), $".jpg;*.png;*.jpeg;*.bmp;*.gif|{AppSetting.Instance.GetIlogger()?.GetStr("Luanguage_AllFiles")}|*.*"));
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                AvatarImageSource = new BitmapImage(new Uri(dialog.FileName));
            }
        }

        private ImageSource UrlToImageSource(string? url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return null;
            }
            try
            {
                BitmapImage bitImage = new BitmapImage();
                bitImage.BeginInit();
                bitImage.UriSource = new Uri(url, UriKind.Absolute);
                bitImage.DecodePixelWidth = 300;
                bitImage.EndInit();
                return bitImage;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}