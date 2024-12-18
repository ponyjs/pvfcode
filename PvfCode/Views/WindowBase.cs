using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PvfCode
{
    public class WindowBase : ThemedWindow
    {
        public WindowBase()
        {
            this.Loaded += WindowBase_Loaded;
        }

        private void WindowBase_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            //this.WindowState = System.Windows.WindowState.Maximized;
            //AppSetting.Instance.WindowSizeConfigOptions.InitWindow(this);

        }

        protected override void OnClosing(CancelEventArgs e)
        {
            //AppSetting.Instance.WindowSizeConfigOptions.Save(this.Title, this.Height, this.Width, this.WindowState);
            //this.Loaded -= WindowBase_Loaded;
            //base.OnClosing(e);
        }
    }
}