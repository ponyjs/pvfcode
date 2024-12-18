using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode;
using PvfCode.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ViewModels.Tools.ConvertChinaPvfFiles
{
    public class ViewConvertChinaPvfFilesViewModel : ViewModelBase
    {
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 转换套装文件
        /// </summary>
        public bool Convertequipmentpartset
        {
            get { return GetProperty(() => Convertequipmentpartset); }
            set { SetProperty(() => Convertequipmentpartset, value); }
        }

        /// <summary>
        /// 转换 add标签
        /// </summary>
        public bool ConvertAddSection
        {
            get { return GetProperty(() => ConvertAddSection); }
            set { SetProperty(() => ConvertAddSection, value); }
        }

        [Command]
        public async void OnStart()
        {
            var serviceConvertChinaPlusPvf = new ServiceConvertChinaPlusPvf(AppCore.ViewModelBase.PVF, this.Convertequipmentpartset, ConvertAddSection);
            this.IsLoading = true;
            await Task.Run(() => serviceConvertChinaPlusPvf.Start());
            this.IsLoading = false;
            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_ConvertComplete"));

        }
    }
}