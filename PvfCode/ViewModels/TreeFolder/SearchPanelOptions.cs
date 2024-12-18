using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// 搜索面板选项
    /// </summary>
    public class SearchPanelOptions : BindableBase
    {
        public SearchPanelOptions()
        {
            ItemName = true;
            ItemCode = true;
            Comment = true;
            FilePath = true;
            ConvertTw = true;
        }

        public bool ItemName
        { get { return GetProperty(() => ItemName); } set { SetProperty(() => ItemName, value); } }
        public bool ItemCode
        { get { return GetProperty(() => ItemCode); } set { SetProperty(() => ItemCode, value); } }
        public bool Comment
        { get { return GetProperty(() => Comment); } set { SetProperty(() => Comment, value); } }
        public bool FilePath
        { get { return GetProperty(() => FilePath); } set { SetProperty(() => FilePath, value); } }
        /// <summary>
        /// 转换为繁体中文
        /// </summary>
        public bool ConvertTw
        { get { return GetProperty(() => ConvertTw); } set { SetProperty(() => ConvertTw, value); } }
    }
}