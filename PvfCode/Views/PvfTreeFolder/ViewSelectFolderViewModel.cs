using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.ViewModels;
using System;
using System.Collections.Generic;
using Utools;

namespace PvfCode.Views.PvfTreeFolder
{
    public class ViewSelectFolderViewModel : ViewModelBase
    {
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); ; } }

        private readonly Action CloseAction;

        public PvfTreeViewModel TreeViewModel { get; set; }
        public KeyValuePair<string, PvfTreeFileBase>? SelectedItem;

        public ViewSelectFolderViewModel(Action closeAction)
        {
            this.CloseAction = closeAction;
            TreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.SelectFolder);
            SetFolderTrees();
        }

        /// <summary>
        /// 截取文件夹节点 这个方法 效率非常快
        /// </summary>
        private void SetFolderTrees()
        {
            ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> trees = new();
            if (trees == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadPvfPackFirst"));
                return;
            }
            //仅循环排除 root节点即可 子节点有子节点选择器处理
            foreach (var item in AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.GetTrees())
            {
                if (!item.Value.IsFile)
                {
                    trees.TryAdd(item.Key, item.Value);
                }
            }
            this.TreeViewModel.TreeGroupData.Trees = trees;
        }

        [Command]
        public void OnYes()
        {
            if (this.TreeViewModel.SelectedNodeBindgBase == null)
            {
                AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectFolderFirst"));
                return;
            }
            this.SelectedItem = this.TreeViewModel.SelectedNodeBindgBase;
            this.CloseAction();
        }

        [Command]
        public void OnClose()
        {
            this.CloseAction();
        }
    }
}