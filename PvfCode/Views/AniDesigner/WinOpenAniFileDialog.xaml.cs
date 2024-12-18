using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;

namespace PvfCode.Views.AniDesigner
{
    /// <summary>
    /// Interaction logic for WinOpenAniFileDialog.xaml
    /// </summary>
    public partial class WinOpenAniFileDialog : ThemedWindow
    {
        public WinOpenAniFileDialog()
        {
            InitializeComponent();
        }
    }

    public class WinOpenAniFileDialogViewModel : ViewModelBase
    {
        /// <summary>
        /// 消息弹窗服务
        /// </summary>
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(); } }

        public string FilePath
        {
            get { return GetProperty(() => FilePath); }
            set { SetProperty(() => FilePath, value); }
        }
        public WinOpenAniFileDialogViewModel()
        {
            this.FilePath = "monster/characterstatue/fighteranimation/attack1.ani";
        }
        [Command]
        public void OnYes(Window win)
        {
            if (string.IsNullOrEmpty(FilePath))
            {
                MessageBoxService.ShowMessage("请输入ani文件路径", AppSetting.Instance.AppName, button: MessageButton.OK, icon: MessageIcon.Error);
                return;
            }
            if (!AppCore.ViewModelBase.PVF.FileAny(this.FilePath))
            {
                MessageBoxService.ShowMessage("文件不存在：" + FilePath, AppSetting.Instance.AppName, button: MessageButton.OK, icon: MessageIcon.Error);
                return;
            }
            win.DialogResult = true;
        }
    }
}