using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using System.IO;
using System.Threading.Tasks;

namespace PvfCode.ViewModels
{
    public class ImagePacks2ViewModel : ViewModelBase
    {
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 加载ImagePack2
        /// </summary>
        [Command]
        public async void OnLoadImagePacks2()
        {
            var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
            {
                Title = AppSetting.Instance.GetIlogger().GetStr("mess_SelectDNFClientModelDir"),
                IsFolderPicker = true,
                Multiselect = false,
                AllowPropertyEditing = true,
                EnsurePathExists = true,
                EnsureValidNames = true,
            };
            if (dialog.ShowDialog(App.Current.MainWindow) == Microsoft.WindowsAPICodePack.Dialogs.CommonFileDialogResult.Ok)
            {
                AppSetting.Instance.ImagePacks2Options.ImagePacks2Path = dialog.FileName;
            }
            else
            {
                return;
            }
            //检查硬盘是不是SSD
            var ext = DiskDetectionUtils.DetectDrive(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path);

            if (ext.HardwareType != HardwareType.Ssd)
            {
                AppCore.Logger.Warning(AppCore.Logger.GetStrNoReplace("Mess_NotSSD"));
                // do sht.
            }
            await Task.Run(LoadImagePacks2);
            await AppSetting.Instance.SaveSetting();
        }

        public async Task LoadImagePacks2()
        {
            AppCore.Logger.Warning(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImagePack2ModelPatchLoading"));
            if (string.IsNullOrEmpty(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path))
            {
                AppCore.Logger.Error(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectImagePacks2ModelDir"));
                return;
            }
            if (!Directory.Exists(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path))
            {
                AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DirNotExist"), AppSetting.Instance.ImagePacks2Options.ImagePacks2Path));
                return;
            }
            IsLoading = true;
            var imgsStatus = await ImagePack2Service.Instance.LoadImagePack2Async(AppSetting.Instance.ImagePacks2Options.ImagePacks2Path);
            if (imgsStatus.IsError)
            {
                AppCore.Logger.Error(imgsStatus.Msg);
            }
            if (AppCore.ViewModelBase.PVF != null && AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                if (ImagePack2Service.Instance.Count > 0)
                {
                    ImagePack2Service.Instance.LoadTreeIcons(AppCore.ViewModelBase.PVF);
                }
            }
            IsLoading = false;
        }

        /// <summary>
        /// 重载
        /// </summary>
        [Command]
        public async void OnRefresh()
        {

            await Task.Run(LoadImagePacks2);

            await AppSetting.Instance.SaveSetting();
        }

        [Command]
        public void OnClear()
        {
            AppSetting.Instance.ImagePacks2Options.ImagePacks2Path = "";
            ImagePack2Service.Instance.Clear();
        }
    }
}