using DevExpress.Mvvm;
using DevExpress.Mvvm.POCO;
using Newtonsoft.Json;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.interfaces;
using PvfCode.LoggerBase;

using PvfCode.Models.Enums;
using PvfCode.Models.Images;
using PvfCode.Models.Macro;
using PvfCode.Models.Options;
using PvfCode.Models.Options.AniDesigner;
using PvfCode.Models.Options.Editor;
using PvfCode.Models.Options.Enums;
using PvfCode.Models.Options.GMTool;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Utools;

namespace PvfCode
{
    public class RDAREncodeKey
    {
        public string version { get; set; }
        public string HeadKey { get; set; }
        public string HashKey { get; set; }
        public string StringAKey { get; set; }
        public string StringWKey { get; set; }
        public string GroupWKey { get; set; }
        public string BodyKey { get; set; }

        public uint HashValue1 { get; set; }

        public uint HashValue2 { get; set; }

        public uint HashValue3 { get; set; }

        public uint StringValue1 { get; set; }

        public uint StringValue2 { get; set; }

        public string StringLstFileName { get; set; }

        public List<string> ListFileLists { get; set; } = new List<string>();

    }

    public class TextEditorTypeBySelf
    {
        public string fileName;
        public string fileExt;
        public string name;
        public int count;
    }
    public class LabeledTextEditor
    {
        public string lable;
        public string name;
    }


    public class AppSetting : ModelBase
    {
        public static string ConfigPwd = "!#$%&*((qsdV2321SDFSD";

        public string Version { get; set; }

        /// <summary>
        /// 应用程序配置项根目录
        /// </summary>
        public static string AppBasePath
        {
            get
            {
                var appPath = System.IO.Path.Combine(AppContext.BaseDirectory, "Options");
                Utools.FileHelper.CheckDir(appPath);
                return appPath;
            }
        }

        public static string LayoutSavePath
        {
            get
            {
                return System.IO.Path.Combine(AppBasePath, "pvfUtility.Layout");
            }
        }

        private PvfFilePreviewOptions _PvfFilePreviewOptions;

        public PvfFilePreviewOptions PvfFilePreviewOptions
        {
            get
            {
                if (_PvfFilePreviewOptions == null)
                {
                    _PvfFilePreviewOptions = new PvfFilePreviewOptions();
                }
                return _PvfFilePreviewOptions;
            }
            set
            {
                _PvfFilePreviewOptions = value;
            }
        }

        private GMToolOptions _GMToolOptions;

        public GMToolOptions GMToolOptions
        {
            get
            {
                if (_GMToolOptions == null)
                {
                    _GMToolOptions = new GMToolOptions();
                }
                return _GMToolOptions;
            }
            set
            {
                _GMToolOptions = value;
            }
        }

        /// <summary>
        /// 保存路径
        /// </summary>
        private static string SettingSavePath
        {
            get
            {
                var path = System.IO.Path.Combine(AppBasePath, "AppConfig.bin");
                Utools.FileHelper.CheckDir(System.IO.Path.GetDirectoryName(path));
                return path;
            }
        }

        private static AppSetting _Instance;

        public static AppSetting Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = ReadSetting();
                }

