using System;
using System.Windows;
using DevExpress.Xpf.Core;
using PvfCode.Models.Pvf.Enums;

namespace PvfCode.Views.Dialogs
{
    /// <summary>
    /// 载入PVF前选择版本 Dialog
    /// </summary>
    public partial class DialogSelectPvfVersion : ThemedWindow
    {
        public string SelectedVersionName { get; private set; }
        public bool LoadAllFiles { get; private set; }

        public DialogSelectPvfVersion(string defaultVersionName)
        {
            InitializeComponent();
            cmbVersion.EditValue = defaultVersionName;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            SelectedVersionName = cmbVersion.EditValue?.ToString();
            LoadAllFiles = chkLoadAllFiles.IsChecked == true;
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
