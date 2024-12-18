using Collections.Pooled;
using PvfCode.Services.SearchModel;
using System.Collections.Generic;

namespace PvfCode.ViewModels.SearchPvf
{
    public class SearchResultGroup
    {
        /// <summary>
        /// 搜索配置
        /// </summary>
        public SearchConfig Config { get; set; }

        private PooledList<string> _fileList;

        /// <summary>
        /// 查找结果
        /// </summary>
        public PooledList<string> FileList
        {
            get
            {
                if (_fileList == null) _fileList = new();
                return _fileList;
            }
            set { _fileList = value; }
        }

        public void Clear()
        {
            FileList?.Dispose();
            FileList = null;
        }
    }
}