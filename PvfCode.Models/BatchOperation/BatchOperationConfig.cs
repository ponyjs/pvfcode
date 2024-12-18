using DevExpress.Mvvm;
using Newtonsoft.Json;
using PvfCode.Dot;
using PvfCode.Models.BatchOperation.Enums;
using PvfCode.Models.Pvf.Enums;

namespace PvfCode.Models.BatchOperation
{
    /// <summary>
    /// 批处理配置
    /// </summary>

    [JsonObject(MemberSerialization.OptOut)]
    public class BatchOperationConfig : ViewModelBase, ICloneable
    {
        private string _FindKeyword;

        /// <summary>
        /// 普通模式 查找关键字
        /// </summary>
        public string FindKeyword
        {
            get
            {
                if (_FindKeyword == null)
                {
                    _FindKeyword = string.Empty;
                }
                return _FindKeyword;
            }
            set
            {
                _FindKeyword = value;
                this.RaisePropertyChanged(nameof(FindKeyword));
            }
        }

        private string _ReplaceKeyword;

        /// <summary>
        /// 普通模式 替换关键字
        /// </summary>
        public string ReplaceKeyword
        {
            get
            {
                if (_ReplaceKeyword == null)
                {
                    _ReplaceKeyword = string.Empty;
                }
                return _ReplaceKeyword;
            }
            set { _ReplaceKeyword = value; this.RaisePropertyChanged(nameof(ReplaceKeyword)); }
        }

        private string _FindStartKeyword;

        /// <summary>
        /// 特征替换 开始特征字符串
        /// </summary>
        public string FindStartKeyword
        {
            get
            {
                if (string.IsNullOrEmpty(_FindStartKeyword))
                {
                    _FindStartKeyword = string.Empty;
                }
                return _FindStartKeyword;
            }
            set { _FindStartKeyword = value; this.RaisePropertyChanged(nameof(FindStartKeyword)); }
        }

        private string _FindEndKeyword;

        /// <summary>
        /// 特征替换 结束特征字符串
        /// </summary>
        public string FindEndKeyword
        {
            get
            {
                if (_FindEndKeyword == null)
                {
                    _FindEndKeyword = string.Empty;
                }
                return _FindEndKeyword;
            }
            set
            {
                _FindEndKeyword = value;
                this.RaisePropertyChanged(nameof(FindEndKeyword));
            }
        }

        private string _TraitReplaceKeyword;

        /// <summary>
        /// 特征替换 替换关键字
        /// </summary>
        public string TraitReplaceKeyword
        {
            get
            {
                if (_TraitReplaceKeyword == null)
                {
                    _TraitReplaceKeyword = string.Empty;
                }
                return _TraitReplaceKeyword;
            }
            set
            {
                _TraitReplaceKeyword = value;
                this.RaisePropertyChanged(nameof(TraitReplaceKeyword));
            }
        }

        private string _AddContent;

        /// <summary>
        /// 追加内容
        /// </summary>
        public string AddContent
        {
            get { return _AddContent == null ? "" : _AddContent; }
            set
            {
                _AddContent = value;
                this.RaisePropertyChanged(nameof(AddContent));
            }
        }

        /// <summary>
        /// 区分大小写
        /// </summary>
        public bool CaseSensitive
        {
            get { return GetProperty(() => CaseSensitive); }
            set { SetProperty(() => CaseSensitive, value); }
        }

        /// <summary>
        /// 使用正则表达式
        /// </summary>
        public bool RegularExpression
        {
            get { return GetProperty(() => RegularExpression); }
            set { SetProperty(() => RegularExpression, value); }
        }

        /// <summary>
        /// 全词语匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get { return GetProperty(() => WholeWordMatch); }
            set { SetProperty(() => WholeWordMatch, value); }
        }

        #region 删除指定标签

