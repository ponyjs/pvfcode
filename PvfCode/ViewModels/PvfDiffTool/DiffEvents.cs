using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.PvfDiffTool
{
    public class DiffEvents
    {
        /// <summary>
        /// 委托 差异比较器 在文件资源管理器右键提取
        /// </summary>
        /// <param name="treeViewType"></param>
        /// <param name="fileList"></param>
        public delegate void DiffExtractSelectedDelegate(TreeViewType treeViewType, IEnumerable<string> fileList);

        /// <summary>
        /// 差异比较器 右键提取时的事件
        /// </summary>

        /// <summary>
        /// 委托 差异比较器 添加文件到另外一个PVF
        /// </summary>
        public delegate void DiffSelectedFileCopyToPvf(TreeViewType treeViewType, IEnumerable<string> fileList);

        /// <summary>
        /// 差异比较器 添加文件到另外一个PVF
        /// </summary>
        public event DiffSelectedFileCopyToPvf DiffSelectedFileCopyTo;
    }
}