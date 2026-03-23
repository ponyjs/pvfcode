using Newtonsoft.Json;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.SearchModel.Enums;
using System.Text.RegularExpressions;

namespace PvfCode.Services.SearchModel
{
    /// <summary>
    /// 搜索配置
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class SearchConfig : ModelBase, ICloneable
    {
        public SearchConfig()
        {
            ReSet();
        }

        /// <summary>
        /// Api调用无需理会
        /// </summary>
        [JsonIgnore]
        public Regex Regex;

        /// <summary>
        /// 当允许智能补全时应设置为True
        /// </summary>
        [JsonIgnore]
        public bool ImmediatePopup
        {
            get
            {
                switch (this.Type)
                {
                    case SearchType.Num:
                        return false;

                    case SearchType.Strings:
                        return AppSetting.Instance.PublicSearchServiceOptions.OpenStringAndSectionCompletion;

                    case SearchType.FileName:
                        return AppSetting.Instance.PublicSearchServiceOptions.OpenFilePathCompletion;

                    case SearchType.ScriptContent:
                        return false;

                    case SearchType.Name:
                        return AppSetting.Instance.PublicSearchServiceOptions.OpenNameCompletion;
                }

                return false;
            }
        }

        /// <summary>
        /// 重置 配置
        /// </summary>
        public void ReSet()
        {
            this.SearchFolder = string.Empty;
            this.Keyword = string.Empty;
            this.Type = SearchType.Strings;
            this.SourceType = SearchSourceType.AllFiles;
            NormalUsing = SearchNormalUsing.None;
            RemoveOrKeep = RemoveOrKeepFileType.保留;
            this.FileTypesString = null;
            this.ScriptContent = string.Empty;
            this.ScriptContentStart = string.Empty;
            this.ScriptContentStop = string.Empty;
            this.Trait = false;
            this.UseSkipContentPreloadExtensions = true;
        }

        private string _SearchFolder;

        /// <summary>
        /// 搜索路径
        /// </summary>
        public string SearchFolder
        {
            get
            {
                if (_SearchFolder == null)
                {
                    _SearchFolder = string.Empty;
                }

                return _SearchFolder;
            }
            set
            {
                _SearchFolder = value; this.DoNotify(nameof(SearchFolder));
            }
        }

        private string _Keyword;

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string Keyword
        {
            get
            {
                if (_Keyword == null) _Keyword = string.Empty;
                return _Keyword;
            }
            set
            {
                _Keyword = value;
                this.DoNotify(nameof(Keyword));
            }
        }

        public string GetKey()
        {
            if (this.Type == SearchType.ScriptContent)
            {
                if (this.Trait)
                {
                    return string.IsNullOrEmpty(ScriptContentStart) ? "未命名" : ScriptContentStart;
                }
                else
                {
                    return string.IsNullOrEmpty(ScriptContent) ? "未命名" : ScriptContent;
                }
            }
            return string.IsNullOrEmpty(_Keyword) ? "未命名" : _Keyword;
        }

        private SearchType _Type;

        /// <summary>
        /// 搜索类型 整数？字符串？名称？脚本文件内容？
        /// </summary>
        public SearchType Type
        {
            get { return _Type; }
            set { _Type = value; this.DoNotify(nameof(Type)); this.DoNotify(nameof(ImmediatePopup)); }
        }

        private SearchSourceType _SourceType;

        /// <summary>
        /// 搜索源类型 0=全部文件 1=在搜索结果删除 2=在搜索结果查找
        /// </summary>
        public SearchSourceType SourceType
        {
            get { return _SourceType; }
            set { _SourceType = value; this.DoNotify(nameof(SourceType)); }
        }

        private SearchNormalUsing _NormalUsing;

        /// <summary>
        /// 搜索时 是否模糊搜索 是否使用正则
        /// </summary>
        public SearchNormalUsing NormalUsing
        {
            get { return _NormalUsing; }
            set { _NormalUsing = value; this.DoNotify(nameof(NormalUsing)); }
        }

        private bool _IsStartMatch;

        /// <summary>
        /// 开头匹配
        /// </summary>
        public bool IsStartMatch
        {
            get { return _IsStartMatch; }
            set
            {
                _IsStartMatch = value;
                this.DoNotify(nameof(IsStartMatch));
                if (value)
                {
                    _WholeWordMatch = false;
                    this.DoNotify(nameof(WholeWordMatch));
                }
            }
        }

        /// <summary>
        /// 要进行筛选的搜索结果集合 如果是从查找结果二次搜索 请在此处传入要搜索的文件路径集合
        /// </summary>
        public HashSet<string> SearchResult { get; set; }

        /// <summary>
        /// API调用请无视 搜索类型选择框是否可见 特征搜索下不可见
        /// </summary>
        [JsonIgnore]
        public bool ScriptContentSearchModeComBoBoxVisibility
        {
            get
            {
                return !this.Trait;
            }
        }

        /// <summary>
        /// Api调用请无视
        /// </summary>
        [JsonIgnore]
        public int ScriptContentSearchModeSelectedIndex
        {
            get
            {
                return (int)ScriptContentSearchMode;
            }
        }

        private ScriptContentSearchMode _ScriptContentSearchMode;

        /// <summary>
        /// 脚本文件搜索类型
        /// </summary>
        public ScriptContentSearchMode ScriptContentSearchMode
        {
            get { return _ScriptContentSearchMode; }
            set
            {
                _ScriptContentSearchMode = value;
                this.DoNotify(nameof(ScriptContentSearchMode));
            }
        }

        /// <summary>
        /// 搜索路径
        /// </summary>
        public bool IsUseLikeSearchPath { get; set; }

        private bool _UseSkipContentPreloadExtensions;

        /// <summary>
        /// 搜索时是否应用“新版PVF跳过预加载后缀”规则
        /// </summary>
        public bool UseSkipContentPreloadExtensions
        {
            get { return _UseSkipContentPreloadExtensions; }
            set { _UseSkipContentPreloadExtensions = value; this.DoNotify(nameof(UseSkipContentPreloadExtensions)); }
        }

        private bool _Trait;

        /// <summary>
        /// 特征搜索
        /// </summary>
        public bool Trait
        {
            get { return _Trait; }
            set { _Trait = value; this.DoNotify(nameof(Trait)); this.DoNotify(nameof(ScriptContentSearchModeComBoBoxVisibility)); }
        }

        private bool _UseRegularExpression;

        /// <summary>
        /// 使用正则表达式
        /// </summary>
        public bool UseRegularExpression
        {
            get { return _UseRegularExpression; }
            set { _UseRegularExpression = value; this.DoNotify(nameof(UseRegularExpression)); }
        }

        private bool _WholeWordMatch;

        /// <summary>
        /// 全词匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get { return _WholeWordMatch; }
            set
            {
                this._WholeWordMatch = value;
                this.DoNotify(nameof(WholeWordMatch));
                if (value)
                {
                    _IsStartMatch = false;
                    this.DoNotify(nameof(IsStartMatch));
                }
            }
        }

