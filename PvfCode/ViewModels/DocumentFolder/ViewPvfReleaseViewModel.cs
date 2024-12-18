using DevExpress.Mvvm.DataAnnotations;

using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfRelease;
using System;

using System.Diagnostics;

using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class ViewPvfReleaseViewModel : DocumentBase
    {
        /// <summary>
        /// 发布动态文字
        /// </summary>
        public string WaitIndicatorContent
        {
            get { return GetProperty(() => WaitIndicatorContent); }
            set { SetProperty(() => WaitIndicatorContent, value); }
        }

        /// <summary>
        /// 发布类型
        /// </summary>
        public PvfReleaseType TargetType
        {
            get { return GetProperty(() => TargetType); }
            set { SetProperty(() => TargetType, value); this.RaisePropertyChanged(nameof(TargetFolder)); }
        }

        /// <summary>
        /// 发布目标路径
        /// </summary>
        public string TargetFolder
        {
            get
            {
                switch (this.TargetType)
                {
                    case PvfReleaseType.客户端:
                        return AppSetting.Instance.PvfConfig.ReleaseLog.ClientLog.TargetPath;

                    case PvfReleaseType.服务端:
                        return AppSetting.Instance.PvfConfig.ReleaseLog.ServerLog.TargetPath;
                }
                return null;
            }
            set
            {
                switch (this.TargetType)
                {
                    case PvfReleaseType.客户端:
                        AppSetting.Instance.PvfConfig.ReleaseLog.ClientLog.TargetPath = value;
                        break;

                    case PvfReleaseType.服务端:
                        AppSetting.Instance.PvfConfig.ReleaseLog.ServerLog.TargetPath = value;

                        break;
                }
                this.RaisePropertyChanged(nameof(TargetFolder));
            }
        }

        private string TargetFilePath
        {
            get
            {
                return System.IO.Path.Combine(TargetFolder, "Script.pvf");
            }
        }

        public ViewPvfReleaseViewModel() : base(AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_Publish"))
        {
            this.DocumentType = Enums.PvfFileDocumentType.发布;
            TargetType = PvfReleaseType.客户端;
        }

        //打开发布目标路径
        [Command]
        public void OnOpenTargetFolder()
        {
            if (string.IsNullOrEmpty(TargetFolder))
            {
                return;
            }
            if (System.IO.Directory.Exists(TargetFolder))
            {
                Utools.FileHelper.OpenFolderAndSelectFile(System.IO.Path.Combine(TargetFolder, "Script.pvf"));
            }
            else
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DirNotExist"), TargetFolder));
            }
        }

        [Command]
        public async void OnSelectTargetPath()
        {
            //SelectFolder
            var dialog = new CommonOpenFileDialog
            {
                IsFolderPicker = true,
                Title = AppSetting.Instance.GetIlogger().GetStr("Title_SelectFolder")
            };
            CommonFileDialogResult result = dialog.ShowDialog(App.Current.MainWindow);
            if (result == CommonFileDialogResult.Ok)
            {
                this.TargetFolder = dialog.FileName;
                await AppSetting.Instance.SaveSetting();
            }
        }

        [Command]
        public async void OnStart()
        {
            if (string.IsNullOrEmpty(this.TargetFolder))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectPublishDir")); return;
            }
            if (!System.IO.Directory.Exists(this.TargetFolder))
            {
                Utools.FileHelper.CheckDir(this.TargetFolder);
            }
            if (this.TargetFilePath == AppCore.ViewModelBase.PVF.PvfPackFilePath)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PublishDirCannotSameAsPvfDir")); return;
            }
            this.IsLoading = true;
            await Task.Run(Start);
            this.IsLoading = false;
        }

        private async Task Start()
        {
            PvfReleaseBase pvfReleaseBase = null;

            //var pvf = AppCore.ViewModelBase.PVF;
            WaitIndicatorContent = AppSetting.Instance.GetIlogger().GetStr("mess_ClonePvfPack");
            var pvf = AnyClone.CloneExtensions.Clone(AppCore.ViewModelBase.PVF);
            WaitIndicatorContent = AppSetting.Instance.GetIlogger().GetStr("mess_Publishing");
            if (this.TargetType == PvfReleaseType.客户端)
            {
                pvfReleaseBase = new ServicePvfReleaseToClient(pvf);
            }
            else
            {
                pvfReleaseBase = new ServicePvfReleaseToServer(pvf);
            }

            if (pvfReleaseBase != null)
            {
                var result = await pvfReleaseBase.Start(AppSetting.Instance.PvfConfig.ReleaseLog.ClientReleaseOptions);

                if (result.IsError)
                {
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastReleaseType = this.TargetType;
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.Time = DateTime.Now;
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.TargetPath = this.TargetFolder;
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.IsSuccess = false;
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.Error = result.Msg;
                    AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PublishError"), result.Msg));
                    AppCore.ShowMsg(result.Msg, true);
                }
                else
                {
                    //生成PVF
                    var status = await pvf.SavePvfPack(this.TargetFilePath, false, AppCore.ViewModelBase.MainProgress);
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastReleaseType = this.TargetType;
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.Time = DateTime.Now;
                    AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.TargetPath = this.TargetFolder;
                    if (status.IsError)
                    {
                        AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.IsSuccess = false;

                        AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.Error = status.Msg;
                    }
                    else
                    {
                        AppSetting.Instance.PvfConfig.ReleaseLog.LastLog.IsSuccess = true;
                        AppCore.Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PublishSuccess"), TargetFilePath));
                    }
                }
                await AppSetting.Instance.SaveSetting();
            }
            await Task.Run(() => Utools.WindowsEx.ClearMemorySilent(Process.GetCurrentProcess()));
            //pvf.FileList.Clear();
            //pvf.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        [Command]
        public void OnSelectall(bool val)
        {
            AppSetting.Instance.PvfConfig.ReleaseLog.ClientReleaseOptions.Select(val);
        }

        public override void Dispose()
        {
        }
    }
}