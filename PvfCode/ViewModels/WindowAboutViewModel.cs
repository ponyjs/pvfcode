using AutoUpdaterDotNET;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Dot.Desktop;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.ViewModels
{
    public class WindowAboutViewModel : ViewModelBase
    {
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 贡献列表信息
        /// </summary>
        public ObservableCollection<ContributeInfoDto> ContributeInfoItems { get; set; }

        public ObservableCollection<ContributeInfoDto> SponsorItems { get; set; }

        public WindowAboutViewModel()
        {
            this.ContributeInfoItems = new ObservableCollection<ContributeInfoDto>();
            SponsorItems = new ObservableCollection<ContributeInfoDto>();
        }

        [Command]
        public async void Loaded()
        {
            this.IsLoading = true;
            var list = await Task.Run(ServiceCloud.Instance.GetContributeInfoList);
            if (!list.IsError)
            {
                if (list.Data != null)
                {
                    this.ContributeInfoItems.AddRange(list.Data);
                }
                if (list.Data2 != null)
                {
                    SponsorItems.AddRange(list.Data2);
                }
            }
            this.IsLoading = false;
        }

        [Command]
        public void CheckAutoUpdater()
        {
            AutoUpdater.ReportErrors = true;
            CheckUpdaterHelper.CheckUpdate(true);
        }
    }
}