using DevExpress.Mvvm;
using Newtonsoft.Json;

namespace PvfCode
{
    /// <summary>
    /// 全局搜索选项
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class PublicSearchServiceOptions : ViewModelBase
    {

        private bool? _ToolbarShowNameSearchPanel;
        /// <summary>
        /// 在菜单栏显示一个名称搜索框
        /// </summary>
        public bool ToolbarShowNameSearchPanel
        {
            get
            {
                if (_ToolbarShowNameSearchPanel == null)
                {
                    _ToolbarShowNameSearchPanel = true;
                }
                return _ToolbarShowNameSearchPanel.Value;
            }
            set
            {
                _ToolbarShowNameSearchPanel = value;
                this.RaisePropertyChanged(nameof(ToolbarShowNameSearchPanel));
            }
        }

        private bool? _OpenStringAndSectionCompletion;

        /// <summary>
        ///搜索字符串/节时 输入框是否使用智能补全
        /// </summary>
        public bool OpenStringAndSectionCompletion
        {
            get
            {
                if (_OpenStringAndSectionCompletion == null)
                {
                    _OpenStringAndSectionCompletion = true;
                }
                return _OpenStringAndSectionCompletion.Value;
            }
            set
            {
                _OpenStringAndSectionCompletion = value;
                this.RaisePropertyChanged(nameof(OpenStringAndSectionCompletion));
            }
        }

        private bool? _OpenNameCompletion;

        /// <summary>
        /// 搜索名称是否使用智能补全
        /// </summary>
        public bool OpenNameCompletion
        {
            get
            {
                if (_OpenNameCompletion == null)
                {
                    _OpenNameCompletion = true;
                }
                return _OpenNameCompletion.Value;
            }
            set
            {
                _OpenNameCompletion = value;
                this.RaisePropertyChanged(nameof(OpenNameCompletion));
            }
        }

        private bool? _OpenFilePathCompletion;

        /// <summary>
        /// 搜索路径是否使用智能补全
        /// </summary>
        public bool OpenFilePathCompletion
        {
            get
            {
                if (_OpenFilePathCompletion == null)
                {
                    _OpenFilePathCompletion = true;
                }
                return _OpenFilePathCompletion.Value;
            }
            set
            {
                _OpenFilePathCompletion = value;
                this.RaisePropertyChanged(nameof(OpenFilePathCompletion));
            }
        }

        private int? _TakeNumber;

        /// <summary>
        /// 智能补全默认显示条数 数量越少效率越高
        /// </summary>
        public int TakeNumber
        {
            get
            {
                if (_TakeNumber == null)
                {
                    _TakeNumber = 20;
                }
                return _TakeNumber.Value;
            }
            set
            {
                _TakeNumber = value;
                this.RaisePropertyChanged(nameof(TakeNumber));
            }
        }

        /// <summary>
        /// 禁用 回车键搜索
        /// </summary>
        public bool DisableEnterShortcutsSearch
        {
            get { return GetProperty(() => DisableEnterShortcutsSearch); }
            set { SetProperty(() => DisableEnterShortcutsSearch, value); }
        }
    }
}