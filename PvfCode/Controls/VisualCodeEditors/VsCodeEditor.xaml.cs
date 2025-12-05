using DevExpress.Xpf.Bars;
using Microsoft.Web.WebView2.Core;

using PvfCode.Models.Enums;
using PvfCode.ViewModels.VsCodeEditorViewModels.Enums;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace PvfCode.Controls.VisualCodeEditors
{
    //https://developer.microsoft.com/zh-CN/microsoft-edge/webview2/#download-section
    /// <summary>
    /// VsCodeEditor.xaml 的交互逻辑
    /// </summary>
    public partial class VsCodeEditor : Microsoft.Web.WebView2.Wpf.WebView2
    {
        /// <summary>
        /// 编辑器已加载完成
        /// </summary>
        public bool IsLoadedE { get; set; }

        public VsCodeEditor()
        {
            InitializeComponent();
            this.Visibility = Visibility.Collapsed;
            //this.Source = new Uri(@"http://127.0.0.1:5500/dist/index.html");
            this.Source = new Uri(@"http://47.102.104.164:6888/PvfCodeEditor/PvfUtilityNewDiffEditor");

            this.ContextMenuClosing += VsCodeEditor_ContextMenuClosing;
            this.CoreWebView2InitializationCompleted += VsCodeEditor_CoreWebView2InitializationCompleted;
            this.Loaded += VsCodeEditor_Loaded;
        }

        /// <summary>
        /// 浏览器加载完毕
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void VsCodeEditor_CoreWebView2InitializationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            this.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            this.CoreWebView2.Settings.AreDevToolsEnabled = false;//禁用开发者工具
            this.CoreWebView2.ContextMenuRequested += CoreWebView2_ContextMenuRequested;
            this.CoreWebView2.DOMContentLoaded += CoreWebView2_DOMContentLoaded;
            this.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
        }

        /// <summary>
        /// 导航完毕 可执行JS
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            //await this.SetDiffLeftText("asdfsdf", LanguageType.ScriptLanguage);
            //await this.SetDiffRightText("asdfsdf", LanguageType.ScriptLanguage);
            await this.CheckVsCodeEditorThemeType();
            VsCodeEditorModelBase vm = (VsCodeEditorModelBase)this.DataContext;
            vm?.Loaded(this);
            this.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// 浏览器加载完毕
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void CoreWebView2_DOMContentLoaded(object? sender, CoreWebView2DOMContentLoadedEventArgs e)
        {
            var vm = this.DataContext as VsCodeEditor;
            IsLoadedE = true;
            //vm.Loaded(this);
            //await Task.Delay(1000);
            await this.SetDiffLeftText("asdfsdf", LanguageType.ScriptLanguage);
            await this.SetDiffRightText("asdfsdf", LanguageType.ScriptLanguage);
            await this.CheckVsCodeEditorThemeType();

            //SetText(System.IO.File.ReadAllText(@"C:\Users\Administrator\Desktop\PvfCodeDebug\test.txt"));
        }

        private void CoreWebView2_ContextMenuRequested(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2ContextMenuRequestedEventArgs e)
        {
            e.Handled = true;

            PopupMenu popupMenu = (PopupMenu)this.FindResource("MonacoEditorRightContextMenu");
            popupMenu.PlacementTarget = this;
            popupMenu.Placement = PlacementMode.MousePoint;
            //popupMenu.Closed += (s, ex) => deferral.Complete();
            popupMenu.StaysOpen = false;
            popupMenu.IsOpen = true;
            //ContextMenu cm = new ContextMenu();
            //cm.PlacementTarget = this;
            //cm.Closed += (s, ex) => deferral.Complete();
            //PopulateContextMenu(e, menuList, cm);
            //cm.IsOpen = true;
        }

        private void PopulateContextMenu(CoreWebView2ContextMenuRequestedEventArgs args, IList<CoreWebView2ContextMenuItem> menuList, ItemsControl cm)
        {
            for (int i = 0; i < menuList.Count; i++)
            {
                CoreWebView2ContextMenuItem current = menuList[i];
                if (current.Kind == CoreWebView2ContextMenuItemKind.Separator)
                {
                    Separator sep = new Separator();
                    cm.Items.Add(sep);
                    continue;
                }
                MenuItem newItem = new MenuItem();
                // The accessibility key is the key after the & in the label
                // Replace with '_' so it is underlined in the label
                newItem.Header = current.Label.Replace('&', '_');
                newItem.InputGestureText = current.ShortcutKeyDescription;
                newItem.IsEnabled = current.IsEnabled;
                if (current.Kind == CoreWebView2ContextMenuItemKind.Submenu)
                {
                    PopulateContextMenu(args, current.Children, newItem);
                }
                else
                {
                    if (current.Kind == CoreWebView2ContextMenuItemKind.CheckBox
                    || current.Kind == CoreWebView2ContextMenuItemKind.Radio)
                    {
                        newItem.IsCheckable = true;
                        newItem.IsChecked = current.IsChecked;
                    }

                    newItem.Click += (s, ex) =>
                    {
                        args.SelectedCommandId = current.CommandId;
                    };
                }
                cm.Items.Add(newItem);
            }
        }

        private void VsCodeEditor_ContextMenuClosing(object sender, ContextMenuEventArgs e)
        {
        }

        private void VsCodeEditor_Loaded(object sender, RoutedEventArgs e)
        {
        }

        #region 差异比较器

        /// <summary>
        /// 设置差异比较器左侧内容
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public async Task SetDiffLeftText(string text, LanguageType languageType)
        {
            var cmd = $"\"{HttpUtility.JavaScriptStringEncode(text)}\",\"{languageType}\"";
            await this.CoreWebView2.ExecuteScriptAsync($"SetLeftEditorText({cmd})");
        }

        /// <summary>
        /// 设置差异比较器右侧内容
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public async Task SetDiffRightText(string text, LanguageType languageType)
        {
            var cmd = $"\"{HttpUtility.JavaScriptStringEncode(text)}\",\"{languageType}\"";
            await this.CoreWebView2.ExecuteScriptAsync($"SetRightEditorText({cmd})");
        }

        /// <summary>
        /// 设置差异比较器内容
        /// </summary>
        /// <returns></returns>
        public async Task SetDiffEditorText(string leftText, string rightText, LanguageType languageType)
        {
            await SetDiffLeftText(leftText, languageType);
            await SetDiffRightText(rightText, languageType);
        }

        //转到下一个差异
        public async Task GoToNextDiffLine()
        {
            await this.CoreWebView2?.ExecuteScriptAsync($"GoToNextDiffLine()");
        }

        #endregion 差异比较器

        /// <summary>
        /// 获取编辑器内容文本
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetText()
        {
            return await this.CoreWebView2.ExecuteScriptAsync($"window.chrome.webview.postMessage(editor.getValue())");
        }

        public async Task<string> GetLeftDocumentText()
        {
            var result = await this.CoreWebView2.ExecuteScriptAsync("GetLeftDocumentText()");
            if (result != null && result.Length > 0)
            {
                result = result.Substring(1, result.Length - 2).Replace("\\r\\n\\r\\n", "\r\n").Replace("\\r\\n", "\r\n").Replace("\\t", "\t");
            }
            return result;
        }

        public async Task<string> GetRightDocumentText()
        {
            var result = await this.CoreWebView2.ExecuteScriptAsync("GetRightDocumentText()");
            if (result != null && result.Length > 0)
            {
                result = result.Substring(1, result.Length - 2).Replace("\\r\\n\\r\\n", "\r\n").Replace("\\r\\n", "\r\n").Replace("\\t", "\t");
            }
            return result;
        }

        /// <summary>
        /// 设定语法主题
        /// </summary>
        /// <param name="vsVodeEditorThemeType"></param>
        /// <returns></returns>
        public async Task SetTheme(VsVodeEditorThemeType vsVodeEditorThemeType)
        {
            await this.CoreWebView2.ExecuteScriptAsync("SetTheme(\"" + HttpUtility.JavaScriptStringEncode(vsVodeEditorThemeType.ToString()) + "\")");
        }

        /// <summary>
        /// 检查当前编辑器应使用主题 并应用
        /// </summary>
        /// <returns></returns>
        public async Task CheckVsCodeEditorThemeType()
        {
            bool isDark = this.PvfCodeTheme == ThemeType.VS2019Dark;
            VsVodeEditorThemeType? theme = null;
            switch (this.EditorLanguage)
            {
                case LanguageType.ScriptLanguage:
                    theme = isDark ? VsVodeEditorThemeType.ThemeScriptDark : VsVodeEditorThemeType.ThemeScriptLight;
                    break;

                case LanguageType.Squirrel:
                    theme = isDark ? VsVodeEditorThemeType.ThemeSquirrelDark : VsVodeEditorThemeType.ThemeSquirrelLight;

                    break;
            }
            await this.SetTheme(theme.Value);
        }

        /// <summary>
        /// 编辑器语法
        /// </summary>
        public LanguageType EditorLanguage
        {
            get { return (LanguageType)GetValue(EditorLanguageProperty); }
            set { SetValue(EditorLanguageProperty, value); }
        }

        // Using a DependencyProperty as the backing store for EditorLanguage.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty EditorLanguageProperty =
            DependencyProperty.Register("EditorLanguage", typeof(LanguageType), typeof(VsCodeEditor), new PropertyMetadata(LanguageType.ScriptLanguage, EditorLanguageChanged));

        /// <summary>
        /// 编辑器语法被更改
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void EditorLanguageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            VsCodeEditor textEdit = (VsCodeEditor)d;
            if (textEdit != null)
            {
            }
        }

        public ThemeType PvfCodeTheme
        {
            get { return (ThemeType)GetValue(PvfCodeThemeProperty); }
            set { SetValue(PvfCodeThemeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PvfCodeTheme.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PvfCodeThemeProperty =
            DependencyProperty.Register("PvfCodeTheme", typeof(ThemeType), typeof(VsCodeEditor), new PropertyMetadata(ThemeType.VS2019Blue, PvfCodeThemeChanged));

        private static async void PvfCodeThemeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            VsCodeEditor textEdit = (VsCodeEditor)d;
            if (textEdit != null)
            {
                if (!textEdit.IsLoadedE)
                {
                    return;
                }
                await textEdit.CheckVsCodeEditorThemeType();
            }
        }

        public void Clear()
        {
            if (this.CoreWebView2 != null)
            {
                this.CoreWebView2.ContextMenuRequested -= CoreWebView2_ContextMenuRequested;
                this.CoreWebView2.DOMContentLoaded -= CoreWebView2_DOMContentLoaded;
                this.CoreWebView2.NavigationCompleted -= CoreWebView2_NavigationCompleted;
            }
            this.ContextMenuClosing -= VsCodeEditor_ContextMenuClosing;
            this.CoreWebView2InitializationCompleted -= VsCodeEditor_CoreWebView2InitializationCompleted;
            this.Loaded -= VsCodeEditor_Loaded;
        }
    }
}