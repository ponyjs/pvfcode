using Newtonsoft.Json;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.Models.Enums;
using PvfCode.Models.Options;
using PvfCode.Models.Pvf.Enums;

namespace PvfCode
{
    [JsonObject(MemberSerialization.OptOut)]
    public class PvfOptions : ModelBase
    {
        public PvfOptions()
        {
            AutoConvertStringLink = true;
        }

        private HashSet<string> _AvatarParts;

        /// <summary>
        /// 时装类型
        /// </summary>
        [JsonIgnore]
        public HashSet<string> AvatarParts
        {
            get
            {
                if (_AvatarParts == null)
                {
                    _AvatarParts = new HashSet<string> {
                        "[aurora avatar]",//光环
                        "[waist avatar]",//腰部
                        "[hat avatar]",//帽子
                        "[coat avatar]",//上衣
                        "[face avatar]",//脸部
                        "[hair avatar]",//头发
                        "[breast avatar]",//胸部
                        "[pants avatar]",//裤子
                        "[shoes avatar]",//鞋子
                        "[skin avatar]",//皮肤
                    };
                }

                return _AvatarParts;
            }
        }

        private PvfReleaseLog _ReleaseLog;

        /// <summary>
        /// PVF发布日志
        /// </summary>
        public PvfReleaseLog ReleaseLog
        {
            get
            {
                if (_ReleaseLog == null)
                {
                    _ReleaseLog = new PvfReleaseLog();
                }
                return _ReleaseLog;
            }
            set
            {
                _ReleaseLog = value;
            }
        }

        private HashSet<string> _LstFileUseScriptFile;

        /// <summary>
        /// 是脚本文件的 lst文件 这些文件 使用Script文件高亮 也要支持代码提示
        /// </summary>
        public HashSet<string> LstFileUseScriptFile
        {
            get
            {
                if (_LstFileUseScriptFile == null)
                {
                    _LstFileUseScriptFile = new HashSet<string>()
                    {
                        "n_quest/dailyrandomquest.lst",
                        "n_quest/epicquest.lst",
                        "n_quest/trainingquest.lst"
                    };
                }
                return _LstFileUseScriptFile;
            }
        }

        private HashSet<string> _AniHeaderHas;

        private bool _SavePvfPackTrimmableStringBinFile;

        /// <summary>
        /// 封裝PVF时裁剪 StringTable.Bin文件
        /// </summary>
        public bool SavePvfPackTrimmableStringBinFile
        {
            get { return _SavePvfPackTrimmableStringBinFile; }
            set { _SavePvfPackTrimmableStringBinFile = value; this.DoNotify(nameof(SavePvfPackTrimmableStringBinFile)); }
        }

        private bool _SavePvfPackTrimmableStringViewFile;

        /// <summary>
        /// 封裝PVF时裁剪 str.kor 文件
        /// </summary>
        public bool SavePvfPackTrimmableStringViewFile
        {
            get { return _SavePvfPackTrimmableStringViewFile; }
            set { _SavePvfPackTrimmableStringViewFile = value; this.DoNotify(nameof(SavePvfPackTrimmableStringViewFile)); }
        }

        private bool _NotPromptSavePvfPackOptionsDialog;

        /// <summary>
        /// 不再提示保存PVF封裝选项
        /// </summary>
        public bool NotPromptSavePvfPackOptionsDialog
        {
            get { return _NotPromptSavePvfPackOptionsDialog; }
            set { _NotPromptSavePvfPackOptionsDialog = value; this.DoNotify(nameof(NotPromptSavePvfPackOptionsDialog)); }
        }

