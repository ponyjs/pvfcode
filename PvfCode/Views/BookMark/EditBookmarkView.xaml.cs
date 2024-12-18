using DevExpress.Xpf.Core;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.interfaces;

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace PvfCode.Views.BookMark
{
    /// <summary>
    /// Interaction logic for EditBookmarkView.xaml
    /// </summary>
    public partial class EditBookmarkView : ThemedWindow
    {
        public KeyValuePair<string, BookMarkDto> Row { get; set; }

        public string BookMarkTitle
        {
            get
            {
                return this.Row.Value.IsFile ? "书签名称：" : "目录名称：";
            }
        }

        public string WinTitle { get; set; }

        /// <summary>
        /// 编辑或添加节点 filePath=Null则是文件夹
        /// </summary>
        /// <param name="title"></param>
        /// <param name="filePath"></param>
        public EditBookmarkView(KeyValuePair<string, BookMarkDto> row, bool isAdd)
        {
            WinTitle = isAdd ? (row.Value.IsFile ? "新建书签" : "新建目录") : "修改书签 ";

            this.Row = row;
            this.DataContext = this;
            InitializeComponent();
            this.txtTitle.Value = row.Key;
            this.txtFilePath.EditValue = row.Value.FilePath;
            this.Loaded += EditBookmarkView_Loaded;
            this.txtTitle.input.KeyDown += Input_KeyDown;
            this.txtFilePath.KeyDown += Input_KeyDown;
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Save();
            }
        }

        private void EditBookmarkView_Loaded(object sender, RoutedEventArgs e)
        {
            this.txtTitle.input.Focus();
        }

        private void txtFilePath_DefaultButtonClick(object sender, RoutedEventArgs e)
        {
            if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                MessageBox.Show("请先载入PVF封包"); return;
            }
            var paths = AppCore.SelectPvfFileList(ViewModels.TreeFolder.TreeViewType.FileList, "选择书签路径");
            if (paths != null)
            {
                this.txtFilePath.EditValue = paths.FirstOrDefault();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Save();
        }

        private void Save()
        {
            string? filePath = null;
            if (this.Row.Value.IsFile)
            {
                if (this.txtFilePath.EditValue == null) return;
                filePath = this.txtFilePath.EditValue.ToString();
                if (string.IsNullOrEmpty(filePath))
                {
                    return;
                }
            }

            string title = this.txtTitle.Value;
            if (string.IsNullOrEmpty(this.txtTitle.Value))
            {
                return;
            }
            this.Row.Value.FilePath = filePath;
            this.Row = new KeyValuePair<string, BookMarkDto>(title, this.Row.Value);
            this.DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}