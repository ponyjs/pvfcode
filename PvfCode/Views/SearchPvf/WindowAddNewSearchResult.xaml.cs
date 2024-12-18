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

namespace PvfCode.Views.SearchPvf
{
    /// <summary>
    /// Interaction logic for WindowAddNewSearchResult.xaml
    /// </summary>
    public partial class WindowAddNewSearchResult : ThemedWindow
    {
        public WindowAddNewSearchResult()
        {
            InitializeComponent();
            this.buttonYes.IsEnabled = false;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            buttonYes.IsEnabled = !string.IsNullOrEmpty(this.input.Text);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private void ThemedWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(() =>
            {
                input.Focus();
            });
        }
    }
}