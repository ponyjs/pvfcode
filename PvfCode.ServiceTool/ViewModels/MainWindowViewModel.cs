using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.ServiceTool.Views;
using PvfCodeApi.Models.Desktop;
using PvfCodeApi.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace PvfCode.ServiceTool.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<OlPvfComment> OlDatas
        {
            get { return GetProperty(() => OlDatas); }
            set { SetProperty(() => OlDatas, value); }
        }

        public MainWindowViewModel()
        {
            this.OlDatas = new();
        }

        public int Count
        {
            get { return OlDatas.Count; }
        }

        [Command]
        public async void GetNotShareComments()
        {
            var service = new ServiceDesktop(null);
            await service.CopyOlComment();
            MessageBox.Show("OK");
            //OlDatas.Clear();
            //
            //var list = await service.GetNotShareComments();
            //OlDatas.AddRange(list.ToArray());
            //this.RaisePropertyChanged(nameof(Count));
        }

        public OlPvfComment SelectedItem
        { get { return GetProperty(() => SelectedItem); } set { SetProperty(() => SelectedItem, value); } }

        [Command]
        public async void Selecttheview()
        {
            if (SelectedItem == null)
            {
                return;
            }

            var service = new ServiceDesktop(null);
            var list = await service.Db.Queryable<OlPvfComment>().Where(it => it.EN.Replace("/", "").Replace("[", "").Replace("[/", "").Replace("]", "") == SelectedItem.EN).ToListAsync();
            WindowAudit win = new WindowAudit(list)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
            };
            win.Show();
        }

        private async void SetOne()
        {
            var service = new ServiceDesktop(null);
            var list = await service.Db.Deleteable<OlPvfComment>().Where(it => it.EN.Contains("/")).ExecuteCommandAsync();
        }

        [Command]
        public async void Delete()
        {
            var service = new ServiceDesktop(null);
            //await Service.Db.Deleteable(this.SelectedItem).ExecuteCommandAsync();
            if (await service.Db.Deleteable(this.SelectedItem).ExecuteCommandAsync() == 1)
            {
                OlDatas.Remove(SelectedItem);
            }
        }
    }
}