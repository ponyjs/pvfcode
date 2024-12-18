using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Newtonsoft.Json;
using PvfCode.Models.Enums;
using PvfCode.Models.Options.Enums;
using System.Windows.Media;

namespace PvfCode
{
    /// <summary>
    /// 树列表
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class TreeConfig : ViewModelBase
    {
        public delegate void TreeShowNpkIconChanged();

        public event TreeShowNpkIconChanged EventTreeShowNpkIconChanged;

        [Command]
        public void TreeShowNpkIconC()
        {
            EventTreeShowNpkIconChanged?.Invoke();
        }

        private bool? _TreeShowNpkIcon;

        /// <summary>
        /// 文件资源管理器 从NPK载入图标
        /// </summary>
        public bool TreeShowNpkIcon
        {
            get
            {
                if (_TreeShowNpkIcon == null)
                {
                    _TreeShowNpkIcon = true;
                }
                return _TreeShowNpkIcon.Value;
            }
            set
            {
                _TreeShowNpkIcon = value;

                this.RaisePropertyChanged(nameof(TreeShowNpkIcon));
            }
        }

        private bool? _UseRarityColor;

        //使用[rarity]对物品名称着色
        public bool UseRarityColor
        {
            get
            {
                if (_UseRarityColor == null) _UseRarityColor = true;
                return _UseRarityColor.Value;
            }
            set
            {
                _UseRarityColor = value; this.RaisePropertyChanged(nameof(UseRarityColor));
            }
        }

        private bool? _TreeListControlTopShowFilePathTextBox;

        /// <summary>
        /// 在文件资源管理器顶部显示 焦点节点路径显示框
        /// </summary>
        public bool TreeListControlTopShowFilePathTextBox
        {
            get
            {
                if (_TreeListControlTopShowFilePathTextBox == null)
                {
                    _TreeListControlTopShowFilePathTextBox = true;
                }
                return _TreeListControlTopShowFilePathTextBox.Value;
            }
            set
            {
                _TreeListControlTopShowFilePathTextBox = value;
                this.RaisePropertyChanged(nameof(TreeListControlTopShowFilePathTextBox));
            }
        }

        private bool _GetItemCodeSort;

        /// <summary>
        /// 获取代码时是否排序
        /// </summary>
        public bool GetItemCodeSort
        {
            get { return _GetItemCodeSort; }
            set { _GetItemCodeSort = value; this.RaisePropertyChanged(nameof(GetItemCodeSort)); }
        }

        private bool _GetItemNameAndItemCodeIsSort;

        /// <summary>
        /// 获取名称 代码时 是否进行排序！注 如果代码在前则使用代码排序 名称在前则使用名称排序
        /// </summary>
        public bool GetItemNameAndItemCodeIsSort
        {
            get { return _GetItemNameAndItemCodeIsSort; }
            set { _GetItemNameAndItemCodeIsSort = value; this.RaisePropertyChanged(nameof(GetItemNameAndItemCodeIsSort)); }
        }

        private TreeListGetItemNameAndItemCodeFormat _TreeListGetItemNameAndItemCodeFormat;

        /// <summary>
        /// 获取名称 代码时的格式 名称在前还是代码在前
        /// </summary>
        public TreeListGetItemNameAndItemCodeFormat TreeListGetItemNameAndItemCodeFormat
        {
            get { return _TreeListGetItemNameAndItemCodeFormat; }
            set { _TreeListGetItemNameAndItemCodeFormat = value; this.RaisePropertyChanged(nameof(TreeListGetItemNameAndItemCodeFormat)); }
        }

        private string _GetItemNameAndItemCodeSplitChar;

        /// <summary>
        /// 获取物品代码和物品名称时分割的字符 默认为：----
        /// </summary>
        public string GetItemNameAndItemCodeSplitChar
        {
            get
            {
                if (string.IsNullOrEmpty(_GetItemNameAndItemCodeSplitChar))
                {
                    _GetItemNameAndItemCodeSplitChar = "----";
                }
                return _GetItemNameAndItemCodeSplitChar;
            }
            set
            {
                _GetItemNameAndItemCodeSplitChar = value; this.RaisePropertyChanged(nameof(GetItemNameAndItemCodeSplitChar));
            }
        }

        private bool? _TwConvertSimplified;

        /// <summary>
        /// TW编码时 文件资源管理器 繁体转换简体
        /// </summary>
        public bool TwConvertSimplified
        {
            get
            {
                if (_TwConvertSimplified == null)
                {
                    _TwConvertSimplified = true;
                }
                return _TwConvertSimplified.Value;
            }
            set
            {
                _TwConvertSimplified = value; this.RaisePropertyChanged(nameof(TwConvertSimplified));
            }
        }

        private bool _ShowHorizontalLines;

        /// <summary>
        /// 显示水平分割线
        /// </summary>
        public bool ShowHorizontalLines
        {
            get { return _ShowHorizontalLines; }
            set { _ShowHorizontalLines = value; this.RaisePropertyChanged(nameof(ShowHorizontalLines)); }
        }

        private bool _AllowHorizontalScrollingAutoWidth;

        /// <summary>
        /// 水平滚动条 自动宽度
        /// </summary>
        public bool AllowHorizontalScrollingAutoWidth
        {
            get
            {
                return _AllowHorizontalScrollingAutoWidth;
            }
            set
            {
                _AllowHorizontalScrollingAutoWidth = value;
                this.RaisePropertyChanged(nameof(AllowHorizontalScrollingAutoWidth));
            }
        }

        public SolidColorBrush TreeFilePathForeBrush { get; set; }

        private Dictionary<ThemeType, TreeColorConfig>? _TreeSolidColors;

        public Dictionary<ThemeType, TreeColorConfig> TreeSolidColors
        {
            get
            {
                if (_TreeSolidColors == null)
                {
                    _TreeSolidColors = new();
                }
                foreach (var item in Enum.GetValues(typeof(ThemeType)))
                {
                    var type = (ThemeType)Enum.Parse(typeof(ThemeType), item.ToString());
                    if (!_TreeSolidColors.ContainsKey(type))
                    {
                        _TreeSolidColors.Add(type, new TreeColorConfig(type));
                    }
                }
                return _TreeSolidColors;
            }
            set
            {
                _TreeSolidColors = value;
                this.RaisePropertyChanged(nameof(TreeSolidColors));
            }
        }

        /// <summary>
        /// 更新树配色颜色主题
        /// </summary>
        public void ChangedNowTreeColorConfig()
        {
            //var r = TreeSolidColors;
            //var s = NowTreeColorConfig;
            //var g = AppSetting.Instance.NowThemeType;
            this.RaisePropertyChanged(nameof(NowTreeColorConfig));
        }

        [JsonIgnore]
        public TreeColorConfig NowTreeColorConfig
        {
            get
            {
                if (TreeSolidColors.TryGetValue(AppSetting.Instance.NowThemeType, out var val))
                {
                    return val;
                }
                return null;
            }
        }

        private bool _ImportTreeListAutoExpandAllNodes;

        /// <summary>
        /// 导入页面 树列表自动展开所有节点
        /// </summary>
        public bool ImportTreeListAutoExpandAllNodes
        {
            get { return _ImportTreeListAutoExpandAllNodes; }
            set { _ImportTreeListAutoExpandAllNodes = value; this.RaisePropertyChanged(nameof(ImportTreeListAutoExpandAllNodes)); }
        }

        private bool _UseEvenRowBackground;

        /// <summary>
        /// 使用偶数行背景
        /// </summary>
        public bool UseEvenRowBackground
        {
            get { return _UseEvenRowBackground; }
            set { _UseEvenRowBackground = value; this.RaisePropertyChanged(nameof(UseEvenRowBackground)); }
        }

        private bool _CopyFilesSetToClipboard;

        /// <summary>
        /// 文件资源管理器复制时 拷贝路径到剪切板
        /// </summary>
        public bool CopyFilesSetToClipboard
        {
            get { return _CopyFilesSetToClipboard; }
            set { _CopyFilesSetToClipboard = value; this.RaisePropertyChanged(nameof(CopyFilesSetToClipboard)); }
        }
    }
}