        /// <summary>
        /// 删除标签关键字
        /// </summary>
        public string DeleteSectionKeyword
        {
            get { return GetProperty(() => DeleteSectionKeyword); }
            set { SetProperty(() => DeleteSectionKeyword, value); }
        }
        /// <summary>
        /// 验证是否为标签
        /// </summary>
        /// <returns></returns>
        public ResultData HasSection()
        {
            ResultData re = new ResultData();
            if (string.IsNullOrEmpty(DeleteSectionKeyword) || DeleteSectionKeyword.Length < 3)
            {
                re.Msg = "标签不能为空！且长度不能小于3";
                return re;
            }
            if (DeleteSectionKeyword[0]!= '[' || DeleteSectionKeyword[DeleteSectionKeyword.Length-1]!= ']')
            {
                re.Msg = "错误的标签名 起始和结束字符必须时 []";
                return re;
            }
            return re;
        }
        public string GetEndSectionName()
        {

            return $"[/{DeleteSectionKeyword.Substring(1, DeleteSectionKeyword.Length - 2)}";


        }
        private int? _DeleteSectionLineNumber;

        /// <summary>
        /// 同时删除标签下面几行
        /// </summary>
        public int DeleteSectionLineNumber
        {
            get
            {
                if (_DeleteSectionLineNumber == null)
                {
                    _DeleteSectionLineNumber = 1;//默认一行
                }
                return _DeleteSectionLineNumber.Value;
            }
            set { _DeleteSectionLineNumber = value; this.RaisePropertyChanged(nameof(DeleteSectionLineNumber)); }
        }

        /// <summary>
        /// 删除指定标签 是否保留标签 不包含空行
        /// </summary>
        public bool KeepDeleteSection
        {
            get
            {
                return GetProperty(() => KeepDeleteSection); ;
            }
            set { SetProperty(() => KeepDeleteSection, value); }
        }

        /// <summary>
        /// 具有结束标签
        /// </summary>
        public bool HasEndSection
        {
            get
            {
                return GetProperty(() => HasEndSection); ;
            }
            set { SetProperty(() => HasEndSection, value); }
        }

        #endregion 删除指定标签

        /// <summary>
        /// 刷新关键字
        /// </summary>
        public void RefKeyword()
        {
            //this.FindKeyword = FindDocument.Text;
            //this.ReplaceKeyword = ReplaceDocument.Text;
            //this.FindEndKeyword = FindEndDocument.Text;
        }

        /// <summary>
        /// 允许使用正则表达式
        /// </summary>
        public bool RegularExpressionVisibility
        {
            get
            {
                switch (BatchOperationType)
                {
                    case BatchOperationType.TraitFindReplce:
                        return false;

                    default:
                        return true;
                }
            }
        }

        /// <summary>
        /// 选中的处理类型
        /// </summary>
        public int TabControlSelectedIndex
        {
            get
            {
                return (int)BatchOperationType;
            }
            set
            {
                BatchOperationType = (BatchOperationType)value;
                this.RaisePropertyChanged(nameof(TabControlSelectedIndex));
                this.RaisePropertiesChanged(nameof(RegularExpressionVisibility));
            }
        }

        /// <summary>
        /// 处理类型
        /// </summary>
        public BatchOperationType BatchOperationType
        {
            get { return GetProperty(() => BatchOperationType); }
            set { SetProperty(() => BatchOperationType, value); }
        }

        /// <summary>
        /// 要批处理的文件
        /// </summary>
        public HashSet<string> SourceFiles { get; set; }

        private RemoveOrKeepFileType? _RemoveOrKeepFileType;

        /// <summary>
        /// 过滤文件类型 排除或保留
        /// </summary>
        public RemoveOrKeepFileType RemoveOrKeepFileType
        {
            get
            {
                if (_RemoveOrKeepFileType == null) _RemoveOrKeepFileType = RemoveOrKeepFileType.保留;
                return _RemoveOrKeepFileType.Value;
            }
            set { _RemoveOrKeepFileType = value; this.RaisePropertyChanged(nameof(RemoveOrKeepFileType)); }
        }

        private List<string> _FileTypes;

        /// <summary>
        /// 要排除或保留的文件类型集合
        /// </summary>
        public List<string> FileTypes
        {
            get { return _FileTypes; }
            set { _FileTypes = value; this.RaisePropertyChanged(nameof(FileTypes)); }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        /// <summary>
        /// 克隆对象
        /// </summary>
        /// <returns></returns>
        public BatchOperationConfig CloneData()
        {
            return (BatchOperationConfig)this.Clone();
        }
    }
}