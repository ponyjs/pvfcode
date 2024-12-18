using DevExpress.Xpf.Core;
using System;
using System.Text;
using System.Windows;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for WindowPvfFileHeaderEdit.xaml
    /// </summary>
    public partial class WindowPvfFileHeaderEdit : ThemedWindow
    {
        public WindowPvfFileHeaderEdit()
        {
            InitializeComponent();
            var pvf = AppCore.ViewModelBase.PVF;
            if (pvf.PvfIsOpen)
            {
                this.txtGuid.Text = Encoding.UTF8.GetString(pvf.Guid);
                this.txtVersion.Text = pvf.FileVersion.ToString();
            }
        }

        private void cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            var pvf = AppCore.ViewModelBase.PVF;
            try
            {
                pvf.Guid = Encoding.UTF8.GetBytes(txtGuid.Text);
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg("Guid Error：" + ex.Message); return;
            }
            try
            {
                pvf.FileVersion = int.Parse(txtVersion.Text);
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg("Version Error：" + ex.Message); return;
            }
            this.Close();
        }
    }
}