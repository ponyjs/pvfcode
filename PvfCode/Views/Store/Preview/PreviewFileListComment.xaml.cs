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
using PvfCode.Dot;
using PvfCode.ViewModels.Store.Preview;

namespace PvfCode.Views.Store.Preview
{
    /// <summary>
    /// 预览文件资源管理器注释 视窗
    /// </summary>
    public partial class PreviewFileListComment : ThemedWindow
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="source">要预览的数据</param>
        public PreviewFileListComment(Dictionary<string, TreelistCommentRes> source)
        {
            this.DataContext = new PreviewFileListCommentViewModel(source);
            InitializeComponent();
            //double h = SystemParameters.PrimaryScreenHeight;
            //double w = SystemParameters.PrimaryScreenWidth;
            //this.Width = w * 0.3;
            //MaxHeight = h * 0.6;
        }
    }
}