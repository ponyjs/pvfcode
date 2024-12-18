using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Controls.TextEditorFolder;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.DocumentFolder.PreviewControls
{
    public abstract class TextEditorPreviewViewModelBase : ViewModelBase
    {
        internal TextEditorBase? Editor;
        internal PvfFile? File;
        public bool IsLoaded { get; set; }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 是否可见
        /// </summary>
        public bool IsVisibility
        {
            get { return GetProperty(() => IsVisibility); }
            set { SetProperty(() => IsVisibility, value); }
        }

        public TextEditorPreviewViewModelBase(TextEditorBase textEditorBase, PvfFile file)
        {
            this.Editor = textEditorBase;
            this.File = file;
            this.IsVisibility = true;
        }

        [Command]
        public void Loaded(string fileText)
        {
            if (this.File == null)
            {
                return;
            }
            LoadData(fileText);
        }

        [Command]
        public void OnUninstall2()
        {
            Uninstall();
        }

        [Command]
        public void OnRefresh(string fileText)
        {
            Refresh(fileText);
        }

        /// <summary>
        /// 加载预览数据
        /// </summary>

        public abstract void LoadData(string fileText);

        public virtual void Dispose()
        {
        }

        public abstract void Refresh(string fileText);

        public abstract void Uninstall();
    }
}