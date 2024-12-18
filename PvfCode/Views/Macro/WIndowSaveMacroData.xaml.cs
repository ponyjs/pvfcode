using DevExpress.Xpf.Core;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.Macro;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace PvfCode.Views.Macro
{
    /// <summary>
    /// Interaction logic for WIndowSaveMacroData.xaml
    /// </summary>
    public partial class WIndowSaveMacroData : ThemedWindow
    {
        private readonly MacroData NewData;
        private readonly MacroType MacroType;
        private WIndowSaveMacroDataViewModel ViewModel;

        /// <summary>
        /// 是共享模式
        /// </summary>
        private bool IsShareModel { get; set; }

        public WIndowSaveMacroData(MacroData data, string title, bool showShareCheck = true, bool isShare = false)
        {
            NewData = data;
            MacroType = data.MacroType;
            this.IsShareModel = isShare;
            ViewModel = new WIndowSaveMacroDataViewModel();
            this.DataContext = ViewModel;
            InitializeComponent();
            this.TextName.Value = title;
            if (!showShareCheck)
            {
                this.ixShareCheckBox.Visibility = Visibility.Collapsed;
            }
            if (isShare)
            {
                ixShareCheckBox.IsEnabled = false;
                this.Title = "共享宏";
                this.savePathPanel.Visibility = Visibility.Collapsed;
                this.ixShareCheckBox.IsChecked = true;
            }
       
        }
        protected override void OnClosed(EventArgs e)
        {
            App.Current.MainWindow.Activate();
        }


        public string ShareCaption { get; set; }

        public string ShareInstructions { get; set; }

        private WindowMacroToolViewModel SaveVm;

        private void btnSavePath_DefaultButtonClick(object sender, RoutedEventArgs e)
        {
            WindowMacroTool win = new WindowMacroTool(true, MacroType)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            win.ShowDialog();
            var vm = win.VM;
            if (vm.IsSelect)
            {
                SaveVm = vm;

                this.btnSavePath.EditValue = vm.SelectNodeToPath();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.TextName.Value))
            {
                AppCore.ShowMsg("请先输入名称"); return;
            }
            if (this.SaveVm == null && !IsShareModel)
            {
                AppCore.ShowMsg("请先选择保存路径"); return;
            }
            this.ViewModel.IsLoading = true;

            await Task.Run(async () =>
            {
                await App.Current.Dispatcher.Invoke(async () =>
                  {
                      if (this.ViewModel.IsShare)
                      {
                          if (string.IsNullOrEmpty(ViewModel.MacroDataDto.Instructions))
                          {
                              AppCore.ShowMsg("请输入简易描述"); return;
                          }
                          ViewModel.MacroDataDto.DetailedInstructions = this.ViewModel.DetailedInstructionsDocument.Text;
                          if (string.IsNullOrEmpty(ViewModel.MacroDataDto.DetailedInstructions))
                          {
                              AppCore.ShowMsg("请输入详细说明"); return;
                          }
                          ViewModel.MacroDataDto.Title = this.TextName.Value;
                          ViewModel.MacroDataDto.Data = this.NewData;
                          ViewModel.MacroDataDto.MacroType = this.MacroType;
                          StoreListRes res = new StoreListRes
                          {
                              Data = ViewModel.MacroDataDto.Data,
                              Description = ViewModel.MacroDataDto.Instructions,
                              DetailedInstructions = ViewModel.MacroDataDto.DetailedInstructions,
                              Title = ViewModel.MacroDataDto.Title,
                              Type = StoreType.宏,
                              MacroType = ViewModel.MacroDataDto.MacroType,
                          };
                          var status = await ServiceCloud.Instance.AddStoreData(res);
                          if (status.IsError)
                          {
                              AppCore.ShowMsg("共享失败仅保存在本地\r\n\r\nEr:" + status.Msg);
                          }
                      }
                      if (!IsShareModel)//共享模式下不保存到本地
                      {
                          await SaveVm.Add(this.TextName.Value, this.NewData);
                      }
                  });
            });

            this.DialogResult = true;
            this.ViewModel.IsLoading = false;
        }
    }
}