        /// <summary>
        /// Ani[FRAME001]前的节点名
        /// </summary>
        [JsonIgnore]
        public HashSet<string> AniSectionNames
        {
            get
            {
                if (_AniHeaderHas == null)
                {
                    _AniHeaderHas = new HashSet<string>();
                    _AniHeaderHas.Add("[SHADOW]");
                    _AniHeaderHas.Add("[FRAME MAX]");
                    _AniHeaderHas.Add("[LOOP]");
                    _AniHeaderHas.Add("[COORD]");
                    _AniHeaderHas.Add("[SPECTRUM]");
                    _AniHeaderHas.Add("[SPECTRUM TERM]");
                    _AniHeaderHas.Add("[SPECTRUM LIFE TIME]");
                    _AniHeaderHas.Add("[SPECTRUM COLOR]");
                    _AniHeaderHas.Add("[SPECTRUM EFFECT]");
                    _AniHeaderHas.Add("[OPERATION]");

                    _AniHeaderHas.Add("[IMAGE]");
                    _AniHeaderHas.Add("[IMAGE POS]");
                    _AniHeaderHas.Add("[INTERPOLATION]");
                    _AniHeaderHas.Add("[GRAPHIC EFFECT]");
                    _AniHeaderHas.Add("[DELAY]");
                    _AniHeaderHas.Add("[IMAGE ROTATE]");
                    _AniHeaderHas.Add("[ATTACK BOX]");
                    _AniHeaderHas.Add("[IMAGE RATE]");
                    _AniHeaderHas.Add("[RGBA]");
                    _AniHeaderHas.Add("[SET FLAG]");
                    _AniHeaderHas.Add("[SHADOW]");
                    _AniHeaderHas.Add("[DAMAGE TYPE]");
                    _AniHeaderHas.Add("[DAMAGE BOX]");
                    _AniHeaderHas.Add("[LOOP START]");
                    _AniHeaderHas.Add("[LOOP END]");
                    _AniHeaderHas.Add("[PLAY SOUND]");
                    _AniHeaderHas.Add("[FLIP TYPE]");
                    _AniHeaderHas.Add("[CLIP]");
                    _AniHeaderHas.Add("[PRELOAD]");
                }
                return _AniHeaderHas;
            }
        }

        private HashSet<string> _AniFRAMEHas;

        /// <summary>
        /// ANI [FRAME001]下的标签
        /// </summary>
        [JsonIgnore]
        public HashSet<string> AniFRAMEHas
        {
            get
            {
                if (_AniFRAMEHas == null)
                {
                    _AniHeaderHas = new HashSet<string>();
                    _AniHeaderHas.Add("[IMAGE]");
                    _AniHeaderHas.Add("[IMAGE POS]");
                    _AniHeaderHas.Add("[INTERPOLATION]");
                    _AniHeaderHas.Add("[GRAPHIC EFFECT]");
                    _AniHeaderHas.Add("[DELAY]");
                    _AniHeaderHas.Add("[IMAGE ROTATE]");
                    _AniHeaderHas.Add("[ATTACK BOX]");
                    _AniHeaderHas.Add("[IMAGE RATE]");
                    _AniHeaderHas.Add("[RGBA]");
                    _AniHeaderHas.Add("[SET FLAG]");
                    _AniHeaderHas.Add("[SHADOW]");
                    _AniHeaderHas.Add("[DAMAGE TYPE]");
                    _AniHeaderHas.Add("[DAMAGE BOX]");
                    _AniHeaderHas.Add("[LOOP START]");
                    _AniHeaderHas.Add("[LOOP END]");
                    _AniHeaderHas.Add("[PLAY SOUND]");
                    _AniHeaderHas.Add("[FLIP TYPE]");
                    _AniHeaderHas.Add("[CLIP]");
                    _AniHeaderHas.Add("[PRELOAD]");
                }
                return _AniFRAMEHas;
            }
        }

        private Dictionary<string, PvfFileType> _LstExtensions;

