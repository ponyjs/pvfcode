using DevExpress.Xpf.Core;
using System.Windows;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for WinErrorPanel.xaml
    /// </summary>
    public partial class WinErrorPanel : ThemedWindow
    {
        public WinErrorPanel(string errorMess)
        {
            InitializeComponent();
            this.Title = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ErrorWhenSave"),"请发送给作者QQ：812143836");
            this.textError.EditValue = errorMess;
            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            this.MaxHeight = h * 0.8;
            this.MaxWidth = w * 0.6;
        }
    }
}