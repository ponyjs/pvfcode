using Newtonsoft.Json;
using PvfCode.Models.CodeCompletionModels;
using PvfCode.Models.Enums;
using PvfCode.Models.Options.Enums;
using PvfCode.Models.Pvf.Enums;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Media;

namespace PvfCode.Models.Options.Editor
{
    /// <summary>
    /// 编辑器设定
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class TextEditConfig : ModelBase
    {
        private EncodingType? _NutDefaultEncodingType;

        /// <summary>
        /// NUT文件的默认编码 默认KR
        /// </summary>
        public EncodingType NutDefaultEncodingType
        {
            get
            {
                return _NutDefaultEncodingType is null ? EncodingType.KR : _NutDefaultEncodingType.Value;
            }
            set
            {
                _NutDefaultEncodingType = value;
                this.DoNotify(nameof(NutDefaultEncodingType));
            }
        }



        private bool? _OpenKorStrQuote;

        /// <summary>
        /// 在文本编辑器的 Kor.Str文件中绘制引用按钮
        /// </summary>
        public bool OpenKorStrQuote
        {
            get
            {
                if (_OpenKorStrQuote == null)
                {
                    _OpenKorStrQuote = true;
                }
                return _OpenKorStrQuote.Value;
            }
            set
            {
                _OpenKorStrQuote = value; this.DoNotify(nameof(OpenKorStrQuote));
            }
        }

        private bool _AddEndTab;

        /// <summary>
        /// 在行尾添加tab制表符
        /// </summary>
        public bool AddEndTab
        {
            get { return _AddEndTab; }
            set { _AddEndTab = value; this.DoNotify(nameof(AddEndTab)); }
        }

        private bool? _LstDocumentNameGoFileNeedCtrl;

        /// <summary>
        /// lst右侧名称跳转文件是否需要按下Ctrl
        /// </summary>
        public bool LstDocumentNameGoFileNeedCtrl
        {
            get
            {
                return _LstDocumentNameGoFileNeedCtrl == null ? true : _LstDocumentNameGoFileNeedCtrl.Value;
            }
            set
            {
                _LstDocumentNameGoFileNeedCtrl = value;
                this.DoNotify(nameof(LstDocumentNameGoFileNeedCtrl));
            }
        }

        private bool? _ShowFirstColumnTab;

        /// <summary>
        /// 显示首行Tab;
        /// </summary>
        public bool ShowFirstColumnTab
        {
            get
            {
                if (_ShowFirstColumnTab == null)
                {
                    _ShowFirstColumnTab = true;
                }
                return _ShowFirstColumnTab.Value;
            }
            set
            {
                _ShowFirstColumnTab = value; this.DoNotify(nameof(ShowFirstColumnTab));
            }
        }

        /// <summary>
        /// 是否显示首行Tab
        /// </summary>
        public int FirstColumnTab
        {
            get
            {
                return ShowFirstColumnTab ? 1 : 0;
            }
        }

        private double? _PreviewAniPanelWidht;

        /// <summary>
        /// 预览页面大小
        /// </summary>
        public double PreviewAniPanelWidht
        {
            get
            {
                if (_PreviewAniPanelWidht == null)
                {
                    _PreviewAniPanelWidht = 200;
                }
                return _PreviewAniPanelWidht.Value;
            }
            set
            {
                _PreviewAniPanelWidht = value; this.DoNotify(nameof(PreviewAniPanelWidht));
            }
        }

        private double? _PreviewAniPanelHeight;

        /// <summary>
        /// 预览页面大小
        /// </summary>
        public double PreviewAniPanelHeight
        {
            get
            {
                if (_PreviewAniPanelHeight == null)
                {
                    _PreviewAniPanelHeight = 200;
                }
                return _PreviewAniPanelHeight.Value;
            }
            set
            {
                _PreviewAniPanelHeight = value; this.DoNotify(nameof(PreviewAniPanelHeight));
            }
        }

        private bool? _ShowAniPreviewPanel;

        /// <summary>
        /// 显示ani预览
        /// </summary>
        [JsonIgnore]
        public bool ShowAniPreviewPanel
        {
            get
            {
                if (_ShowAniPreviewPanel == null)
                {
                    // 如果ANI悬浮预览开启，则编辑器内ANI预览默认关闭
                    if (!AppSetting.Instance.PvfFilePreviewOptions.ForbidShowToolTip
                        && AppSetting.Instance.PvfFilePreviewOptions.EnableAniHoverPreview)
                    {
                        return false;
                    }
                    return true;
                }
                return _ShowAniPreviewPanel.Value;
            }
            set { _ShowAniPreviewPanel = value; this.DoNotify(nameof(ShowAniPreviewPanel)); }
        }

        private ItemCodeConvertItemNameConfiger _ItemCodeConvertItemNameConfiger;

        /// <summary>
        /// 物品代码转换物品名称配置项
        /// </summary>

        [JsonIgnore]
        public ItemCodeConvertItemNameConfiger ItemCodeConvertItemNameConfiger
        {
            get
            {
                //_ItemCodeConvertItemNameConfiger = null;
                if (_ItemCodeConvertItemNameConfiger == null)
                {
                    _ItemCodeConvertItemNameConfiger = new ItemCodeConvertItemNameConfiger();
                }

                return _ItemCodeConvertItemNameConfiger;
            }
            set
            {
                _ItemCodeConvertItemNameConfiger = value; DoNotify(nameof(ItemCodeConvertItemNameConfiger));
            }
        }

        private HashSet<string>? _NotUseFileListTooltip;

        /// <summary>
        /// 不使用 lst名称提示的 lst集合
        /// </summary>
        [JsonIgnore]
        public HashSet<string> NotUseFileListTooltip
        {
            get
            {
                if (_NotUseFileListTooltip == null)
                {
                    _NotUseFileListTooltip = new HashSet<string>();
                    _NotUseFileListTooltip.Add("aicharactername.lst");
                    _NotUseFileListTooltip.Add("itemname.lst");
                    _NotUseFileListTooltip.Add("monstername.lst");
                    _NotUseFileListTooltip.Add("npcname.lst");
                    _NotUseFileListTooltip.Add("passiveobjectname.lst");
                    _NotUseFileListTooltip.Add("skillname0.lst");
                    _NotUseFileListTooltip.Add("skillname1.lst");
                    _NotUseFileListTooltip.Add("skillname2.lst");
                    _NotUseFileListTooltip.Add("skillname3.lst");
                    _NotUseFileListTooltip.Add("skillname4.lst");
                    _NotUseFileListTooltip.Add("skillname5.lst");
                    _NotUseFileListTooltip.Add("skillname6.lst");
                    _NotUseFileListTooltip.Add("skillname7.lst");
                    _NotUseFileListTooltip.Add("skillname8.lst");
                    _NotUseFileListTooltip.Add("skillname9.lst");
                    _NotUseFileListTooltip.Add("n_quest/epicquest.lst");
                }
                return _NotUseFileListTooltip;
            }
            set
            {
                _NotUseFileListTooltip = value;
            }
        }

        #region 代码补全

        private List<CodeCompletionData> _CompletionDatas;

        /// <summary>
        /// 智能提示 数据
        /// </summary>
        [JsonIgnore]
        public List<CodeCompletionData> CompletionDatas
        {
            get
            {
                if (_CompletionDatas == null)
                {
                    _CompletionDatas = new List<CodeCompletionData>();
                }
                return _CompletionDatas;
            }
            set
            {
                _CompletionDatas = value;
            }
        }

        private List<CodeCompletionData> _CompletionDatasDisk;

        /// <summary>
        /// 本地保存的智能提示数据
        /// </summary>
        public List<CodeCompletionData> CompletionDatasDisk
        {
            get
            {
                if (_CompletionDatasDisk == null)
                {
                    _CompletionDatasDisk = new List<CodeCompletionData>();
                }
                return _CompletionDatasDisk;
            }
            set
            {
                _CompletionDatasDisk = value;
            }
        }

        /// <summary>
        /// 初始化智能提示数据
        /// </summary>
        /// <param name="items"></param>
        public void InitCompletionDatas(List<CodeCompletionData> items)
        {
            //var text = System.IO.File.ReadAllText(@"C:\Users\Administrator\Desktop\PvfCodeApi\test2.txt");
            //var datas = Utools.ObjectConversion.JsonToObject<List<CodeCompletionData>>(text);
            //CompletionDatas.AddRange(datas);
            CompletionDatas.AddRange(CompletionDatasDisk);
            foreach (var item in items)
            {
                if (CompletionDatas.FindIndex(it => it.Text == item.Text && it.CodeCompletScriptType == item.CodeCompletScriptType) == -1)
                {
                    CompletionDatas.Add(item);
                }
            }
        }

        /// <summary>
        /// 保存智能提示
        /// </summary>
        public void SaveCompletionDatas(CodeCompletionData data)
        {
            int olIndex = CompletionDatasDisk.FindIndex(it => it.Text == data.Text && it.CodeCompletScriptType == data.CodeCompletScriptType);
            if (olIndex != -1)
            {
                CompletionDatasDisk.RemoveAt(olIndex);
            }
            CompletionDatasDisk.Add(data);

            olIndex = CompletionDatas.FindIndex(it => it.Text == data.Text && it.CodeCompletScriptType == data.CodeCompletScriptType);

            if (olIndex != -1)
            {
                CompletionDatas.RemoveAt(olIndex);
            }
            CompletionDatas.Add(data);
        }

        /// <summary>
        /// 删除智能提示数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool DeleteCompletionData(CodeCompletionData data)
        {
            int olIndex = CompletionDatasDisk.FindIndex(it => it.HighlightingType == data.HighlightingType && it.Text == data.Text && it.CodeCompletScriptType == data.CodeCompletScriptType);
            if (olIndex != -1)
            {
                CompletionDatasDisk.RemoveAt(olIndex);

                olIndex = CompletionDatas.FindIndex(it => it.HighlightingType == data.HighlightingType && it.Text == data.Text && it.CodeCompletScriptType == data.CodeCompletScriptType);
                if (olIndex != -1)
                {
                    CompletionDatas.RemoveAt(olIndex);
                }
                return true;
            }
            return false;
        }

        #endregion 代码补全

        private HoverTooltipMode? _EditorCommentHoverTooltipMode;

        /// <summary>
        /// 编辑器智能翻译触发方式：
        /// </summary>
        public HoverTooltipMode EditorCommentHoverTooltipMode
        {
            get
            {
                if (_EditorCommentHoverTooltipMode == null)
                {
                    _EditorCommentHoverTooltipMode = HoverTooltipMode.鼠标移入;
                }
                return _EditorCommentHoverTooltipMode.Value;
            }

            set
            {
                _EditorCommentHoverTooltipMode = value; this.DoNotify(nameof(EditorCommentHoverTooltipMode));
            }
        }

        private HoverTooltipMode? _EditorItemCodeHoverTooltipMode;

        /// <summary>
        /// 物品代码智能提示 触发方式
        /// </summary>
        public HoverTooltipMode EditorItemCodeHoverTooltipMode
        {
            get
            {
                if (_EditorItemCodeHoverTooltipMode == null)
                {
                    _EditorItemCodeHoverTooltipMode = HoverTooltipMode.鼠标移入;
                }
                return _EditorItemCodeHoverTooltipMode.Value;
            }
            set
            {
                _EditorItemCodeHoverTooltipMode = value; this.DoNotify(nameof(EditorItemCodeHoverTooltipMode));
            }
        }

        private bool _SaveBeautifyNutCode;

        /// <summary>
        /// 保存文档时美化Nut代码
        /// </summary>
        public bool SaveBeautifyNutCode
        {
            get { return _SaveBeautifyNutCode; }
            set { _SaveBeautifyNutCode = value; }
        }

        private UnitComboLib.ViewModels.IUnitViewModel _SizeUnitLabel;

        /// <summary>
        /// 编辑器字体大小ComboBox绑定数据
        /// </summary>
        public UnitComboLib.ViewModels.IUnitViewModel SizeUnitLabel
        {
            get
            {
                if (_SizeUnitLabel == null)
                {
                    var items = new ObservableCollection<UnitComboLib.Models.ListItem>(GenerateScreenUnitList());
                    _SizeUnitLabel = UnitComboLib.UnitViewModeService.CreateInstance(items, new UnitComboLib.Models.Unit.Screen.ScreenConverter(), 0);
                }

                var g = _SizeUnitLabel.SelectedItem.DefaultValues;

                return _SizeUnitLabel;
            }
            set
            {
                _SizeUnitLabel = value;

                DoNotify(nameof(SizeUnitLabel));
            }
        }

        /// <summary>
        /// Initialize Scale View with useful units in percent and font point size
        /// </summary>
        /// <returns></returns>
        public IEnumerable<UnitComboLib.Models.ListItem> GenerateScreenUnitList()
        {
            List<UnitComboLib.Models.ListItem> unitList = new();
            var percentDefaults = new ObservableCollection<string>() { "25", "50", "75", "100", "125", "150", "175", "200", "300", "400", "500" };
            unitList.Add(new UnitComboLib.Models.ListItem(UnitComboLib.Models.Unit.Itemkey.ScreenPercent, "Percent", "%", percentDefaults));
            return unitList;
        }

        private int? _TruncateLongLineLength;

        /// <summary>
        /// 超长文本省略长度
        /// </summary>
        public int TruncateLongLineLength
        {
            get
            {
                if (_TruncateLongLineLength == null)
                {
                    _TruncateLongLineLength = 2000;
                }
                return _TruncateLongLineLength.Value;
            }
            set
            {
                _TruncateLongLineLength = value; this.DoNotify(nameof(TruncateLongLineLength));
            }
        }

        private HashSet<string> _AllowLinkHighlightedTheName;

        /// <summary>
        /// 允许创建链接文本的 高亮节点名称
        /// </summary>
        [JsonIgnore]
        public HashSet<string> AllowLinkHighlightedTheName
        {
            get
            {
                if (_AllowLinkHighlightedTheName == null)
                {
                    _AllowLinkHighlightedTheName = new HashSet<string>()
                    {
                       "String",
                        "Section",
                        "SectionEnd"
                    };
                }
                return _AllowLinkHighlightedTheName;
            }
        }

        private bool _ShowSpaces;

        /// <summary>
        /// 显示空格
        /// </summary>
        public bool ShowSpaces
        {
            get { return _ShowSpaces; }
            set { _ShowSpaces = value; DoNotify(nameof(ShowSpaces)); }
        }

        private bool? _ShowTabs;

        /// <summary>
        /// 显示Table
        /// </summary>
        public bool ShowTabs
        {
            get { return _ShowTabs == null ? true : _ShowTabs.Value; }
            set { _ShowTabs = value; DoNotify(nameof(ShowTabs)); }
        }

        private bool _ShowEndOfLine;

        /// <summary>
        /// 显示行尾
        /// </summary>
        public bool ShowEndOfLine
        {
            get { return _ShowEndOfLine; }
            set { _ShowEndOfLine = value; DoNotify(nameof(ShowEndOfLine)); }
        }

        private bool _WordWrap;

        /// <summary>
        /// 自动换行
        /// </summary>
        public bool WordWrap
        {
            get { return _WordWrap; }
            set { _WordWrap = value; DoNotify(nameof(WordWrap)); }
        }

        private bool? _EnableTextDragDrop;

        /// <summary>
        /// 启用文本拖放
        /// </summary>
        public bool EnableTextDragDrop
        {
            get
            {
                if (_EnableTextDragDrop == null)
                {
                    _EnableTextDragDrop = true;
                }

                return _EnableTextDragDrop.Value;
            }
            set
            {
                _EnableTextDragDrop = value; DoNotify(nameof(EnableTextDragDrop));
            }
        }

        private bool? _EnableVirtualSpace;

        /// <summary>
        /// 选中文本启用虚拟空间
        /// </summary>
        public bool EnableVirtualSpace
        {
            get
            {
                if (_EnableVirtualSpace == null)
                {
                    _EnableVirtualSpace = false;
                }
                return
                    _EnableVirtualSpace.Value;
            }
            set
            {
                _EnableVirtualSpace = value; DoNotify(nameof(EnableVirtualSpace));
            }
        }

        private bool _AutoCodeFolding;

        /// <summary>
        /// 打开文档时 自动折叠代码
        /// </summary>
        public bool UseAutoCodeFolding
        {
            get { return _AutoCodeFolding; }
            set { _AutoCodeFolding = value; DoNotify(nameof(UseAutoCodeFolding)); }
        }

        private Dictionary<int, SolidColorBrush> _FoldingGuideLineBurshs;

        private bool? _UseFoldingGuideLines;

        /// <summary>
        /// 启用折叠引导线
        /// </summary>
        public bool UseFoldingGuideLines
        {
            get
            {
                if (_UseFoldingGuideLines == null)
                {
                    _UseFoldingGuideLines = true;
                }
                return _UseFoldingGuideLines.Value;
            }
            set
            {
                _UseFoldingGuideLines = value;
                DoNotify(nameof(UseFoldingGuideLines));
            }
        }

        /// <summary>
        /// 折叠参考线配色
        /// 使用level获取颜色 在窗口启动完毕后从Theme赋值
        /// </summary>
        [JsonIgnore]
        public Dictionary<int, SolidColorBrush> FoldingGuideLineBrushs
        {
            get
            {
                if (_FoldingGuideLineBurshs == null)
                {
                    _FoldingGuideLineBurshs = new();
                }
                return _FoldingGuideLineBurshs;
            }
            set
            {
                _FoldingGuideLineBurshs = value;
            }
        }

        public void InitFoldingGuideLineBurshs(Control control)
        {
            FoldingGuideLineBrushs = new Dictionary<int, SolidColorBrush>();
            var s0 = (SolidColorBrush)control.FindResource("FoldingGuideLineBrush0"); s0?.Freeze();
            FoldingGuideLineBrushs.Add(0, s0);
            var s1 = (SolidColorBrush)control.FindResource("FoldingGuideLineBrush1"); s1?.Freeze();
            FoldingGuideLineBrushs.Add(1, s1);
            var s2 = (SolidColorBrush)control.FindResource("FoldingGuideLineBrush2"); s2?.Freeze();
            FoldingGuideLineBrushs.Add(2, s2);
            var s3 = (SolidColorBrush)control.FindResource("FoldingGuideLineBrush3"); s3?.Freeze();
            FoldingGuideLineBrushs.Add(3, s3);
            var s4 = (SolidColorBrush)control.FindResource("FoldingGuideLineBrush4"); s4?.Freeze();
            FoldingGuideLineBrushs.Add(4, s4);
        }

        public SolidColorBrush GetFoldingGuideLineBrush(int level)
        {
            if (level > 4)
            {
                level = 4;
            }
            return FoldingGuideLineBrushs.TryGetValue(level, out SolidColorBrush? val) ? val : AppSetting.Instance.ToColor("red");
        }

        private bool _SearchPanelKeywordConvertTW;

        /// <summary>
        /// 查找或搜索字符串转换为TW
        /// </summary>
        public bool SearchPanelKeywordConvertTW
        {
            get { return _SearchPanelKeywordConvertTW; }
            set { _SearchPanelKeywordConvertTW = value; DoNotify(nameof(_SearchPanelKeywordConvertTW)); }
        }

        private bool _SearchPanelNameConvertCode;

        /// <summary>
        /// 查找时 名称转换为代码
        /// </summary>
        public bool SearchPanelNameConvertCode
        {
            get { return _SearchPanelNameConvertCode; }
            set { _SearchPanelNameConvertCode = value; }
        }

        private bool? _SearchPanelFindNotFoundAllowMessageBox;

        /// <summary>
        /// 查找面板 查找不到时 允许弹出消息提示框
        /// </summary>
        public bool SearchPanelFindNotFoundAllowMessageBox
        {
            get
            {
                if (_SearchPanelFindNotFoundAllowMessageBox == null)
                {
                    _SearchPanelFindNotFoundAllowMessageBox = true;
                }
                return _SearchPanelFindNotFoundAllowMessageBox.Value;
            }
            set
            {
                _SearchPanelFindNotFoundAllowMessageBox = value; DoNotify(nameof(SearchPanelFindNotFoundAllowMessageBox));
            }
        }

        #region 文本编辑器配色

        private Dictionary<ThemeType, PvfEdiorHighlightingColorOptions>? _PvfEditorColorOptionDic;

        public Dictionary<ThemeType, PvfEdiorHighlightingColorOptions> PvfEditorColorOptionDic
        {
            get
            {
                if (_PvfEditorColorOptionDic == null)
                {
                    _PvfEditorColorOptionDic = new();
                }
                foreach (var item in Enum.GetValues(typeof(ThemeType)))
                {
                    var type = (ThemeType)Enum.Parse(typeof(ThemeType), item.ToString());
                    if (!_PvfEditorColorOptionDic.ContainsKey(type))
                    {
                        _PvfEditorColorOptionDic.Add(type, new PvfEdiorHighlightingColorOptions(type));
                    }
                }
                return _PvfEditorColorOptionDic;
            }
            set
            {
                _PvfEditorColorOptionDic = value;
                DoNotify(nameof(PvfEditorColorOptionDic));
            }
        }

        /// <summary>
        /// 当前高亮配色
        /// </summary>
        [JsonIgnore]
        public PvfEdiorHighlightingColorOptions NowEditorHighlightingColorOption
        {
            get
            {
                if (PvfEditorColorOptionDic.TryGetValue(AppSetting.Instance.NowThemeType, out var val))
                {
                    return val;
                }
                return null;
            }
        }

        /// <summary>
        /// 更新树配色颜色主题
        /// </summary>
        public void ChangedPvfEdiorHighlightingColorOptions()
        {
            DoNotify(nameof(NowEditorHighlightingColorOption));
        }

        #endregion 文本编辑器配色
    }
}