        /// <summary>
        /// 文件类型排除还是保留
        /// </summary>
        public RemoveOrKeepFileType RemoveOrKeep { get; set; }

        private List<string> _FileTypesString;

        /// <summary>
        /// 要保留或排除的文件类型集合 .equ .ani 如无需使用保持NULL
        /// </summary>
        public List<string> FileTypesString
        {
            get { return _FileTypesString; }
            set { _FileTypesString = value; this.DoNotify(nameof(FileTypesString)); }
        }

        private HashSet<string> _FileTypes;

        /// <summary>
        /// 后缀名类型集合 API调用请无视
        /// </summary>
        [JsonIgnore]
        public HashSet<string> FileTypes
        {
            get
            {
                if (_FileTypes == null)
                {
                    _FileTypes = new();
                    foreach (var item in Utools.EnumberHelper.EnumToList<PvfFileType>())
                    {
                        _FileTypes.Add('.' + item.EnumName);
                    }
                }
                return _FileTypes;
            }
        }

        private string _ScriptContent;

        /// <summary>
        /// 脚本文件搜索内容
        /// </summary>
        public string ScriptContent
        {
            get
            {
                return _ScriptContent is null ? string.Empty : _ScriptContent;
            }
            set { _ScriptContent = value; this.DoNotify(nameof(ScriptContent)); }
        }

        private string _ScriptContentStart;

        /// <summary>
        /// 特征搜索 开始内容
        /// </summary>
        public string ScriptContentStart
        {
            get { return _ScriptContentStart; }
            set { _ScriptContentStart = value; this.DoNotify(nameof(ScriptContentStart)); }
        }

        private string _ScriptContentStop;

        /// <summary>
        /// 特征搜索 结束内容
        /// </summary>
        public string ScriptContentStop
        {
            get { return _ScriptContentStop; }
            set { _ScriptContentStop = value; this.DoNotify(nameof(ScriptContentStop)); }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        /// <summary>
        /// 克隆对象
        /// </summary>
        /// <returns></returns>
        public SearchConfig CloneData()
        {
            return (SearchConfig)this.Clone();
        }
    }
}
