using DevExpress.Xpf.Core;
using PvfCode.Dot.Desktop.Enums;
using System;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.Macro
{
    /// <summary>
    ///宏管理器视图
    /// </summary>
    public partial class WindowMacroTool : ThemedWindow
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="isTreeList"></param>
        /// <param name="macroType">选择保存路径时的类型</param>

        public WindowMacroTool(bool isTreeList, MacroType? macroType = null)
        {
            var vm = new WindowMacroToolViewModel(Close, isTreeList, macroType);
            this.DataContext = vm;
            InitializeComponent();
            vm.Win = this;
            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Width = w * 0.3;
            //MaxHeight = h * 0.4;
        }

        public WindowMacroToolViewModel VM
        {
            get
            {
                return (WindowMacroToolViewModel)this.DataContext;
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            var vm = (WindowMacroToolViewModel)this.DataContext;

            if (vm.IsUpdate)
            {
                if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_MacroNotSaved")) != DevExpress.Mvvm.MessageResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }
            vm.Dispose();
            App.Current.MainWindow.Activate();
        }
    }
}