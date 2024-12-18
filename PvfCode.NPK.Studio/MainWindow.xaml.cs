using DevExpress.Mvvm;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Docking;
using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PvfCode.NPK.Studio
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : ThemedWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            #region ToolTip 初始延迟时间

            EventManager.RegisterClassHandler(typeof(LightweightBarItemLinkControl), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));

            EventManager.RegisterClassHandler(typeof(Control), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            EventManager.RegisterClassHandler(typeof(Label), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            EventManager.RegisterClassHandler(typeof(PopupColorEdit), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            EventManager.RegisterClassHandler(typeof(HyperlinkEdit), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            EventManager.RegisterClassHandler(typeof(SimpleButton), FrameworkElement.LoadedEvent, new RoutedEventHandler((d, e) =>
            {
                ToolTipService.SetInitialShowDelay((DependencyObject)d, 50);
            }));
            
            #endregion ToolTip 初始延迟时间
        }
    }
}