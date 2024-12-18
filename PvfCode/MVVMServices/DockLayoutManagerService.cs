using DevExpress.Data.Browsing.Design;
using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Core.TypedStyles;
using DevExpress.Xpf.Docking;
using DevExpress.Xpf.Layout.Core;
using PvfCode.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WinCopies.Collections;
using WinCopies.Util;

namespace PvfCode.MVVMServices
{
    public class DockLayoutManagerService : ServiceBase, IDockLayoutManagerService
    {
        private DockLayoutManager AssociatedDockLayoutManager
        { get { return (DockLayoutManager)AssociatedObject; } }

        public FloatGroup AddFloatPanel(Control userControl, string caption)
        {
            var panel = AssociatedDockLayoutManager.DockController.AddPanel(DevExpress.Xpf.Layout.Core.DockType.Fill);
            panel.Caption = caption;
            panel.Content = userControl;
            panel.DataContext = userControl.DataContext;
            panel.IsActive = true;

            panel.Padding = new Thickness(0, 0, 0, 0);
            var floatPanel = AssociatedDockLayoutManager.DockController.Float(panel);
            return floatPanel;
        }

        public void Float(object panelViewModel)
        {
            var items = AssociatedDockLayoutManager.GetItems();

            var item = items.FirstOrDefault(it => it.DataContext == panelViewModel);
            if (item != null)
            {
                //item.FlowDirection = FlowDirection.LeftToRight;
                //item.ItemHeight = new GridLength(800);

                var floatPanel = AssociatedDockLayoutManager.DockController.Float(item);
                floatPanel.SizeToContent = SizeToContent.Height;
                floatPanel.ItemWidth = new GridLength(600);
                floatPanel.HorizontalAlignment = HorizontalAlignment.Center;
                floatPanel.VerticalAlignment = VerticalAlignment.Center;
                //floatPanel.FloatLocation = new Point(800, 200);
                //Dispatcher.BeginInvoke(new Action(() => FloatGroup.SetFloatState(item, FloatState.Normal)));

                //Dispatcher.BeginInvoke(new Action(() => FloatGroup.SetFloatState(item, FloatState.Normal)));
            }
        }

        //设置浮动面板屏幕居中
        public void SetFloatPanelCenter(FloatGroup floatPanel)
        {
            var l = (App.Current.MainWindow.ActualWidth / 2) - (floatPanel.GetItems().FirstOrDefault().ActualWidth / 2);
            var h = (App.Current.MainWindow.ActualHeight / 2) - (floatPanel.GetItems().FirstOrDefault().ActualHeight / 2);
            floatPanel.FloatLocation = new Point(l, h);
            //this.AssociatedDockLayoutManager.DockController.Close()
        }

        //设置浮动面板自动高度
        public void SetFloatPanelAutoHeight(FloatGroup floatPanel, SizeToContent sizeToContent)
        {
            floatPanel.SizeToContent = sizeToContent;
        }

        public void ClosePanel(object panelViewModel)
        {
            var items = AssociatedDockLayoutManager.GetItems();
            foreach (var item in items)
            {
                if (item.DataContext == panelViewModel)
                {
                    AssociatedDockLayoutManager.DockController.Close(item);
                }
            }
        }

        public void ShowContextMenu(object panelViewModel)
        {
            var items = AssociatedDockLayoutManager.GetItems();

            var item = items.FirstOrDefault(it => it.DataContext == panelViewModel);

            if (item != null)
            {
                AssociatedDockLayoutManager.ShowContextMenu(item);
            }
        }

        public void SetFloatPanelAutoHeight(object panelViewModel, SizeToContent sizeToContent)
        {
            if (AssociatedDockLayoutManager.FloatGroups == null) return;

            foreach (var item in AssociatedDockLayoutManager.FloatGroups)
            {
                if (item.GetItems()?.FirstOrDefault(it => it.DataContext == panelViewModel) != null)
                {
                    item.SizeToContent = sizeToContent;
                    return;
                }
            }
        }
    }

    public interface IDockLayoutManagerService
    {
        void Float(object panelViewModel);

        public FloatGroup AddFloatPanel(Control userControl, string caption);

        /// <summary>
        /// 设置浮动面板屏幕居中
        /// </summary>
        /// <param name="floatPanel"></param>
        void SetFloatPanelCenter(FloatGroup floatPanel);

        /// <summary>
        /// 设置浮动面板自动高度
        /// </summary>
        /// <param name="floatPanel"></param>
        void SetFloatPanelAutoHeight(FloatGroup floatPanel, SizeToContent sizeToContent);

        void SetFloatPanelAutoHeight(object panelViewModel, SizeToContent sizeToContent);

        //根据ViewModel关闭面板
        void ClosePanel(object panelViewModel);

        void ShowContextMenu(object panelViewModel);
    }
}