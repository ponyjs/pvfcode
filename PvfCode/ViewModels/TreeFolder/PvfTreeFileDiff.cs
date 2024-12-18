using PvfCode.Models.Pvf.PvfFileDiffModels.Enums;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode
{
    public sealed class PvfTreeFileDiff : PvfTreeFileBase
    {
        public PvfTreeFileDiff(PvfGroup pvf, string fullPath, string fileName, bool isFile, short level, List<PvfFileDiffType>? diffs, TreeViewType treeType) : base(pvf, fullPath, fileName, isFile, level)
        {
            this.Diffs = diffs;
            this.TreeType = treeType;
        }

        /// <summary>
        /// 差异
        /// </summary>
        public List<PvfFileDiffType>? Diffs { get; set; }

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