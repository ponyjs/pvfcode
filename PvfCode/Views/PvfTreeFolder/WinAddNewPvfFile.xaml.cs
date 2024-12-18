using DevExpress.Utils.Internal;
using DevExpress.Xpf.Core;
using System;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for WinAddNewPvfFile.xaml
    /// </summary>
    public partial class WinAddNewPvfFile : ThemedWindow
    {
        private readonly string? RootPath;

        /// <summary>
        /// 新文件注册到 lst
        /// </summary>
        public bool NewFileRegLstFile { get; set; }

        public WinAddNewPvfFile(string? rootPath)
        {
            this.RootPath = rootPath;
            if (!string.IsNullOrEmpty(rootPath))
            {
                RootPath += "/";
            }
            else
            {
                RootPath = string.Empty;
            }
            InitializeComponent();
            this.labelRootPath.Content = RootPath;
            this.TextFileName.input.EditValueChanged += Input_EditValueChanged;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            this.TextFileName.input.EditValueChanged -= Input_EditValueChanged;
            App.Current.MainWindow.Activate();
        }

        private void WinAddNewPvfFile_Loaded(object sender, RoutedEventArgs e)
        {
            TextFileName.input.Focus();
        }

        private void Input_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            this.BtnSave.IsEnabled = string.IsNullOrEmpty(this.TextFileName.Value) ? false : true;
        }

        public string FullPpath;

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string newFileName = TextFileName.Value;
            if (string.IsNullOrEmpty(newFileName))
            {
                return;
            }
            if (newFileName == "/")
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_InvalidFileName"));
                return;
            }
            newFileName = newFileName.Replace("\\", "/");
            if (newFileName[0] == '/')
            {
                newFileName = newFileName.Substring(1, newFileName.Length - 1);
            }
            if (string.IsNullOrEmpty(System.IO.Path.GetExtension(newFileName)))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNameMustHaveExtension"), true);
                return;
            }
            FullPpath = System.IO.Path.Combine(this.RootPath, newFileName).ToLower();
            if (AppCore.ViewModelBase.PVF.FileAny(FullPpath))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileAlreadyExists_3"), FullPpath), true);
                return;
            }
            this.NewFileRegLstFile = this.newFileRegLst.IsChecked.Value;
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private void ThemedWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnSave_Click(null, null);
            }
        }
    }
}