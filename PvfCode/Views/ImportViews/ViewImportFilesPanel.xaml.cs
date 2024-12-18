using PvfCode.ViewModels.DocumentFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PvfCode.Views.ImportViews
{
    /// <summary>
    /// ViewImportFilesPanel.xaml 的交互逻辑
    /// </summary>
    public partial class ViewImportFilesPanel : UserControl
    {
        public ViewImportFilesPanel()
        {
            InitializeComponent();
        }

        private void DemoDockContainer_DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void ButtonInfo_Click(object sender, RoutedEventArgs e)
        {
            comboBoxEditFileTypesString.EditValue = null;
        }

        //清除 导入目标路径
        private void ButtonInfo_Click_1(object sender, RoutedEventArgs e)
        {
            textTargetPath.EditValue = null;
        }
    }
}