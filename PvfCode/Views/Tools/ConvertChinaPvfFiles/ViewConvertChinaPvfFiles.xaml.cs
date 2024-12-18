using System;
using System.Collections.Generic;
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
using ViewModels.Tools.ConvertChinaPvfFiles;

namespace Views.Tools.ConvertChinaPvfFiles
{
    /// <summary>
    /// Interaction logic for ViewConvertChinaPvfFiles.xaml
    /// </summary>
    public partial class ViewConvertChinaPvfFiles : ThemedWindow
    {
        public ViewConvertChinaPvfFiles()
        {
            this.DataContext = new ViewConvertChinaPvfFilesViewModel();
            InitializeComponent();
        }
    }
}