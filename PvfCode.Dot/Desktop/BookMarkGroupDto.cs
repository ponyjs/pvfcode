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
    /// <summary>
    /// 书签容器
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class BookMarkGroupDto : ModelBase, IBookMarkGroup
    {
        private ObservableConcurrentDictionaryEx<string, BookMarkDto> _Trees;

        //[JsonProperty(ItemTypeNameHandling = TypeNameHandling.Auto)]
        public ObservableConcurrentDictionaryEx<string, BookMarkDto> Trees
        {
            get
            {
                if (_Trees == null)
                {
                    _Trees = new ObservableConcurrentDictionaryEx<string, BookMarkDto>();
                    _Trees.Add("我的书签", new BookMarkDto());
                    this.Create = DateTime.Now;
                    this.UpdateTime = DateTime.Now;
                }
                return _Trees;
            }
            set { _Trees = value; this.DoNotify(nameof(Trees)); }
        }

        private bool _IsShare;

        /// <summary>
        /// 是否共享
        /// </summary>
        public bool IsShare
        {
            get { return _IsShare; }
            set { _IsShare = value; this.DoNotify(nameof(IsShare)); }
        }

        public DateTime UpdateTime { get; set; }

        public DateTime Create { get; set; }

        private string _Title;

        public string Title
        {
            get
            {
                return _Title;
            }
            set
            {
                _Title = value;
                this.DoNotify(nameof(Title));
            }
        }

        private string _Instructions;

        /// <summary>
        /// 简要说明
        /// </summary>
        public string Instructions
        {
            get { return _Instructions; }
            set { _Instructions = value; this.DoNotify(nameof(Instructions)); }
        }

        private string _DetailedInstructions;

        /// <summary>
        /// 详细说明
        /// </summary>
        public string DetailedInstructions
        {
            get
            {
                if (string.IsNullOrEmpty(_DetailedInstructions))
                {
                    _DetailedInstructions = "//您的书签详细说明\r\n//为鼓励作者共享 该处允许适当投放广告";
                }
                return _DetailedInstructions;
            }
            set
            {
                _DetailedInstructions = value;
                this.DoNotify(nameof(DetailedInstructions));
            }
        }

        private decimal _Money;

        /// <summary>
        /// 售价
        /// </summary>
        public decimal Money
        {
            get { return _Money; }
            set { _Money = value; this.DoNotify(nameof(Money)); }
        }

        public int Id { get; set; }
        public int DownLoadNumber { get; set; }

        public string NickName { get; set; }
        public string Avatar { get; set; }

        public string CheckTitle(IDictionary<string, BookMarkDto> source, string title)
        {
            string temp = title;
            int num = 0;
            while (source.ContainsKey(temp))
            {
                temp = $"{title}({num})";
                num++;
            }
            return temp;
        }

        public KeyValuePair<string, BookMarkDto> AddNode(string title, BookMarkDto bookMarkData, IDictionary<string, BookMarkDto>? source)
        {
            title = this.CheckTitle(source, title);
            source.TryAdd(title, bookMarkData);
            this.UpdateTime = DateTime.Now;
            return source.First(it => it.Key == title);
        }

        /// <summary>
        /// 下载保存书签
        /// </summary>
        /// <param name="source">源</param>
        /// <param name="isMerge">是否合并</param>
        public void DownSaveBookMark(ObservableConcurrentDictionaryEx<string, BookMarkDto> source, bool isMerge)
        {
            if (isMerge)
            {
                source = source["我的书签"].Children;
                var target = this.Trees["我的书签"].Children;

                MergeBookMark(source, target);
            }
            else
            {
                this.Trees = source;
            }
        }

        //合并书签
        private void MergeBookMark(IDictionary<string, BookMarkDto> source, ObservableConcurrentDictionaryEx<string, BookMarkDto> target)
        {
            foreach (var item in source)
            {
                if (item.Value.IsFile)
                {
                    if (!target.ContainsKey(item.Key))
                    {
                        item.Value.Sort = GetSortNum(target.Values);
                        target.Add(item);
                    }
                }
                else
                {
                    //判断文件夹是否存在
                    if (target.ContainsKey(item.Key))
                    {
                        //如果目标 目录下没有节点则直接添加
                        if (!target[item.Key].HaveChildren())
                        {
                            if (item.Value.HaveChildren())
                            {
                                var sortNum = 0;
                                foreach (var item1 in item.Value.Children)
                                {
                                    item1.Value.Sort = sortNum;
                                    sortNum++;
                                }
                                target[item.Key].Children.AddRange(item.Value.Children);
                            }
                        }
                        else
                        {
                            //合并文件夹下的书签
                            MergeBookMark(item.Value.Children, target[item.Key].Children);
                        }
                    }
                    else
                    {
                        item.Value.Sort = GetSortNum(target.Values);
                        target.Add(item);
                    }
                }
            }
        }

        private int GetSortNum(IEnumerable<BookMarkDto> list)
        {
            if (!list.Any())
            {
                return 0;
            }
            return list.Max(it => it.Sort) + 1;
        }
    }
}