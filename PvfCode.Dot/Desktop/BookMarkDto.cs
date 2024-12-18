using Newtonsoft.Json;
using PvfCode.Dot.Desktop.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.Dot.Desktop
{
    [JsonObject(MemberSerialization.OptOut)]
    public class BookMarkDto : ModelBase
    {
        public BookMarkDto()
        {
            this.IsFile = false;
        }

        public BookMarkDto(string filePath)
        {
            this.FilePath = filePath;
            this.IsFile = true;
        }

        public string? FilePath { get; set; }
        public bool IsFile { get; set; }

        private int _Sort;

        public int Sort
        {
            get { return _Sort; }
            set { _Sort = value; }
        }

        private bool? _PasteStatus;

        /// <summary>
        /// 剪切状态
        /// </summary>
        public bool? CutStatus
        {
            get { return _PasteStatus; }
            set { _PasteStatus = value; this.DoNotify(nameof(CutStatus)); }
        }

        public void ChangedSort(int sort)
        {
            Sort = sort;
            this.DoNotify(nameof(Sort));
        }

        private ObservableConcurrentDictionaryEx<string, BookMarkDto> _Children;

        /// <summary>
        /// 子节点
        /// </summary>
        //[JsonProperty(ItemTypeNameHandling = TypeNameHandling.Auto)]
        public ObservableConcurrentDictionaryEx<string, BookMarkDto> Children
        {
            get
            {
                if (_Children == null)
                {
                    _Children = new ObservableConcurrentDictionaryEx<string, BookMarkDto>();
                }
                return _Children;
            }
            set { _Children = value; }
        }

        /// <summary>
        /// 子节点数量
        /// </summary>
        /// <returns></returns>
        public int ChildrenCount()
        {
            return _Children is null ? 0 : _Children.Count();
        }

        /// <summary>
        /// 是否有子节点
        /// </summary>
        /// <returns></returns>
        public bool HaveChildren()
        {
            return _Children != null && _Children.Any();
        }
    }
}