using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using PvfCode.ServiceTool.Views;
using PvfCodeApi.Models.Desktop;
using PvfCodeApi.Services;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using Utools;

namespace PvfCode.ServiceTool.ViewModels
{
    public class WindowAuditViewModel : ViewModelBase
    {
        public bool IsUpdate = false;
        private Action Close;

        public ObservableCollection<OlPvfComment> OlDatas
        {
            get { return GetProperty(() => OlDatas); }
            set { SetProperty(() => OlDatas, value); }
        }

        public OlPvfComment SelectedItem { get; set; }
        public List<OlPvfComment> SelectedItems { get; set; }

        public WindowAuditViewModel(IEnumerable<OlPvfComment> datas, Action close)
        {
            this.Close = close;
            SelectedItems = new List<OlPvfComment>();
            OlDatas = new ObservableCollection<OlPvfComment>();
            foreach (var data in datas)
            {
                data.CH = RemoveStringEmpty(data.CH);
            }
            OlDatas.AddRange(datas.ToArray());
        }

        private ServiceDesktop Service
        {
            get
            {
                return new ServiceDesktop(null);
            }
        }

        [Command]
        public async void Delete()
        {
            if (this.SelectedItem == null)
            {
                return;
            }
            //await Service.Db.Deleteable(this.SelectedItem).ExecuteCommandAsync();
            if (await Service.Db.Deleteable(this.SelectedItem).ExecuteCommandAsync() == 1)
            {
                OlDatas.Remove(SelectedItem);
            }
        }

        [Command]
        public async void Save()
        {
            if (this.OlDatas == null || this.OlDatas.Count == 0)
            {
                this.Close();
                return;
            }
            this.IsUpdate = false;
            foreach (var item in this.OlDatas)
            {
                item.IsShare = true;
            }
            if (await Service.Db.Updateable(this.OlDatas.ToList()).ExecuteCommandAsync() > 1)
            {
            }

            //MessageBox.Show(this.SelectedItem.IsShare.ToString());
            this.Close();
        }

        [Command]
        public void Edit()
        {
            if (this.SelectedItem == null)
            {
                return;
            }
            WindowEditSelectedItem win = new WindowEditSelectedItem(SelectedItem.CH)
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Owner = App.Current.MainWindow
            };
            if (win.ShowDialog().Value)
            {
                this.SelectedItem.CH = win.textBox.Text;
                IsUpdate = true;
            }
        }

        private string RemoveStringEmpty(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }
            StringBuilder bui = new StringBuilder();
            foreach (var item in text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
            {
                if (!string.IsNullOrEmpty(item.Replace("\r", null)))
                {
                    bui.AppendLine(item.Replace("\r", ""));
                }
            }
            return bui.ToString();
        }
    }
}