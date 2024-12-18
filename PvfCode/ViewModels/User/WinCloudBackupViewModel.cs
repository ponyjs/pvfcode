using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Threading.Tasks;
using Utools;

namespace PvfCode.ViewModels.User
{
    public class WinCloudBackupViewModel : ViewModelBase
    {
        /// <summary>
        /// 备份成功时 设置备份时间颜色为绿色
        /// </summary>
        public bool BackUpSuccess
        {
            get { return GetProperty(() => BackUpSuccess); }
            set { SetProperty(() => BackUpSuccess, value); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public AccountCloudBackupDto BackUpData
        {
            get { return GetProperty(() => BackUpData); }
            set { SetProperty(() => BackUpData, value); }
        }

        public WinCloudBackupViewModel()
        {
        }

        [Command]
        public async void Loaded()
        {
            this.IsLoading = true;
            await Task.Run(async () =>
            {
                var result = await ServiceCloud.Instance.DownloadAccountCloudBackup();
                if (result.IsError)
                {
                    AppCore.ShowMsg(result.Msg, true);
                }
                if (result.Data != null)
                {
                    BackUpData = result.Data;
                }
            });
            if (BackUpData == null)
            {
                BackUpData = new AccountCloudBackupDto();
            }
            if (BackUpData.AppSetting == null) BackUpData.AppSetting = new UserCloudBackUpData();
            if (BackUpData.BookMark == null) BackUpData.BookMark = new UserCloudBackUpData();
            if (BackUpData.SectionComment == null) BackUpData.SectionComment = new UserCloudBackUpData();
            if (BackUpData.ItemCodeHoverConfig == null) BackUpData.ItemCodeHoverConfig = new UserCloudBackUpData();
            if (BackUpData.TreeListComment == null) BackUpData.TreeListComment = new UserCloudBackUpData();
            this.IsLoading = false;
        }

        /// <summary>
        /// 开始备份
        /// </summary>
        [Command]
        public async void OnBackupStart()
        {
            this.IsLoading = true;
            if (this.BackUpData.BookMark.AllowBackUp)
            {
                this.BackUpData.BookMark.Data = AppSetting.Instance.BookMarkGroup.ToJson();
            }
            if (this.BackUpData.TreeListComment.AllowBackUp)
            {
                this.BackUpData.TreeListComment.Data = AppSetting.Instance.PvfConfig.TreelistCommentDic.ToJson();
            }
            if (this.BackUpData.SectionComment.AllowBackUp)
            {
                if (!System.IO.File.Exists(ServicePvfTabComment.DbPath))
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFoundTabCommentFile"), ServicePvfTabComment.DbPath));
                    this.BackUpData.SectionComment.AllowBackUp = false;
                }
                else
                {
                    var sectionCommentResult = await ServicePvfTabComment.Instance.GetList();
                    if (sectionCommentResult.IsError)
                    {
                        this.BackUpData.SectionComment.AllowBackUp = false;
                        AppCore.ShowMsg(string.Format( AppSetting.Instance.GetIlogger()?.GetStr("mess_BackupTabCommentFail"), sectionCommentResult.Msg));

                    }
                    else
                    {
                        this.BackUpData.SectionComment.Data = sectionCommentResult.Data.ToJson();
                    }
                }
            }
            if (this.BackUpData.ItemCodeHoverConfig.AllowBackUp)
            {
                if (System.IO.File.Exists(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath))
                {
                    BackUpData.ItemCodeHoverConfig.Data = System.IO.File.ReadAllText(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath);
                }
                else
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFoundCodeTipFile"), AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath));
    
                }
            }
            if (this.BackUpData.AppSetting.AllowBackUp)
            {
                BackUpData.AppSetting.Data = AppSetting.Instance.ToJson();
            }

            await Task.Run(async () =>
            {
                //上传账户云备份
                var result = await ServiceCloud.Instance.UploadAccountCloudBackup(BackUpData);
                if (result.IsError)
                {
                    AppCore.ShowMsg(result.Msg, true);
                }
                else
                {
                    if (this.BackUpData.BookMark.AllowBackUp) this.BackUpData.BookMark.BackUpTime = DateTime.Now;
                    if (this.BackUpData.TreeListComment.AllowBackUp) this.BackUpData.TreeListComment.BackUpTime = DateTime.Now;
                    if (this.BackUpData.SectionComment.AllowBackUp) this.BackUpData.SectionComment.BackUpTime = DateTime.Now;
                    if (this.BackUpData.ItemCodeHoverConfig.AllowBackUp) BackUpData.ItemCodeHoverConfig.BackUpTime = DateTime.Now;
                    if (this.BackUpData.AppSetting.AllowBackUp) BackUpData.AppSetting.BackUpTime = DateTime.Now;
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_UploadSuccess"));
                }
            });
            BackUpSuccess = true;
            this.IsLoading = false;
        }

        /// <summary>
        /// 开始下载备份
        /// </summary>
        [Command]
        public async void OnDownloadBackupStart()
        {
            this.IsLoading = true;
            //下载账户云备份
            await Task.Run(async () =>
            {
                var result = await ServiceCloud.Instance.DownloadAccountCloudBackup();
                if (result.IsError)
                {
                    AppCore.ShowMsg(result.Msg, true);
                }
                else
                {
                    var cloudData = result.Data;

                    if (cloudData.AppSetting != null && !string.IsNullOrEmpty(cloudData.AppSetting.Data))
                    {
                        AppSetting.Instance = Utools.ObjectConversion.JsonToObject<AppSetting>(cloudData.AppSetting.Data);
                    }
                    //反序列化覆盖本地数据
                    if (cloudData.BookMark != null)
                    {
                        AppSetting.Instance.BookMarkGroup = Utools.ObjectConversion.JsonToObject<BookMarkGroupDto>(cloudData.BookMark.Data);
                    }
                    if (cloudData.TreeListComment != null)
                    {
                        AppSetting.Instance.PvfConfig.TreelistCommentDic = Utools.ObjectConversion.JsonToObject<Dictionary<string, TreelistCommentRes>>(cloudData.TreeListComment.Data);
                    }
                    if (cloudData.SectionComment != null)
                    {
                        List<PvfCommentDto> datas = Utools.ObjectConversion.JsonToObject<List<PvfCommentDto>>(cloudData.SectionComment.Data);
                        if (datas != null && datas.Any())
                        {
                            await ServicePvfTabComment.Instance.AddRagned(datas);
                        }
                    }
                    if (cloudData.ItemCodeHoverConfig != null)
                    {
                        System.IO.File.WriteAllText(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath, cloudData.ItemCodeHoverConfig.Data);
                        AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.XmlToModel(true);//需要重载
                    }

                    await AppSetting.Instance.SaveSetting();
                }
            });

            this.IsLoading = false;
        }
    }
}