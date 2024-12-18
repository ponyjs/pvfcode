using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.Web.PvfEditHttpServiceModels
{
    public enum Command
    {
        /// <summary>
        /// 取得文件内容
        /// </summary>
        GetFileText = 0,

        /// <summary>
        /// 取得文件列表
        /// </summary>
        GetFilePaths = 1,

        /// <summary>
        /// 更新或写入文件
        /// </summary>
        WriteFile = 2,

        /// <summary>
        /// 取得文件名称和代码 如果名称不存在则返回Null 如果代码不存在则返回-1
        /// </summary>
        GetItemNameAndItemCode = 3,

        /// <summary>
        /// 删除文件
        /// </summary>
        DeleteFiles = 5,

        /// <summary>
        /// 获取当前PVF所在路径
        /// </summary>
        GetNowPvfPath = 6,

        /// <summary>
        /// 刷新PVF文件管理器
        /// </summary>
        RefTreeDatas = 7,

        /// <summary>
        /// 获取Pvf文件管理器选中文件集合
        /// </summary>
        GetTreeCheckedFiles = 8,

        /// <summary>
        /// 获取搜索结果文件管理器选中文件集合
        /// </summary>
        GetTreeCheckedFilesFromSearchResult = 9,

        /// <summary>
        /// 取得文件列表 直接返回文本 以换行符分割！
        /// </summary>
        GetFilePaths2 = 10
    }
}