        /// <summary>
        /// lst文件扩展名集合 文件路径：扩展名
        /// </summary>
        public Dictionary<string, PvfFileType> LstExtensions
        {
            get
            {
                if (_LstExtensions != null)
                {
                    _LstExtensions.Clear();
                }
                if (_LstExtensions == null)
                {
                    _LstExtensions = new Dictionary<string, PvfFileType>();
                }
                if (_LstExtensions.Count == 0) { 
                    if (_DefaultVersionType == PvfVersionType.V110_NOW)
                    {
                        _LstExtensions.Add("list/town.lst", PvfFileType.twn);
                        _LstExtensions.Add("list/aura.lst", PvfFileType.ora);
                        _LstExtensions.Add("list/region.lst", PvfFileType.rgn);
                        _LstExtensions.Add("stagemap/stagemap.lst", PvfFileType.stm);
                        _LstExtensions.Add("list/worldmap.lst", PvfFileType.wdm);
                        _LstExtensions.Add("list/appendage.lst", PvfFileType.apd);
                        _LstExtensions.Add("list/character.lst", PvfFileType.chr);
                        _LstExtensions.Add("list/equipment.lst", PvfFileType.equ);
                        _LstExtensions.Add("list/pet.lst", PvfFileType.pet);
                        _LstExtensions.Add("list/stackable.lst", PvfFileType.stk);
                        _LstExtensions.Add("list/aicharacter.lst", PvfFileType.aic);
                        _LstExtensions.Add("list/dungeon.lst", PvfFileType.dgn);
                        _LstExtensions.Add("list/chatemoticon.lst", PvfFileType.emo);
                        _LstExtensions.Add("list/monster.lst", PvfFileType.mob);
                        _LstExtensions.Add("list/creature.lst", PvfFileType.cre);
                        //_LstExtensions.Add("cashshop/cashshop.lst", PvfFileType.shp);
                        _LstExtensions.Add("list/map.lst", PvfFileType.map);
                        _LstExtensions.Add("list/npc.lst", PvfFileType.npc);
                        _LstExtensions.Add("list/itemshop.lst", PvfFileType.shp);
                        _LstExtensions.Add("list/passiveobject.lst", PvfFileType.obj);
                        _LstExtensions.Add("list/quest.lst", PvfFileType.qst);
                        _LstExtensions.Add("list/mission.lst", PvfFileType.msn);
                    }
                    else {
                        _LstExtensions.Add("town/town.lst", PvfFileType.twn);
                        _LstExtensions.Add("aura/aura.lst", PvfFileType.ora);
                        _LstExtensions.Add("region/region.lst", PvfFileType.rgn);
                        _LstExtensions.Add("stagemap/stagemap.lst", PvfFileType.stm);
                        _LstExtensions.Add("worldmap/worldmap.lst", PvfFileType.wdm);
                        _LstExtensions.Add("appendage/appendage.lst", PvfFileType.apd);
                        _LstExtensions.Add("character/character.lst", PvfFileType.chr);
                        _LstExtensions.Add("equipment/equipment.lst", PvfFileType.equ);
                        _LstExtensions.Add("pet/pet.lst", PvfFileType.pet);
                        _LstExtensions.Add("stackable/stackable.lst", PvfFileType.stk);
                        _LstExtensions.Add("aicharacter/aicharacter.lst", PvfFileType.aic);
                        _LstExtensions.Add("dungeon/dungeon.lst", PvfFileType.dgn);
                        _LstExtensions.Add("chatemoticon/chatemoticon.lst", PvfFileType.emo);
                        _LstExtensions.Add("monster/monster.lst", PvfFileType.mob);
                        _LstExtensions.Add("creature/creature.lst", PvfFileType.cre);
                        _LstExtensions.Add("cashshop/cashshop.lst", PvfFileType.shp);
                        _LstExtensions.Add("map/map.lst", PvfFileType.map);
                        _LstExtensions.Add("npc/npc.lst", PvfFileType.npc);
                        _LstExtensions.Add("itemshop/itemshop.lst", PvfFileType.shp);
                        _LstExtensions.Add("passiveobject/passiveobject.lst", PvfFileType.obj);
                        _LstExtensions.Add("n_quest/quest.lst", PvfFileType.qst);
                        _LstExtensions.Add("pvp_mission/mission.lst", PvfFileType.msn);
                    }
                        
                    _LstExtensions.Add("etc/independentdrop.lst", PvfFileType.etc);
                    _LstExtensions.Add("skill/swordmanskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/fighterskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/gunnerskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/mageskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/priestskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/atgunnerskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/thiefskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/atfighterskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/atmageskill.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/demonicswordman.lst", PvfFileType.skl);
                    _LstExtensions.Add("skill/creatormage.lst", PvfFileType.skl);
                }
                return _LstExtensions;
            }
        }

        private AutoTheBackupPvfOptions _AutoTheBackupPvfConfig;

