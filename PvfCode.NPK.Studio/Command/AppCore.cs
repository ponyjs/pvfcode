using DevExpress.Mvvm;
using DevExpress.Pdf.Xmp;
using PvfCode.NPK.Studio.ViewModels;
using PvfCode.NPK.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Studio.Command
{
    internal static class AppCore
    {
        public static MainViewModel MainVm
        {
            get
            {
                return App.Current.MainWindow.DataContext as MainViewModel;
            }
        }

        public static void ShowMessage(string mess, bool isError = false, string? caption = null)
        {
            MainVm?.ShowMessage(mess, isError, caption);
        }

        public static MessageResult ShowDialogResult(string msg, string? caption = null)
        {
            caption = caption ?? AppsettingNpk.Instance.AppName;
            MessageResult re = MessageResult.None;
            App.Current.Dispatcher.Invoke(() =>
            {
                re = MainVm.MessageBoxService.ShowMessage(msg, caption, MessageButton.YesNo, MessageIcon.Question);
            });
            return re;
        }
    }
}