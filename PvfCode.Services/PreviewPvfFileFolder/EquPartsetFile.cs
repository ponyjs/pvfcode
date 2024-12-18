using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.Xpf;
using Microsoft.Extensions.Primitives;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfParsingNew;
using SqlSugar;
using SqlSugar.Extensions;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Utools;
using WinCopies.Util;
using static PvfCode.Models.Pvf.EquipmentPartSet;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    /// <summary>
    /// 异界类型 套装属性文件
    /// </summary>
    public class EquPartsetFile : ViewModelBase
    {
        private readonly PvfFile File;
        private readonly PvfGroup Pvf;

        /// <summary>
        /// 子套装信息
        /// </summary>
        public List<PieceSetAbility> Items { get; set; }

        public string? ItemsText
        {
            get
            {
                if (this.Items == null) return null;
                StringBuilder bui = new StringBuilder();
                int i = 0;
                var count = this.Items.Count;
                foreach (var item in Items)
                {
                    i++;
                    bui.AppendLine(item.Text);
                    if (i != count)
                    {
                        //bui.AppendLine("\r\n");
                    }
                }
                return bui.ToString()?.Replace("\\n", "\r\n");
            }
        }

        /// <summary>
        /// 套装装备集合
        /// </summary>
        public Dictionary<string, EquipmentPartSet> EquItems { get; set; }



        public EquPartsetFile(PvfFile file, PvfGroup pvf, Dictionary<string, EquipmentPartSet> equItems)
        {
            if (equItems != null)
            {
                foreach (var item in equItems)
                {
                    item.Value.SetReferencesFilePack(pvf);
                }
            }



            EquItems = equItems;
       
            this.RaisePropertyChanged(nameof(EquItems));
            this.File = file;
            this.Pvf = pvf;
            if (this.File != null)
            {
                this.Name = pvf.GetItemName(file);
                Init();
            }
        }

        private void Init()
        {
            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(this.File, this.Pvf);
            scriptFileParserNew.PraseStructureMain();
            if (scriptFileParserNew.Sections.Count == 0)
            {
                return;
            }

            var pieceItems = scriptFileParserNew.Sections.Where(it => it.GetSectionName() == "[piece set ability]");
            if (pieceItems != null)
            {
                Items = new List<PieceSetAbility>();
                foreach (PvfSection item in pieceItems)
                {
                    Items.Add(new PieceSetAbility(scriptFileParserNew, item.Children, this.Pvf));
                }
            }
        }

        public string Name { get; set; }

        [Command]
        public void OnOpenFile(EquipmentPartSet equipmentPartSet)
        {
            var logger = AppSetting.Instance.GetIlogger();
            if (equipmentPartSet == null || equipmentPartSet.GetFile() == null)
            {
                logger.ShowMsg("文件不存在", true);
                return;
            }
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            var paths = equipmentPartSet.GetFilePaths();
            if (paths == null) return;

            if (isCtrl)
            {
                logger.AddFileListToCurrentSearchPanel(paths);
            }
            else
            {
                if (paths.Count() > 1)
                {
                    if (logger.ShowDialog($"当前套装位置共有{paths.Count()}件装备 大于10件不建议同时用文档打开 确定要打开吗") != MessageResult.Yes)
                    {
                        return;
                    }
                }
                foreach (var item in paths)
                {
                    logger.OpenPvfFileDocument(item);
                }
            }
        }

        [Command]
        public void OnOpenPartFile()
        {
            var logger = AppSetting.Instance.GetIlogger();
            if ((Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
            {
                if (this.File == null)
                {
                    logger.ShowMsg($"套装信息文件不存在");
                }
                else
                {
                    logger.OpenPvfFileDocument(this.File.FileName);
                }
                return;
            }
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (EquItems == null || EquItems.Count() == 0)
            {
                const string equipmentpartset = "etc/equipmentpartset.etc";
                if (this.Name != null && this.Name.Contains(" 未注册到：etc/equipmentpartset.etc"))
                {
                    if (this.Pvf.FileAny(equipmentpartset))
                    {
                        logger.OpenPvfFileDocument(equipmentpartset);
                    }
                }
                return;
            }
            if (isCtrl)
            {
                List<string> paths = new List<string>();
                foreach (var item in this.EquItems)
                {
                    var arr = item.Value.GetFilePaths();

                    paths.AddRange(arr);
                }
                if (this.File == null)
                {
                    logger.Error($"套装信息文件不存在");
                }
                else
                {
                    paths.Add(this.File.FileName);
                }
                logger.AddFileListToNewSearchPanel(paths, this.Name);
                return;
            }

            foreach (var item in this.EquItems)
            {
                if (item.Value.GetFile() == null)
                {
                    logger.Error($"套装部件：{item.Value.Name} {item.Value.EquType} 不存在");
                    continue;
                }
                logger.OpenPvfFileDocument(item.Value.GetFile().FileName);
            }
            if (this.File == null)
            {
                logger.Error($"套装信息文件不存在");
            }
            else
            {
                logger.OpenPvfFileDocument(this.File.FileName);
            }
        }

        //被引用的套装散件列表鼠标双击
        [Command]
        public void ReferencesGridDoubleClick(RowClickArgs nodeClickArgs)
        {
            var item = nodeClickArgs.Item as ReferencesRowViewModel;
            if (item != null && item.File != null)
            {
                AppSetting.Instance.GetIlogger()?.OpenPvfFileDocument(item.File.FileName);
            }
        }
    }

    /// <summary>
    /// 套装子套装 信息 [piece set ability]
    /// </summary>
    public class PieceSetAbility
    {
        public PieceSetAbility(ScriptFileParserNew scriptFileParserNew, List<SectionBase> section, PvfGroup pvf)
        {
            var numberItem = section.Where(it => it is SectionBase && it.Item.Type == ScriptType.Int).FirstOrDefault();
            if (numberItem != null)
            {
                this.Number = numberItem.Item.Data;
            }
            var parameter_basic_explainItemIndex = section.IndexOf(it => it is PvfSection && it.GetSectionName() == "[parameter basic explain]");
            if (parameter_basic_explainItemIndex != -1)
            {
                var sect = section[parameter_basic_explainItemIndex].Children;
                if (sect.Count >= 2)
                {
                    var next = sect[1].Item.Type == ScriptType.StringLinkIndex ? sect[1 + 1].Item : null;
                    parameter_basic_explain = sect[1].Item.GetItemTextNotChar(pvf, next);
                }
            }
            var skillDataUpSection = section.Where(it => it is PvfSection && it.GetSectionName() == "[skill data up]").FirstOrDefault();
            if (skillDataUpSection != null)
            {
                InitSkillDataUpItems((PvfSection)skillDataUpSection, pvf);
            }

            this.EquWhiteAttributes = PvfFilePreviewHelper.GetEquWhiteAttributes(scriptFileParserNew, section, pvf);
            EquBlueAttributes = PvfFilePreviewHelper.EquBlueAttributes(scriptFileParserNew, section, pvf);
        }

        private void InitSkillDataUpItems(PvfSection section, PvfGroup pvf)
        {
            SkillDataUpItems = new();
            var count = section.HasEndSection() ? section.Children.Count - 2 : section.Children.Count - 1;

            if (count % 7 != 0) return;

            count = count / 7;
            var sections = section.Children;
            for (int i = 1; i < count; i += 7)
            {
                var list = sections.GetRange(i, 7);
                if (!CheckSkillData(list))
                {
                    //数据格式不正确！
                    continue;
                }
                SkillDataUp skillDataUp = new SkillDataUp()
                {
                    JobDefaultTypeStr = pvf.Strtable.GetStringItem(list[0].Item.Data),
                    JobTypeIndex = list[1].Item.Data,
                    DungeonType = pvf.Strtable.GetStringItem(list[2].Item.Data),
                    SkillStyle = pvf.Strtable.GetStringItem(list[3].Item.Data),
                    SkillStyleValue = list[4].Item.Data,
                    SkillAddType = pvf.Strtable.GetStringItem(list[5].Item.Data),
                    SkillAddValue = list[6].Item.Data
                };
                SkillDataUpItems.Add(skillDataUp);
            }
        }

        private bool CheckSkillData(List<SectionBase> list)
        {
            if (list[0].Item.Type != ScriptType.String) return false;
            if (list[1].Item.Type != ScriptType.Int) return false;
            if (list[2].Item.Type != ScriptType.String) return false;
            if (list[3].Item.Type != ScriptType.String) return false;
            if (list[4].Item.Type != ScriptType.Int) return false;
            if (list[5].Item.Type != ScriptType.String) return false;
            if (list[6].Item.Type != ScriptType.Int) return false;
            return true;
        }

        /// <summary>
        /// 几件套可拥有当前属性
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// 当前子套装文字描述 [parameter basic explain]
        /// </summary>
        public string parameter_basic_explain { get; set; }

        public List<SkillDataUp> SkillDataUpItems { get; set; }

        /// <summary>
        /// 白色属性
        /// </summary>
        public string? EquWhiteAttributes
        {
            get; set;
        }

        public string? EquBlueAttributes
        {
            get; set;
        }

        public string Text
        {
            get
            {
                StringBuilder bui = new StringBuilder();
                bui.AppendLine($"[{this.Number}]套效果");
                if (EquWhiteAttributes != null)
                {
                    bui.Append(EquWhiteAttributes);
                }
                if (EquBlueAttributes != null)
                {
                    bui.Append(EquBlueAttributes);
                }
                if (!string.IsNullOrEmpty(parameter_basic_explain))
                {
                    bui.AppendLine(parameter_basic_explain);
                }
                return bui.ToString();
            }
        }
    }

    /// <summary>
    /// [skill data up]
    /// </summary>
    public class SkillDataUp
    {
        /// <summary>
        /// 默认职业
        /// </summary>
        public string JobDefaultTypeStr { get; set; }

        /// <summary>
        /// 默认职业 枚举
        /// </summary>
        public JobType? JobDefaultType
        {
            get
            {
                return PvfFileHelper.JobDefaultStringConvertEnum(this.JobDefaultTypeStr, out var jobType) ? jobType : null;
            }
        }

        /// <summary>
        /// 二级职业索引 例如 鬼剑士
        /// </summary>
        public int JobTypeIndex { get; set; }

        /// <summary>
        /// 副本类型
        /// </summary>
        public string DungeonType { get; set; }

        /// <summary>
        /// 技能效果类型
        /// </summary>
        public string SkillStyle { get; set; }

        public int SkillStyleValue { get; set; }

        public string SkillAddType { get; set; }

        public int SkillAddValue { get; set; }

        /// <summary>
        /// 获取Skill效果描述
        /// </summary>
        public string Text
        {
            get
            {
                string jobDefaultStr = "未知职业";
                var jobDefault = this.JobDefaultType;
                if (jobDefault != null)
                {
                    jobDefaultStr = jobDefault.Value.ToString();
                }
                return string.Empty;
            }
        }
    }
}