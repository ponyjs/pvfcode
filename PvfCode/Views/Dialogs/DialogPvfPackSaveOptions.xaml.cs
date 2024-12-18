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
using DevExpress.Xpf.Core;

namespace PvfCode.Views.Dialogs
{
    /// <summary>
    /// 保存封包时提示选项 Dialog
    /// </summary>
    public partial class DialogPvfPackSaveOptions : ThemedWindow
    {
        public DialogPvfPackSaveOptions()
        {
            InitializeComponent();
        }

        protected override async void OnClosed(EventArgs e)
        {
          await  AppSetting.Instance.SaveSetting();
            App.Current.MainWindow.Activate();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            this.DialogResult = true;

        }
    }
}