using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    public class FilePreviewData_Equ : StackableOrEquPreviewBase
    {
        public FilePreviewData_Equ(PvfGroup pvf, PvfFile file, ImageSource? imageSource = null) : base(pvf, file, imageSource)
        {
            //InitEquGroup();
        }

        public EquipmentType? EquipmentTypeEnum
        {
            get
            {
                if (this.File.GetEquipmentType(this.Pvf, out var type))
                {
                    return type;
                }
                return null;
            }
        }

        /// <summary>
        /// 防具类型
        /// </summary>
        public string? EquArmorType
        {
            get
            {
                if (this.File.GetEquipmentType(this.Pvf, out var type))
                {
                    switch (type.Value)
                    {
                        case Models.Pvf.Enums.EquipmentType.上衣:

                        case Models.Pvf.Enums.EquipmentType.下衣:

                        case Models.Pvf.Enums.EquipmentType.护肩:

                        case Models.Pvf.Enums.EquipmentType.腰带:

                        case Models.Pvf.Enums.EquipmentType.鞋:

                            if (this.File.GetEquArmorType(this.Pvf, out var equArmorType))
                            {
                                return equArmorType.ToString();
                            }
                            return null;
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// 耐久度
        /// </summary>
        public string? Durability
        {
            get
            {
                if (this.File.GetDurability(this.Pvf, out var val))
                {
                    return $"耐久度 {val}/{val}";
                }
                return null;
            }
        }

        public bool IsAvatar
        {
            get
            {
                var t = EquipmentTypeEnum;
                if (t == null) return false;

                switch (t.Value)
                {
                    case Models.Pvf.Enums.EquipmentType.光环装扮:

                    case Models.Pvf.Enums.EquipmentType.皮肤装扮:

                    case Models.Pvf.Enums.EquipmentType.腰部装扮:

                    case Models.Pvf.Enums.EquipmentType.帽子装扮:

                    case Models.Pvf.Enums.EquipmentType.上衣装扮:

                    case Models.Pvf.Enums.EquipmentType.脸部装扮:

                    case Models.Pvf.Enums.EquipmentType.头部装扮:

                    case Models.Pvf.Enums.EquipmentType.胸部装扮:

                    case Models.Pvf.Enums.EquipmentType.下装装扮:

                    case Models.Pvf.Enums.EquipmentType.鞋装扮:
                        return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 物品具体类型
        /// </summary>
        public string? ItemGroupNameStr
        {
            get
            {
                if (this.File.GetItemGroupName(this.Pvf, out var type))
                {
                    return type?.ToString();
                }
                return null;
            }
        }

        #region 套装信息

        /// <summary>
        /// 初始化套装文件
        /// </summary>
        public override void InitEquGroup()
        {
            //判断是不是异界类型的套装部件
            int piece_set_abilityId = this.Pvf.Strtable.GetStringTableId("[piece set ability]");
            if (piece_set_abilityId != -1 && this.File.FindSectionIndex(piece_set_abilityId, out var _))
            {
                this.EquGroupType = EquGroupType.GroupPart;
                if (this.File.GetSectionIntArray(this.Pvf, "[set item]", out var codeItemsEx))
                {
                    this.EquGroupType = EquGroupType.GroupPart2;
                    Dictionary<string, EquipmentPartSet> dic = new Dictionary<string, EquipmentPartSet>();
                    int key = 0;
                    foreach (var itemCode in codeItemsEx)
                    {
                        var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("equipment", itemCode);
                        if (string.IsNullOrEmpty(filePath) || !Pvf.FileList.TryGetValue(filePath, out var file))
                        {
                            this.EquPartsetFile = new EquPartsetFile(null, this.Pvf, null)
                            {
                                Name = $"装备代码：{itemCode}对应文件不存在"
                            };
                        }
                        else
                        {
                            key++;
                            var part = new EquipmentPartSet()
                            {
                                ParFile = this.File,
                                Name = this.Pvf.GetItemName(file)
                            };

                            part.ReferencesFiles.Add(new EquipmentPartSet.ReferencesRowViewModel(file));
                            dic.Add(key.ToString(), part);
                        }
                    }
                    if (dic.Count == 0)
                    {
                        this.EquPartsetFile = new EquPartsetFile(null, this.Pvf, null)
                        {
                            Name = $"装备代码：{string.Join(",", codeItemsEx)}对应文件不存在"
                        };
                    }
                    else
                    {
                        this.EquPartsetFile = new EquPartsetFile(this.File, this.Pvf, dic);
                    }
                }
                else
                {
                    if (this.Pvf.EquipmentPartSetTable.PathItems.TryGetValue(this.File.FileName, out var equParSetInfoList))
                    {
                        this.EquPartsetFile = new EquPartsetFile(this.File, this.Pvf, equParSetInfoList);
                    }
                }

                return;
            }
            else
            {
                //判断是不是异界类型的套装文件
                if (this.File.GetSectionIntValue("[part set index]", this.Pvf, out var partIndex))
                {
                    this.EquGroupType = EquGroupType.Link;
                    if (this.Pvf.EquipmentPartSetTable.Items.TryGetValue(partIndex, out var equParSetInfoList))
                    {
                        this.EquPartsetFile = new EquPartsetFile(equParSetInfoList.FirstOrDefault().Value?.ParFile, this.Pvf, equParSetInfoList);
                    }
                    else
                    {
                        EquPartsetFile = new EquPartsetFile(null, this.Pvf, null)
                        {
                            Name = $"套装索引：{partIndex} 未注册到：etc/equipmentpartset.etc"
                        };
                    }
                    return;
                }
            }

            if (this.File.GetSectionIntArray(this.Pvf, "[set item]", out var codeItems))
            {
                this.EquGroupType = EquGroupType.Root;

                if (codeItems.Count > 0)
                {
                    this.GroupItemCodeList = codeItems;
                    if (File.ItemCode != null)
                    {
                        GroupRootItemCode = File.ItemCode.Value;
                        this.GroupRootItemFile = this.File;
                    }
                }
                else
                {
                    this.EquGroupName = "套装主文件未设定 ：[set item]";
                }
            }
            else if (this.File.GetSectionIntValue("[set item master]", this.Pvf, out var rootItemCode))
            {
                GroupRootItemCode = rootItemCode;
                this.EquGroupType = EquGroupType.Children;
                //从主文件获取 所有套装代码
            }
            if (this.EquGroupType != EquGroupType.None)
            {
                if (GroupRootItemCode == -1)
                {
                    //可能是异界或时装类型的套装
                }
                if (this.GroupRootItemFile == null)
                {
                    var path = this.Pvf.ListFileTable.ItemCodeConvertFilePath("equipment", GroupRootItemCode);
                    if (string.IsNullOrEmpty(path))
                    {
                        //this.EquGroupType = EquGroupType.Error;
                        this.EquGroupName = "套装主代码文件不存在：" + this.GroupRootItemCode;
                    }
                    else
                    {
                        this.GroupRootItemFile = this.Pvf.GetFile(path);
                    }
                }

                if (GroupRootItemFile == null)
                {
                    this.EquGroupName = "套装主代码文件不存在：" + this.GroupRootItemCode;
                }
                else
                {
                    if (this.GroupRootItemFile.GetNameText(this.Pvf, "[set name]", out var name))
                    {
                        if (!string.IsNullOrEmpty(name))
                        {
                            this.EquGroupName = name;
                        }
                        else
                        {
                            EquGroupName = "未设定 套装名称";
                        }
                    }
                    else
                    {
                        EquGroupName = "未设定 套装名称";
                    }
                }
                GetGroupItemCodeList();

                if (this.GroupRootItemFile != null)
                {
                    if (this.GroupRootItemFile.GetNameText(this.Pvf, "[fullset basic explain]", out var name))
                    {
                        this.FullsetBasicExplain = name?.Replace("\\n", "\r\n");
                    }
                }
            }
        }

        /// <summary>
        /// 获取主文件代码集合
        /// </summary>
        private void GetGroupItemCodeList()
        {
            if (GroupRootItemFile == null)
            {
                return;
            }
            if (this.EquGroupType == EquGroupType.Children)
            {
                //从主文件拿到代码集合
                if (!GroupRootItemFile.GetSectionIntArray(this.Pvf, "[set item]", out var codeItems) || codeItems.Count == 0)
                {
                    EquGroupName = "套装主文件未设定 [set item]";
                    return;
                }
                this.GroupItemCodeList = codeItems;
            }
            if (GroupItemCodeList == null || GroupItemCodeList.Count == 0)
            {
                return;
            }
            this.EquGroupItemInfos = new List<EquGroupItemAttributes>();
            EquGroupItemInfos.Add(new EquGroupItemAttributes(this.GroupRootItemFile, true, this.Pvf, this.GroupRootItemCode));
            for (int i = 1; i < GroupItemCodeList.Count; i++)
            {
                var file = Pvf.GetFile(Pvf.ListFileTable.ItemCodeConvertFilePath("equipment", GroupItemCodeList[i]));
                EquGroupItemInfos.Add(new EquGroupItemAttributes(file, false, this.Pvf, GroupItemCodeList[i]));
            }
        }

        /// <summary>
        /// 如果是是装 则要设置这个效果 尚未实现 [avatar select ability]
        /// </summary>
        public string? avatar_select_ability
        {
            get
            {
                StringBuilder bui = new();
                if (this.Pvf.Getavatar_select_abilityItems(this.File, out var items))
                {
                    foreach (var item in items)
                    {
                        bui.AppendLine(item.Text);
                    }
                }
                return bui.Length > 0 ? bui.ToString() : null;
            }
        }

        /// <summary>
        /// 套装主文件包含的所有套装ID [set item]
        /// </summary>

        public List<int> GroupItemCodeList
        {
            get; set;
        }

        public EquGroupType EquGroupType
        {
            get { return GetProperty(() => EquGroupType); }
            set { SetProperty(() => EquGroupType, value); }
        }

        /// <summary>
        /// 套装主文件 PVF文件
        /// </summary>
        private PvfFile GroupRootItemFile { get; set; }

        /// <summary>
        /// 套装文件 主ID
        /// </summary>
        private int GroupRootItemCode
        {
            get; set;
        }

        public string EquGroupName
        {
            get; set;
        }

        public List<EquGroupItemAttributes> EquGroupItemInfos { get; set; }

        /// <summary>
        /// 白色属性
        /// </summary>
        public string? EquWhiteAttributes
        {
            get
            {
                return PvfFilePreviewHelper.GetEquWhiteAttributes(this.ScriptFileParser, ScriptFileParser.Sections, this.Pvf);
            }
        }

        public string? EquBlueAttributes
        {
            get
            {
                return PvfFilePreviewHelper.EquBlueAttributes(this.ScriptFileParser, ScriptFileParser.Sections, this.Pvf);
            }
        }

        public string? EquGrouphiteAttributes
        {
            get
            {
                if (this.EquGroupType == EquGroupType.Root || this.EquGroupType == EquGroupType.Children)
                {
                    var parser = this.ScriptFileParser;
                    if (EquGroupType == EquGroupType.Children)
                    {
                        if (this.GroupRootItemFile == null)
                        {
                            return $"找不到套装主文件：{this.GroupRootItemCode}";
                        }
                        parser = new PvfParsingNew.ScriptFileParserNew(this.GroupRootItemFile, this.Pvf);
                        parser.PraseStructureMain();
                    }

                    if (parser != null && parser.Sections != null && parser.Sections.Any())
                    {
                        var section = parser.Sections.Where(it => it.GetSectionName() == "[set ability]").FirstOrDefault();
                        if (section != null)
                        {
                            return PvfFilePreviewHelper.GetEquWhiteAttributes(parser, section.Children, this.Pvf);
                        }
                    }
                }
                return null;
            }
        }

        public string? EquGroupBlueAttributes
        {
            get
            {
                if (this.EquGroupType == EquGroupType.Root || this.EquGroupType == EquGroupType.Children)
                {
                    var parser = this.ScriptFileParser;
                    if (EquGroupType == EquGroupType.Children)
                    {
                        if (this.GroupRootItemFile == null)
                        {
                            return $"找不到套装主文件：{this.GroupRootItemCode}";
                        }
                        parser = new PvfParsingNew.ScriptFileParserNew(this.GroupRootItemFile, this.Pvf);
                        parser.PraseStructureMain();
                    }
                    if (parser != null && parser.Sections != null && parser.Sections.Any())
                    {
                        var section = parser.Sections.Where(it => it.GetSectionName() == "[set ability]").FirstOrDefault();
                        if (section != null)
                        {
                            return PvfFilePreviewHelper.EquBlueAttributes(parser, section.Children, this.Pvf);
                        }
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// 普通套装的 属性文字
        /// </summary>
        public string? EquGroupAttributesText
        {
            get
            {
                StringBuilder bui = new StringBuilder();
                var white = EquGrouphiteAttributes;
                if (!string.IsNullOrEmpty(white))
                {
                    bui.Append(white);
                }
                var blue = EquGroupBlueAttributes;
                if (!string.IsNullOrEmpty(blue))
                {
                    bui.Append(blue);
                }
                return bui.Length > 0 ? bui.ToString() : null;
            }
        }

        #region Command

        [Command]
        public async void OnOpenEquGroupFile(EquGroupItemAttributes? equGroupItemInfo)
        {
            var source = equGroupItemInfo == null ? EquGroupItemInfos : new List<EquGroupItemAttributes>() { equGroupItemInfo };
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            var logger = AppSetting.Instance.GetIlogger();
            if (source == null)
            {
                return;
            }
            if (isCtrl)
            {
                if (equGroupItemInfo != null)
                {
                    //添加单个到查找视图 不新建结果集
                    await logger.AddFileListToCurrentSearchPanel(source.Where(it => it.File != null).Select(it => it.File.FileName));
                }
                else
                {
                    //添加当前套装所有文件到查找视图 用套装名称新建一个结果集
                    logger.AddFileListToNewSearchPanel(source.Where(it => it.File != null).Select(it => it.File.FileName), this.EquGroupName);
                }
                return;
            }
            //跳转指定
            if (equGroupItemInfo != null)
            {
                if (equGroupItemInfo.File != null)
                {
                    logger.OpenPvfFileDocument(equGroupItemInfo.File.FileName);
                }
                else
                {
                    logger.Error("套装文件不存在无法打开 ： " + equGroupItemInfo.ItemCode);
                }
            }
            else
            {
                string rootPath = null;
                foreach (var item in source)
                {
                    if (item.File != null)
                    {
                        if (item.ItemCode == this.GroupRootItemCode)
                        {
                            rootPath = item.File.FileName;
                        }
                        else
                        {
                            logger.OpenPvfFileDocument(item.File.FileName);
                        }
                    }
                    else
                    {
                        logger.Error("套装文件不存在无法打开 ： " + item.ItemCode);
                    }
                }

                if (rootPath != null)
                {
                    //logger.
                    logger.SetDocumentFocused(rootPath);
                }
            }
        }

        #endregion Command

        /// <summary>
        /// 套装描述信息
        /// </summary>
        public string? FullsetBasicExplain { get; set; }

        #endregion 套装信息

        public EquPartsetFile EquPartsetFile { get; set; }
    }

    /// <summary>
    /// 套装文件数据
    /// </summary>
    public class EquGroupItemAttributes
    {
        public EquGroupItemAttributes(PvfFile file, bool isRoot, PvfPack pvf, int itemCode)
        {
            this.ItemCode = itemCode;
            this.File = file;
            this.IsRoot = isRoot;
            if (file == null)
            {
                Name = "源文件不存在";
            }
            else
            {
                Name = pvf.GetItemName(file);
                if (string.IsNullOrEmpty(Name))
                {
                    Name = "未设定 [name]";
                }
            }
        }

        public int ItemCode { get; set; }

        /// <summary>
        /// 是主文件
        /// </summary>
        public bool IsRoot { get; set; }

        public string Name { get; set; }

        public PvfFile File { get; set; }
    }
}