        /// <summary>
        /// 自动备份PVF配置
        /// </summary>
        public AutoTheBackupPvfOptions AutoTheBackupPvfConfig
        {
            get
            {
                if (_AutoTheBackupPvfConfig == null)
                {
                    _AutoTheBackupPvfConfig = new AutoTheBackupPvfOptions();
                }
                return _AutoTheBackupPvfConfig;
            }
            set
            {
                _AutoTheBackupPvfConfig = value;
            }
        }
        private string? _DefaultStringLstFileName;
        public string StringLstFileName {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V110_NOW)
                {
                    return "list/n_string.lst";
                }
                else
                {
                    return "n_string.lst";
                }
            }
        }

        private EncodingType? _DefaultEncoding;

        /// <summary>
        /// PVF默认编码
        /// </summary>
        public EncodingType DefaultEncoding
        {
            get
            {
                if (_DefaultEncoding == null)
                {
                    _DefaultEncoding = EncodingType.TW;
                }
                return _DefaultEncoding.Value;
            }
            set
            {
                _DefaultEncoding = value;
            }
        }
        public EncodingType GetEncoding(PvfFile File)
        {
            if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85)
            {
                if (File.FileEntity.Type != 1)
                {
                    return EncodingType.Unicode;
                }
                else
                {
                    return AppSetting.Instance.PvfConfig.DefaultEncoding;
                }
            }

            return AppSetting.Instance.PvfConfig.DefaultEncoding;
        }
        private PvfVersionType? _DefaultVersionType;
        private int? _DefaultcodeOffset;
        public int DefaultcodeOffset
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 2;
                }
                else { 
                    return 0;
                }
                
            }
        }
        public int G_ScriptTypeInt//2 0
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 2;
                }
                else
                {
                    return 0;
                }
            }
        }
        public int G_ScriptTypeIntEx//3 1
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 3;
                }
                else
                {
                    return 1;
                }
            }
        }
        public int G_ScriptTypeFloat//4 2
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 4;
                }
                else
                {
                    return 2;
                }
            }
        }
        public int G_ScriptTypeSection//5 3
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 5;
                }
                else
                {
                    return 3;
                }
            }
        }
        public int G_ScriptTypeCommand//6 5
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 6;
                }
                else
                {
                    return 5;
                }
            }
        }
        public int G_ScriptTypeString//7 6
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 7;
                }
                else
                {
                    return 6;
                }
            }
        }
        public int G_ScriptTypeCommandSeparator//8 7
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 8;
                }
                else
                {
                    return 7;
                }
            }
        }
        public int G_ScriptTypeStringLinkIndex//9 8
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                if (_DefaultVersionType == PvfVersionType.V70_85)
                {
                    return 9;
                }
                else
                {
                    return 8;
                }
            }
        }
        public PvfVersionType DefaultVersionType
        {
            get
            {
                if (_DefaultVersionType == null)
                {
                    _DefaultVersionType = PvfVersionType.V70_85;
                }
                return _DefaultVersionType.Value;
            }
            set
            {
                _DefaultVersionType = value;
            }
        }
        /// <summary>
        /// 根据编码转换pvf字符串
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string StrTableAndStrViewConvertStrContent(string str)
        {
            switch (this.DefaultEncoding)
            {
                case EncodingType.TW:
                    return Utools.ChineseHelper.ToTraditional(str);

                case EncodingType.CN:
                    if (AppSetting.Instance.PvfConfig.FileTextTraditionalConvertSimplified)
                    {

                    return Utools.ChineseHelper.ToSimplified(str);
                    }
                    return str;
                default:
                    return str;
            }
        }

        /// <summary>
        /// 在TW编码下自动转换TW为简体
        /// </summary>
        /// <returns></returns>
        public string FileTextTraditionalConvertSimplifiedAutoMethods(string str)
        {
            return this.DefaultEncoding == EncodingType.TW && FileTextTraditionalConvertSimplified ? Utools.ChineseHelper.ToSimplified(str) : str;
        }

        private bool? _FileTextTraditionalConvertSimplified;

        /// <summary>
        /// PVF文本在TW编码下转换为简体中文
        /// </summary>
        public bool FileTextTraditionalConvertSimplified
        {
            get
            {
                if (_FileTextTraditionalConvertSimplified == null) _FileTextTraditionalConvertSimplified = true;

                return _FileTextTraditionalConvertSimplified.Value;
            }
            set
            {
                _FileTextTraditionalConvertSimplified = value; this.DoNotify(nameof(FileTextTraditionalConvertSimplified));
            }
        }

        private List<EncodingType> _PvfEncodingList;

        /// <summary>
        /// PVF编码集合
        /// </summary>
        [JsonIgnore]
        public List<EncodingType> PvfEncodingList
        {
            get
            {
                if (_PvfEncodingList == null)
                {
                    _PvfEncodingList = new List<EncodingType>();
                    foreach (var item in Utools.EnumberHelper.EnumToList<EncodingType>())
                    {
                        _PvfEncodingList.Add((EncodingType)item.EnumValue);
                    }
                }
                return _PvfEncodingList;
            }
        }

        /// <summary>
        /// 使用兼容反编译器
        /// </summary>
        [JsonIgnore]
        public bool UseCompatibleDecompiler { get; set; } = false;

        /// <summary>
        /// 自动转换链接字符串
        /// </summary>
        public bool AutoConvertStringLink { get; set; }

        private string? _SkipContentPreloadExtensionsText;

        /// <summary>
        /// 新版PVF初始化时跳过内容预加载的后缀名，使用逗号/空格/换行分隔，例如：.ani,.ogg
        /// </summary>
        public string SkipContentPreloadExtensionsText
        {
            get
            {
                if (_SkipContentPreloadExtensionsText == null)
                {
                    _SkipContentPreloadExtensionsText = "";
                }
                return _SkipContentPreloadExtensionsText;
            }
            set
            {
                _SkipContentPreloadExtensionsText = value;
                _SkipContentPreloadExtensions = null;
                this.DoNotify(nameof(SkipContentPreloadExtensionsText));
            }
        }

        private HashSet<string>? _SkipContentPreloadExtensions;

        [JsonIgnore]
        public HashSet<string> SkipContentPreloadExtensions
        {
            get
            {
                if (_SkipContentPreloadExtensions == null)
                {
                    _SkipContentPreloadExtensions = ParseSkipContentPreloadExtensions(SkipContentPreloadExtensionsText);
                }
                return _SkipContentPreloadExtensions;
            }
        }

        public bool ShouldSkipContentPreload(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }

            string extension = System.IO.Path.GetExtension(filePath);
            if (string.IsNullOrWhiteSpace(extension))
            {
                return false;
            }

            return SkipContentPreloadExtensions.Contains(extension.ToLowerInvariant());
        }

        private static HashSet<string> ParseSkipContentPreloadExtensions(string? text)
        {
            HashSet<string> result = new(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(text))
            {
                return result;
            }

            string[] separators = new[] { ",", "，", ";", "；", "|", "\r\n", "\r", "\n", "\t", " " };
            foreach (var item in text.Split(separators, StringSplitOptions.RemoveEmptyEntries))
            {
                string value = item.Trim();
                if (string.IsNullOrWhiteSpace(value))
                {
                    continue;
                }

                if (!value.StartsWith('.'))
                {
                    value = "." + value;
                }

                result.Add(value.ToLowerInvariant());
            }

            return result;
        }

        private bool? _EditorConvertTraditionalChinese;

        /// <summary>
        /// 编辑器 自动简体转繁体
        /// </summary>
        public bool EditorConvertTraditionalChinese
        {
            get
            {
                if (_EditorConvertTraditionalChinese == null)
                {
                    _EditorConvertTraditionalChinese = true;
                }
                return _EditorConvertTraditionalChinese.Value;
            }
            set
            {
                _EditorConvertTraditionalChinese = value;
                this.DoNotify(nameof(EditorConvertTraditionalChinese));
            }
        }

        private Dictionary<string, PvfFileType> _PvfFileTypeDic;

        [JsonIgnore]
        public Dictionary<string, PvfFileType> PvfFileTypeDic
        {
            get
            {
                if (_PvfFileTypeDic == null)
                {
                    _PvfFileTypeDic = new();
                    foreach (var item in Utools.EnumberHelper.EnumToList<PvfFileType>())
                    {
                        _PvfFileTypeDic.Add($".{item.EnumName.ToLower()}", (PvfFileType)item.EnumValue);
                    }
                }
                return _PvfFileTypeDic;
            }
        }

        public PvfFileType GetPvfFileType(string ex)
        {
            //PvfFileType type = PvfFileType.未知;
            if (AppSetting.Instance.PvfConfig.PvfFileTypeDic.TryGetValue(ex, out PvfFileType type))
            {
                return type;
            }
            return PvfFileType.未知;
        }

        private Dictionary<string, TreelistCommentRes> _TreelistCommentDic;

        /// <summary>
        /// 树列表 本地注释
        /// </summary>
        public Dictionary<string, TreelistCommentRes> TreelistCommentDic
        {
            get
            {
                if (_TreelistCommentDic == null)
                {
                    _TreelistCommentDic = new Dictionary<string, TreelistCommentRes>();
                }
                return _TreelistCommentDic;
            }
            set
            {
                _TreelistCommentDic = value;
            }
        }

        private HashSet<PvfFileType> _FileTypeHasSet;

        [JsonIgnore]
        public HashSet<PvfFileType> FileTypeHasSet
        {
            get
            {
                if (_FileTypeHasSet == null)
                {
                    _FileTypeHasSet = new HashSet<PvfFileType>();
                    foreach (var item in Utools.EnumberHelper.EnumToList<PvfFileType>())
                    {
                        if (item.EnumName != "未知")
                        {
                            _FileTypeHasSet.Add((PvfFileType)item.EnumValue);
                        }
                    }
                }
                return _FileTypeHasSet;
            }
        }

        private HashSet<string> _FileTypes;

        /// <summary>
        /// 文件类型集合 .ani .equ .stk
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

        private Services.ExtractFilesModel.ExtractConfig _ExtractConfig;

        /// <summary>
        /// 提取配置
        /// </summary>
        public Services.ExtractFilesModel.ExtractConfig ExtractConfig
        {
            get
            {
                if (_ExtractConfig == null)
                {
                    _ExtractConfig = new Services.ExtractFilesModel.ExtractConfig();
                }
                return _ExtractConfig;
            }
            set
            {
                _ExtractConfig = value;
            }
        }

        private Models.Pvf.ImportModels.ImportConfig _ImportConfig;

        public Models.Pvf.ImportModels.ImportConfig ImportConfig
        {
            get
            {
                if (_ImportConfig == null)
                {
                    _ImportConfig = new Models.Pvf.ImportModels.ImportConfig();
                }
                return _ImportConfig;
            }
            set
            {
                _ImportConfig = value;
            }
        }

        //private List<PvfCommentDto> _PvfComments;

        ///// <summary>
        ///// 本地注释列表 已弃用 使用本地数据库储存
        ///// </summary>
        //public List<PvfCommentDto> PvfComments
        //{
        //    get
        //    {
        //        if (_PvfComments == null)
        //        {
        //            _PvfComments = new List<PvfCommentDto>();
        //        }
        //        return _PvfComments;
        //    }
        //    set { _PvfComments = value; }
        //}

        private PvfCommentPriority? _PvfCommentPriority;

        /// <summary>
        /// PVF翻译优先级
        /// </summary>
        public PvfCommentPriority PvfCommentPriority
        {
            get
            {
                if (_PvfCommentPriority == null)
                {
                    _PvfCommentPriority = PvfCommentPriority.云端;
                }
                return _PvfCommentPriority.Value;
            }
            set
            {
                _PvfCommentPriority = value; this.DoNotify(nameof(PvfCommentPriority));
            }
        }

        /// <summary>
        /// PVF翻译优先级 集合
        /// </summary>
        [JsonIgnore]
        public List<PvfCommentPriority> PvfCommentPriorityList
        {
            get
            {
                return new List<PvfCommentPriority>() { PvfCommentPriority.云端, PvfCommentPriority.本地 };
            }
        }

        private bool _SavePvfLoadingDisableMainWindow;

        /// <summary>
        /// 保存PVF时 禁用主界面
        /// </summary>

        public bool SavePvfLoadingDisableMainWindow
        {
            get { return _SavePvfLoadingDisableMainWindow; }
            set { _SavePvfLoadingDisableMainWindow = value; this.DoNotify(nameof(SavePvfLoadingDisableMainWindow)); }
        }

        private bool? _PvfSaveWhenTheErrorBackUp;

        /// <summary>
        /// 保存PVF时若发生故障则自动备份一个新的PVF
        /// </summary>
        public bool PvfSaveWhenTheErrorBackUp
        {
            get
            {
                if (_PvfSaveWhenTheErrorBackUp == null)
                {
                    _PvfSaveWhenTheErrorBackUp = true;
                }
                return _PvfSaveWhenTheErrorBackUp.Value;
            }
            set
            {
                _PvfSaveWhenTheErrorBackUp = value; this.DoNotify(nameof(PvfSaveWhenTheErrorBackUp));
            }
        }

        private bool _SavePvfPackShowDialog;

        /// <summary>
        /// 封装PVF时弹出提示框
        /// </summary>
        public bool SavePvfPackShowDialog
        {
            get
            {
                return _SavePvfPackShowDialog;
            }
            set
            {
                _SavePvfPackShowDialog = value;
                this.DoNotify(nameof(SavePvfPackShowDialog));
            }
        }
    }
}
