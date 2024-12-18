using DevExpress.Mvvm;
using Newtonsoft.Json;
using PvfCode.Dot;

using PvfCode.ViewModels.Description.FileListDescription;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels.Enums;
using WinCopies.Util;
using System.Linq;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.DocumentFolder.SearchViewModels
{
    [JsonObject(MemberSerialization.OptOut)]
    public class SearchConfig : ViewModelBase
    {
        public SearchConfig()
        {
        }

        private SourceType? _SourceType;

        public SourceType SourceType
        {
            get
            {
                if (_SourceType == null)
                {
                    _SourceType = SourceType.当前文档;
                }
                return _SourceType.Value;
            }
            set
            {
                _SourceType = value;
                this.RaisePropertyChanged(nameof(SourceType));
                OnConfigChanged();
            }
        }

        private SearchType _SearchType;

        /// <summary>
        /// 查找或替换类型 查找全部 查找上一个或下一个
        /// </summary>
        public SearchType SearchType
        {
            get { return _SearchType; }
            set
            {
                _SearchType = value;
                this.RaisePropertyChanged(nameof(SearchType));
                OnConfigChanged();
            }
        }

        private string _FindKeyword;

        public string FindKeyword
        {
            get
            {
                if (_FindKeyword == null)
                {
                    _FindKeyword = string.Empty;
                }

                return AppSetting.Instance.EditConfig.SearchPanelKeywordConvertTW ? Utools.ChineseHelper.ToTraditional(_FindKeyword) : _FindKeyword;
            }
            set
            {
                _FindKeyword = value;
                this.RaisePropertyChanged(nameof(FindKeyword));
                OnConfigChanged();
            }
        }

        /// <summary>
        /// 查找或搜索字符串转换为TW
        /// </summary>
        public bool KeywordConvertTW
        {
            get { return AppSetting.Instance.EditConfig.SearchPanelKeywordConvertTW; }
            set
            {
                AppSetting.Instance.EditConfig.SearchPanelKeywordConvertTW = value;
                this.RaisePropertyChanged(nameof(KeywordConvertTW));
                OnConfigChanged();
            }
        }

        public bool NameConvertCode
        {
            get
            {
                return AppSetting.Instance.EditConfig.SearchPanelNameConvertCode;
            }
            set
            {
                AppSetting.Instance.EditConfig.SearchPanelNameConvertCode = value;
                this.RaisePropertyChanged(nameof(NameConvertCode));
                OnConfigChanged();
            }
        }

        private string _ReplaceKeyword;

        public string ReplaceKeyword
        {
            get
            {
                if (_ReplaceKeyword == null)
                {
                    _ReplaceKeyword = string.Empty;
                }
                return AppSetting.Instance.EditConfig.SearchPanelKeywordConvertTW ? Utools.ChineseHelper.ToTraditional(_ReplaceKeyword) : _ReplaceKeyword;
            }
            set
            {
                _ReplaceKeyword = value;
                this.RaisePropertyChanged(nameof(ReplaceKeyword));
                //替换文本更改时不需要通知
                //OnConfigChanged();
            }
        }

        /// <summary>
        /// 区分大小写
        /// </summary>
        public bool CaseSensitive
        {
            get { return GetProperty(() => CaseSensitive); }
            set { SetProperty(() => CaseSensitive, value, OnConfigChanged); }
        }

        /// <summary>
        /// 使用正则表达式
        /// </summary>
        public bool RegularExpression
        {
            get { return GetProperty(() => RegularExpression); }
            set { SetProperty(() => RegularExpression, value, OnConfigChanged); }
        }

        /// <summary>
        /// 全词语匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get { return GetProperty(() => WholeWordMatch); }
            set { SetProperty(() => WholeWordMatch, value, OnConfigChanged); }
        }

        public delegate void DelegateConfigChanged();

        /// <summary>
        /// 搜索配置更改
        /// </summary>

        public event DelegateConfigChanged EventDelegateConfigChanged;

        public void OnConfigChanged()
        {
            EventDelegateConfigChanged?.Invoke();
        }

        /// <summary>
        /// 将物品名称转换为代码
        /// </summary>
        /// <returns></returns>
        public async Task<ResultData<int>> ItemNameConvertItemCode()
        {
            ResultData<int> re = new ResultData<int>();
            if (string.IsNullOrEmpty(this.FindKeyword))
            {
                re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("EditorSearchItemCodeConvertNameErr");
                return re;
            }
            if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadPvfPackFirst");
                return re;
            }
   
            var service = new PvfCode.Services.SearchModel.SearchService(new Services.SearchModel.SearchConfig
            {
                Keyword = this.FindKeyword,
                NormalUsing= PvfCode.Services.SearchModel.SearchNormalUsing.None,
                Type = Services.SearchModel.SearchType.Strings,
                WholeWordMatch = true,
                 SourceType= Services.SearchModel.SearchSourceType.AllFiles,
                 IsStartMatch=false
            }, AppCore.ViewModelBase.PVF);

            var fileList = await service.Search();
            if (fileList.IsError)
            {
                re.Msg = fileList.Msg;
                return re;
            }

            if (fileList.Data == null || !fileList.Data.Any())
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFindCode"), FindKeyword) ;
            }
            else
            {
                int? itemCode = null;
                foreach (var item in fileList.Data)
                {
                    var file = AppCore.ViewModelBase.PVF.GetFile(item);
                    if (file != null && file.IsScriptFile)
                    {
                        if (file.ItemCode != null)
                        {
                            itemCode = file.ItemCode;
                            break;
                        }
                    }
                }
                if (itemCode == null)
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFindCode"), FindKeyword);
                }
                else
                {
                    re.Data = itemCode.Value;
                }
            }
            return re;
        }
    }
}