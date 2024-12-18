using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.XtraEditors;
using PvfCode.Models.Pvf.Enums;
using PvfCode.MVVMServices;
using PvfCode.ViewModels.DocumentFolder.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Converters;

namespace PvfCode.ViewModels.DocumentFolder
{
    /// <summary>
    /// 文档Mvvm基类
    /// </summary>
    public abstract class DocumentBase : ViewModelBase, IDisposable
    {
        /// <summary>
        /// 不想再包装一个 templateSelector 所以就放到这里吧
        /// </summary>
        public virtual int? Rarity
        {
            get;
        }

        public ImageSource Icon
        {
            get { return GetProperty(() => Icon); }
            set { SetProperty(() => Icon, value); }
        }

        public IDcoumentPanelService DocumentService
        {
            get { return GetService<IDcoumentPanelService>(); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public bool IsSelected
        {
            get { return GetProperty(() => IsSelected); }
            set { SetProperty(() => IsSelected, value); }
        }

        public virtual string FileName
        {
            get
            {
                return DocumentPath;
            }
        }

        public DocumentBase(string documentPath)
        {
            this.DocumentPath = documentPath;
        }

        public string DocumentPath { get; set; }

        public bool IsActive
        {
            get
            {
                return GetProperty(() => IsActive);
            }
            set
            {
                SetProperty(() => IsActive, value);
                if (value)
                {
                    this.IsSelected = true;
                }
            }
        }

        public PvfFileDocumentType DocumentType { get; set; }

        [Command]
        public void OnShowContextMenu()
        {
            this.DocumentService.Test();
            AppCore.ViewModelBase.DockLayoutManagerService.ShowContextMenu(this);
        }

        /// <summary>
        /// 鼠标中间单击文档 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                AppCore.ViewModelBase.RootDocument.OnClose(this);
            }
        }

        public void PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                AppCore.ViewModelBase.DocumentGroupService.LastDocument(this);
            }
            else
            {
                AppCore.ViewModelBase.DocumentGroupService.NextDocument(this);
            }
        }

        public void MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.XButton2 == MouseButtonState.Pressed)
            {
                AppCore.ViewModelBase.DocumentGroupService.LastDocument(this);
            }
            if (e.XButton1 == MouseButtonState.Pressed)
            {
                AppCore.ViewModelBase.DocumentGroupService.NextDocument(this);
            }
        }

        public abstract void Dispose();
    }
}