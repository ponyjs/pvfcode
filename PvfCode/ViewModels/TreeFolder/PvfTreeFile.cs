using DevExpress.Mvvm;
using PvfCode.Models.Pvf.ImportModels;
using PvfCode.Models.Pvf.PvfFileDiffModels.Enums;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PvfCode
{
    public class PvfTreeFile : PvfTreeFileBase
    {
        public PvfTreeFile(PvfGroup pvf, string fullPath, string fileName, bool isFile, short level) : base(pvf, fullPath, fileName, isFile, level)
        {
            TreeType = TreeViewType.FileList;
        }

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

    public class PvfTreeFileRename : PvfTreeFile
    {
        public PvfTreeFileRename(PvfGroup pvf, string fullPath, string fileName, bool isFile, short level) : base(pvf, fullPath, fileName, isFile, level)
        {
            this.NewFileName = fileName;
        }

        private string _NewFileName;

        public string NewFileName
        {
            get
            {
                return _NewFileName;
            }
            set
            {
                _NewFileName = value;
                this.DoNotify(nameof(NewFileName));
                this.DoNotify(nameof(ChangedViewText));
            }
        }

        public string ChangedViewText
        {
            get
            {
                return Changed ? "UP" : null;
            }
        }

        public bool Changed
        {
            get
            {
                return this.FileName != this.NewFileName;
            }
        }

        public bool CheckChanged(string newFileName)
        {
            return this.FileName != newFileName;
        }

        /// <summary>
        /// 返回新的完整文件名
        /// </summary>
        /// <returns></returns>
        public string? GetNewFullPath(string? newFileName = null)
        {
            if (newFileName == null)
                newFileName = this.NewFileName;
            if (string.IsNullOrEmpty(newFileName))
            {
                return null;
            }
            string result;
            string? dirName = System.IO.Path.GetDirectoryName(this.FullPath);
            if (dirName == null)
            {
                result = newFileName;
            }
            else
            {
                result = System.IO.Path.Combine(dirName, newFileName).Replace("\\", "/");
            }
            return result.ToLower();
        }
    }
}