using Collections.Pooled;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.ViewModels.TreeFolder;
using PvfCode.ViewModels.TreeFolder.Drop;
using System;
using System.Collections.Generic;
using System.Text;
using ViewModels.TreeFolder.Drop.DropDocument;

namespace PvfCode
{
    /// <summary>
    /// 文件资源管理器投放数据
    /// </summary>
    public class TreeListDropGroup
    {
        /// <summary>
        /// 以此来判断被投放的数据是否为文件资源管理器投放的
        /// </summary>
        public const string DropKey = "TreeListDropGroup：15427586-86B6-5410-5D88-7F139C0C1E9E";

        public static TreeListDropGroup _instance;

        public static TreeListDropGroup Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new TreeListDropGroup();
                }
                return _instance;
            }
            set
            {
                _instance = value;
            }
        }

        /// <summary>
        /// 标志此拖拽是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 文件资源管理器来源类型
        /// </summary>
        public TreeViewType Source { get; set; }

        public IList<KeyValuePair<string, PvfTreeFileBase>> Items { get; set; }

        public PvfTreeViewModel SourceViewModel { get; set; }

        public PooledSet<string> GetFilePaths()
        {
            return SourceViewModel.GetSelectedFilePaths(GetTreeType.File);
        }

        /// <summary>
        /// 投放文本编辑器
        /// </summary>
        public void DropDocument(PooledSet<string> fileList, TextEditorBase editor, PvfFileDocument vm)
        {
            this.Success = true;
            DropDocumentModelBase? dropDocumentModelBase = null;
            switch (vm.File.FileType)
            {
                case PvfFileType.lst:
                    dropDocumentModelBase = new DropDocument_Lst();
                    break;

                default:
                    dropDocumentModelBase = new DropDocument_Default();

                    break;
            }
            if (dropDocumentModelBase is null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ThisFileTypeDeliverFail_NotSupport"),vm.File.FileType) );
                return;
            }
            else
            {
                dropDocumentModelBase.Drop(fileList, editor, vm);
            }
        }

        public static void Clear()
        {
            Instance = null;
        }
    }
}