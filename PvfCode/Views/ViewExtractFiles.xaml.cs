using DevExpress.Xpf.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace PvfCode.Views
{
    /// <summary>
    /// Interaction logic for ViewExtractFiles.xaml
    /// </summary>
    public partial class ViewExtractFiles : ThemedWindow
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="targetExtractFiles"></param>
        public ViewExtractFiles(IEnumerable<string> targetExtractFiles = null)
        {
            this.DataContext = new ViewExtractFilesViewModels(this.Close, targetExtractFiles);
            InitializeComponent();

            double h = SystemParameters.PrimaryScreenHeight;
            double w = SystemParameters.PrimaryScreenWidth;
            //this.Width = w * 0.45;
            MaxHeight = h;
        }

        /// <summary>
        /// 差异比较器 提取 构造函数
        /// </summary>
        /// <param name="targetExtractFiles"></param>
        public ViewExtractFiles(PvfGroup pvf, IEnumerable<string> targetExtractFiles)
        {
            this.DataContext = new ViewExtractFilesViewModels(this.Close, pvf, targetExtractFiles);
            InitializeComponent();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            var vm = (ViewExtractFilesViewModels)this.DataContext;
            if (vm != null)
            {
                vm.Dispose();
                vm = null;
            }
            this.DataContext = null;
            App.Current.MainWindow.Activate();
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }
    }
}