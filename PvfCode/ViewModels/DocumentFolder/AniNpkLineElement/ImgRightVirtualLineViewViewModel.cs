using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.XtraPrinting.Drawing;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.AniNpkLineElement
{
    internal class ImgRightVirtualLineViewViewModel : ViewModelBase
    {
        private readonly KeyValuePair<string, int> ImgInfo;

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public ImgRightVirtualLineViewViewModel(KeyValuePair<string, int> imgInfo)
        {
            ImgInfo = imgInfo;
            IsLoading = true;
        }

        [Command]
        public async void OnPreview()
        {
            //var imgSqlResult = await ImagePack2Service.Instance.FirstAsync(new Models.NpkModel.SqlQueryData
            //{
            //    ImgName = this.ImgInfo.Key.Replace("%04d", "0001")
            //    .Replace("%02d%02", "0001")
            //      .Replace("%02d%02d", "0001"),
            //});
            //if (imgSqlResult.IsError)
            //{
            //    AppCore.ShowMsg(imgSqlResult.Msg, true);
            //}
            //else
            //{
            //    var sqlImg = imgSqlResult.Data;
            //    if (sqlImg == null)
            //    {
            //        AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImgNotExist"), this.ImgInfo.Key), true);
            //        return;
            //    }
            //    if (sqlImg.Count < this.ImgInfo.Value)
            //    {
            //        //贴图索引：{0}不存在
            //        AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImgIndexNotExist"), this.ImgInfo.Value));
            //    }
            //    else
            //    {
            //        new WindowPrivewNpkImg(sqlImg.ImgPath, sqlImg.NpkFilePath, this.ImgInfo.Value)
            //        {
            //            Owner = App.Current.MainWindow,
            //            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            //        }.Show();
            //    }
            //}
        }

        [Command]
        public void OnGoToFile()
        {
            var status = ImagePack2Service.Instance.ImgGoToNpkFile(this.ImgInfo.Key.Replace("%04d", "0001")
                      //.Replace("%02d%02", "0001")
                      .Replace("%02d%02d", "0001"));
            if (status.IsError)
            {
                AppCore.ShowMsg(status.Msg);
            }
        }
    }
}