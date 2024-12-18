using PvfCode.Dot;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// 文件资源管理器注释 TreeNode数据
    /// </summary>
    public class PvfTreeFileFileListDescription : PvfTreeFileBase
    {
        /// <summary>
        /// 注释源
        /// </summary>
        private readonly Dictionary<string, TreelistCommentRes> DescriptionSource;

        public PvfTreeFileFileListDescription(PvfGroup pvf, string fullPath, string fileName, bool isFile, short level, Dictionary<string, TreelistCommentRes> source) : base(pvf, fullPath, fileName, isFile, level)
        {
            TreeType = TreeViewType.FileList;
            this.DescriptionSource = source;
        }

        /// <summary>
        /// 注释
        /// </summary>
        public override string? Comment
        {
            get
            {
                var comment = this.FullPath.GetTreeListComment(DescriptionSource)?.Comment;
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
                var val = this.FullPath.GetTreeListComment(DescriptionSource);
                if (val == null || string.IsNullOrEmpty(val.DetailedComment))
                {
                    return FullPath;
                }
                return val.DetailedComment;
            }
        }

        public override bool IsFileMethon()
        {
            var val = !string.IsNullOrEmpty(System.IO.Path.GetExtension(this.FullPath));
            this.SetIsFile(val);
            return val;
        }
    }
}