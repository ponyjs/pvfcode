using System;
using System.Text;
using System.Windows;

namespace PvfCode.ServiceTool.Views
{
    /// <summary>
    /// WindowEditSelectedItem.xaml 的交互逻辑
    /// </summary>
    public partial class WindowEditSelectedItem : Window
    {
        public WindowEditSelectedItem(string text)
        {
            InitializeComponent();
            StringBuilder bui = new StringBuilder();
            foreach (var item in text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
            {
                if (!string.IsNullOrEmpty(item.Replace("\r", null)))
                {
                    bui.AppendLine(item.Replace("\r", ""));
                }
            }
            this.textBox.Text = bui.ToString();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(this.textBox.Text))
            {
                this.DialogResult = true;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}