                return _Instance;
            }
            set
            {
                _Instance = value;
            }
        }

        private AniDesignerConfig? _AniDesigner;

        /// <summary>
        /// ANI设计器的配置
        /// </summary>
        public AniDesignerConfig AniDesigner
        {
            get
            {
                if (_AniDesigner == null)
                    _AniDesigner = new AniDesignerConfig();
                return _AniDesigner;
            }
            set
            {
                _AniDesigner = value; this.DoNotify(nameof(AniDesigner));
            }
        }

        private LangType? _CurrentLnag;

        /// <summary>
        /// 当前语言
        /// </summary>
        public LangType CurrentLang
        {
            get
            {
                if (_CurrentLnag == null)
                {
                    _CurrentLnag = LangType.中文简体;
                }
                return _CurrentLnag.Value;
            }
            set
            {
                _CurrentLnag = value;
                this.DoNotify(nameof(CurrentLang));
            }
        }

        private LuanguageOptions _LuanguageOptions;

        public LuanguageOptions LuanguageOptions
        {
            get
            {
                if (_LuanguageOptions == null)
                {
                    _LuanguageOptions = new LuanguageOptions();
                }
                return _LuanguageOptions;
            }
            set
            {
                _LuanguageOptions = value;
            }
        }

        private bool? _ChildWindowAttachmentMainWindow;

        /// <summary>
        /// 子窗口 依附于主窗口 False则 子窗口独立 这不适用于所有子窗口 近适用于一些比较大的窗口 比如独立掉落编辑器
        /// </summary>
        public bool ChildWindowAttachmentMainWindow
        {
            get
            {
                if (_ChildWindowAttachmentMainWindow == null)
                {
                    _ChildWindowAttachmentMainWindow = true;
                }
                return _ChildWindowAttachmentMainWindow.Value;
            }
            set
            {
                _ChildWindowAttachmentMainWindow = value;
                this.DoNotify(nameof(ChildWindowAttachmentMainWindow));
            }
        }

        private double _FontSize;

        public double FontSize
        {
            get
            {
                return _FontSize < 3 ? 12 : _FontSize;
            }
            set
            {
                _FontSize = value;
                this.DoNotify(nameof(FontSize));
            }
        }

        public List<double>? FontSizeList
        {
            get; set;
        } = new List<double> {3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 22, 24, 26, 28, 30,
                    32, 34, 36, 38, 40, 44, 48, 52, 56, 60, 64, 68, 72, 76, 80, 88, 96, 104, 112, 120, 128, 136, 144
                };

        /// <summary>
        /// 第一次使用 用于设定默认主题
        /// </summary>
        public bool? FirstTime { get; set; }

        private GameOptions _GameOptions;

        public GameOptions GameOptions
        {
            get
            {
                if (_GameOptions == null)
                    _GameOptions = new GameOptions();
                return _GameOptions;
            }
            set
            {
                _GameOptions = value;
            }
        }

        private ImagePacks2Options _ImagePacks2Options;

        /// <summary>
        /// NPK模型 选项
        /// </summary>
        public ImagePacks2Options ImagePacks2Options
        {
            get
            {
                if (_ImagePacks2Options == null)
                {
                    _ImagePacks2Options = new ImagePacks2Options();
                }
                return _ImagePacks2Options;
            }
            set
            {
                _ImagePacks2Options = value;
            }
        }

        private PvfDocumentOptions _PvfDocumentOptions;

        public PvfDocumentOptions PvfDocumentOptions
        {
            get
            {
                if (_PvfDocumentOptions == null)
                {
                    _PvfDocumentOptions = new PvfDocumentOptions();
                }
                return _PvfDocumentOptions;
            }
            set
            {
                _PvfDocumentOptions = value;
            }
        }

        private StoreOptions _StoreOptions;

        public StoreOptions StoreOptions
        {
            get
            {
                if (_StoreOptions == null)
                {
                    _StoreOptions = new();
                }

                return _StoreOptions;
            }
            set
            {
                _StoreOptions = value;
            }
        }

        public string MAC { get; set; }

        private bool _UploadScriptFileContentFormatting;

        /// <summary>
        /// 上传PVF格式化文档
        /// </summary>
        public bool UploadScriptFileContentFormatting
        {
            get { return _UploadScriptFileContentFormatting; }
            set { _UploadScriptFileContentFormatting = value; this.DoNotify(nameof(UploadScriptFileContentFormatting)); }
        }

        public void InitMac()
        {
            try
            {
                var mac = SystemInfo.GetDiskInfo().FirstOrDefault()?.SerialNumber;
                if (mac == null)
                {
                    return;
                }
                if (this.MAC != mac)
                {
                    this.LoginUser = null;
                }
                this.MAC = mac;
            }
            catch (Exception)
            {
            }
        }

        private WindowSizeConfigOptions _WindowSizeConfig;

        /// <summary>
        /// 窗体大小记录
        /// </summary>
        public WindowSizeConfigOptions WindowSizeConfigOptions
        {
            get
            {
                if (_WindowSizeConfig == null)
                {
                    _WindowSizeConfig = new WindowSizeConfigOptions();
                }

                return _WindowSizeConfig;
            }
            set
            {
                _WindowSizeConfig = value;
            }
        }

        private MacroGroup _MacroGroup;

        /// <summary>
        /// 宏组
        /// </summary>
        public MacroGroup MacroGroup
        {
            get
            {
                if (_MacroGroup == null)
                {
                    _MacroGroup = new MacroGroup();
                }
                return _MacroGroup;
            }
            set
            {
                _MacroGroup = value; this.DoNotify(nameof(MacroGroup)); /*MacroGroup.DoNotifyTrees();*/
            }
        }

        public LoginAccountRes LoginUser { get; set; }

        private BookMarkGroupDto _BookMarkGroup;

        /// <summary>
        /// 书签容器
        /// </summary>
        public BookMarkGroupDto BookMarkGroup
        {
            get
            {
                if (_BookMarkGroup == null)
                {
                    _BookMarkGroup = new BookMarkGroupDto();
                }
                return _BookMarkGroup;
            }
            set
            {
                _BookMarkGroup = value;
            }
        }

        private PvfOptions _PvfConfig;

        public PvfOptions PvfConfig
        {
            get
            {
                if (_PvfConfig == null)
                {
                    _PvfConfig = new PvfOptions();
                }
                return _PvfConfig;
            }
            set
            {
                _PvfConfig = value;
            }
        }

        private TextEditConfig _EditConfig;

        public TextEditConfig EditConfig
        {
            get
            {
                if (_EditConfig == null)
                {
                    _EditConfig = new TextEditConfig();
                }
                return _EditConfig;
            }
            set
            {
                _EditConfig = value;
            }
        }

        private TreeConfig _TreeSetting;

        /// <summary>
        /// 树列表设置
        /// </summary>
        public TreeConfig TreeSetting
        {
            get
            {
                if (_TreeSetting == null)
                {
                    _TreeSetting = new TreeConfig();
                }
                return _TreeSetting;
            }
            set
            {
                _TreeSetting = value;
            }
        }

        private PathConfigs _PathConfig;

        /// <summary>
        /// 文件记录储存在这里
        /// </summary>
        public PathConfigs PathConfig
        {
            get
            {
                if (_PathConfig == null) _PathConfig = new PathConfigs();

                return _PathConfig;
            }
            set
            {
                _PathConfig = value;
            }
        }

        private ClientApiOptions _ClientApiOptions;

        /// <summary>
        /// 客户端API设置
        /// </summary>
        public ClientApiOptions ClientApiOptions
        {
            get
            {
                if (_ClientApiOptions == null)
                {
                    _ClientApiOptions = new ClientApiOptions();
                }
                return _ClientApiOptions;
            }
            set
            {
                _ClientApiOptions = value;
            }
        }

        private PublicSearchServiceOptions _PublicSearchServiceOptions;

        /// <summary>
        /// 全局搜索选项
        /// </summary>
        public PublicSearchServiceOptions PublicSearchServiceOptions
        {
            get
            {
                if (_PublicSearchServiceOptions == null)
                {
                    _PublicSearchServiceOptions = new PublicSearchServiceOptions();
                }
                return _PublicSearchServiceOptions;
            }
            set
            {
                _PublicSearchServiceOptions = value;
            }
        }

        [JsonIgnore]
        public string AppName { get; set; } = "pvfUtility";

        private ThemeType? _NowThemeType;

        /// <summary>
        /// 当前主题
        /// </summary>
        public ThemeType NowThemeType
        {
            get
            {
                if (_NowThemeType == null) _NowThemeType = ThemeType.VS2019Dark;
                return _NowThemeType.Value;
            }
            set
            {
                _NowThemeType = value;
                this.DoNotify(nameof(NowThemeType));
                //更新树主题配色主题
                this.TreeSetting.ChangedNowTreeColorConfig();
                //更新文本编辑器主题配色
                this.EditConfig.ChangedPvfEdiorHighlightingColorOptions();
                this.PvfFilePreviewOptions.ChangedCurrentColorConfing();
            }
        }

        /// <summary>
        /// 读取配置项
        /// </summary>
        private static AppSetting ReadSetting()
        {
            try
            {
                if (File.Exists(SettingSavePath))
                {
                    var text = File.ReadAllText(SettingSavePath);
                    if (string.IsNullOrEmpty(text))
                    {
                        return new AppSetting();
                    }
                    text = Utools.StrHelper.TextDecrypt(text, ConfigPwd);
                    return Utools.ObjectConversion.JsonToObject<AppSetting>(text);
                }
                else
                {
                    return new AppSetting();
                }
            }
            catch (Exception ex)
            {
                if (File.Exists(SettingSavePath))
                {
                    string? dirName = Path.GetDirectoryName(SettingSavePath);
                    int i = 0;
                    string newFileName = Path.Combine(dirName, $"AppConfig({i}).bin");
                    while (File.Exists(newFileName))
                    {
                        i++;
                        newFileName = Path.Combine(dirName, $"AppConfig({i}).bin");
                    }
                    try
                    {
                        System.IO.File.Copy(SettingSavePath, newFileName, true);
                    }
                    catch (Exception)
                    {
                    }
                    string msg = $"配置文件加载时发生错误：{ex.Message}\r\n\r\n已为您将配置文件备份到：{newFileName}\r\n\r\n请发送给作者分析修复";
                    MessageBox.Show(msg, "错误", button: MessageBoxButton.OK, icon: MessageBoxImage.Error);
                }

                return new AppSetting();
            }
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <returns></returns>
        public async Task SaveSetting()
        {
            try
            {
                var g = this.EditConfig.SizeUnitLabel.SelectedItem.DefaultValues;
                //var text = Utools.ObjectConversion.ToJson(this);
                var text = Utools.StrHelper.TextEncrypt(Utools.ObjectConversion.ToJson(this), ConfigPwd);

                await File.WriteAllTextAsync(SettingSavePath, text);
            }
            catch (Exception)
            {
            }
        }

        public Ilogger GetIlogger()
        {
            return GetService<Ilogger>();
        }

        public IRes GetRes()
        {
            return GetService<IRes>();
        }

        /// <summary>
        /// Gets an instance of the service container and retrieves the requested service coponent.
        /// </summary>
        /// <typeparam name="TServiceContract"></typeparam>
        /// <returns></returns>
        public TServiceContract GetService<TServiceContract>() where TServiceContract : class
        {
            return ServiceLocator.ServiceContainer.Instance.GetService<TServiceContract>();
        }

        private bool? _MainWindowIsEnabled;

        /// <summary>
        /// 主界面是否禁用
        /// </summary>
        public bool MainWindowIsEnabled
        {
            get
            {
                if (_MainWindowIsEnabled == null)
                {
                    _MainWindowIsEnabled = true;
                }

                return _MainWindowIsEnabled.Value;
            }
            set
            {
                _MainWindowIsEnabled = value;
                this.DoNotify(nameof(MainWindowIsEnabled));
            }
        }

        private InsertListOrder _InsertIndependent_drop_ListOrder;

        /// <summary>
        /// 独立掉落插入顺序 顶部 底部
        /// </summary>
        public InsertListOrder InsertIndependent_drop_ListOrder
        {
            get { return _InsertIndependent_drop_ListOrder; }

            set { _InsertIndependent_drop_ListOrder = value; this.DoNotify(nameof(InsertIndependent_drop_ListOrder)); }
        }

        public SolidColorBrush ToColor(string htmlColor)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(htmlColor));
        }

        private ICommand _SaveCommand;

        [JsonIgnore]
        public ICommand SaveCommand
        {
            get
            {
                if (_SaveCommand == null)
                {
                    _SaveCommand = new DelegateCommand(Save);
                }
                return _SaveCommand;
            }
        }

        public string LangVersion { get; set; }

        private async void Save()
        {
            await this.SaveSetting();
        }

        public bool pvfkeysload { get; set; } = false;

        public RDAREncodeKey pvfPackKey = new RDAREncodeKey();

        public List<RDAREncodeKey> pvfPackKeyList = new List<RDAREncodeKey>();

        public List<TextEditorTypeBySelf> TextEditorTypeBySelf = new List<TextEditorTypeBySelf>();

        public Dictionary<string, string> PvfLableShowName = new Dictionary<string, string>();









    }
}