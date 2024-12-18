using PvfCode.Models.Pvf.ImportModels;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode
{
    public sealed class PvfTreeFileImport : PvfTreeFileBase
    {
        public PvfTreeFileImport(PvfGroup pvf, string fullPath, string fileName, bool isFile, short level, ImportFileItem? importItem = null) : base(pvf, fullPath, fileName, isFile, level)
        {
            this.TreeType = TreeViewType.FileList;
            this.ImportItem = importItem;

            if (importItem != null)
            {
                importItem.TreeFullPath = FullPath;//更新要导入的完整路径 在导入任务直接提交这个对象即可
                ImportItem = importItem;
            }
        }

        public ImportFileItem? ImportItem { get; set; }

        /// <summary>
        /// 注释
        /// </summary>
        public override string? Comment
        {
            get
            {
                var comment = this.FullPath.GetTreeListComment()?.Comment;
                if (comment == null) return null;
                return $"({comment})";
            }
        }

        /// <summary>
        /// 获取详细注释
        /// </summary>
        public override string? DetailedComment
        {
            get
            {
                var val = this.FullPath.GetTreeListComment();
                if (val == null || string.IsNullOrEmpty(val.DetailedComment))
                {
                    return FullPath;
                }
                return val.DetailedComment;
            }
        }
    }
}