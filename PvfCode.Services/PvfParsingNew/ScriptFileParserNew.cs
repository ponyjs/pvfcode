using DevExpress.Mvvm.POCO;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Attributes;
using PvfCode.Services.PvfParsingNew.CustomSectionFormat;
using System.CodeDom;
using System.Text;
using WinCopies.Collections.DotNetFix;
using WinCopies.Util;
using static PvfCode.Models.Pvf.DataHelper;

namespace PvfCode.Services.PvfParsingNew
{
    public class ScriptFileParserNew
    {
        private readonly PvfGroup _pack;

        private List<ScriptItem> ScriptItems;
        private readonly PvfFile File;
        private readonly ScriptParserConfigSnapshot? ConfigSnapshot;
        private Ilogger _Logger;

        private Ilogger Logger
        {
            get
            {
                if (_Logger == null)
                {
                    _Logger = AppSetting.Instance.GetIlogger();
                }
                return _Logger;
            }
        }

        public ScriptFileParserNew(PvfFile file, PvfGroup pack, ScriptParserConfigSnapshot? configSnapshot = null)
        {
            File = file;
            _pack = pack;
            ConfigSnapshot = configSnapshot;
            ScriptItems = new List<ScriptItem>();
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                if (file.Data == null || file.DataLen < 7) return;
                for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < file.DataLen - 4; index += 5)
                {
                    var type = file.Data[index];

                    if (type < 2 || type > 10)
                        // MainPresenter.Instance.View.DockErrorList.
                        //     AddError(_file.FileName, $"未能识别的类型值：{type}数据参考：{data}::`{GetStringItem(data)}`", "");
                        continue;
                    var item = new ScriptItem
                    {
                        Type = (ScriptType)type,
                        Data = BitConverter.ToInt32(file.Data, index + 1)
                    };
                    ScriptItems.Add(item);
                }
            }
            else {
                if (file.Data == null || file.DataLen < 5) return;
                _pack.PreferActualStringOffsetsFromFile(file);
                var fileData = file.Data;
                for (var index = 0; index < file.DataLen; index += 5)
                {
                    var type = fileData[index];
                    var data = BitConverter.ToInt32(fileData, index + 1);
                    switch (type)
                    {
                        case 0://int
                            type = (int)ScriptType.Int;
                            break;
                        case 1://intex
                            type = (int)ScriptType.IntEx;
                            break;
                        case 2://float
                            type = (int)ScriptType.Float;
                            break;
                        case 3://section
                            type = (int)ScriptType.Section;
                            break;
                        case 5://Command
                            type = (int)ScriptType.Command;
                            break;
                        case 4://stringwithbacktick
                            type = (int)ScriptType.String;
                            break;
                        case 6://stringwithbacktick
                            type = (int)ScriptType.String;
                            break;
                        case 7://CommandSeparator
                            type = (int)ScriptType.CommandSeparator;
                            break;
                        case 8://StringLinkIndex
                            type = (int)ScriptType.StringLinkIndex;
                            break;
                        
                        default:
                            type = (int)ScriptType.Int;
                            break;
                    }
                    var item = new ScriptItem
                    {
                        Type = (ScriptType)type,
                        Data = data
                    };
                    ScriptItems.Add(item);
                }
            }
            
        }

        public List<SectionBase> Sections;
        private const string Char = "[/";

        /// <summary>
        /// 解析接口入口
        /// </summary>
        public void PraseStructureMain()
        {
            Sections = new List<SectionBase>();
            var pos = 0;
            var count = ScriptItems.Count;
            while (pos < count)
            {
                var item = ScriptItems[pos];
                if (item.Type == ScriptType.Section)
                {
                    var sectionName = GetStringItem(item.Data);
                    var endTagName = Char + sectionName.Remove(0, 1);
                    bool isEnding = GetHasEndingAndGroupLength(ScriptItems, pos, endTagName, out var posSection);
                    //posSection = GetSectionLength(ScriptItems, pos, isEnding, endTagName);

                    var section = new PvfSection(sectionName, isEnding, true);
                    Sections.Add(section);
                    if (section.HasEndTag)
                    {
                        PraseSection(section, ScriptItems.GetRange(pos, posSection + 1));
                        pos += posSection + 1;
                    }
                    else
                    {
                        PraseSection(section, ScriptItems.GetRange(pos, posSection));
                        pos += posSection;
                    }
                }
                else
                {
                    Sections.Add(new SectionBase(item));
                    pos++;
                }
            }
        }

        /// <summary>
        /// 解析单层结构
        /// </summary>
        /// <param name="section"></param>
        /// <param name="dataList"></param>
        private void PraseSection(SectionBase section, List<ScriptItem> dataList)
        {
            var count = dataList.Count;

            for (var i = 0; i < count; i++)
                if (dataList[i].Type == ScriptType.Section && i != 0 && i != count - 1)
                {
                    var sectionName = GetStringItem(dataList[i].Data);
                    if (string.IsNullOrEmpty(sectionName))
                    {
                        throw new Exception($"PraseSection失败 文件：{this.File.FileName}");
                    }
                    var endTagName = Char + sectionName.Remove(0, 1);

                    bool isEnding = GetHasEndingAndGroupLength(dataList, i, endTagName, out var posSection);
                    //posSection = GetSectionLength(dataList, i, isEnding, endTagName);
                    var childSection = new PvfSection(sectionName, isEnding);
                    section.Children.Add(childSection);
                    if (childSection.HasEndTag)
                    {
                        PraseSection(childSection, dataList.GetRange(i, posSection + 1));
                        if (section.HasEndSection())
                            i += posSection;
                        else
                            i += posSection + 1;
                    }
                    else
                    {
                        PraseSection(childSection, dataList.GetRange(i, posSection));
                        if (section.HasEndSection())
                            i += posSection - 1;
                        else
                            i += posSection;
                    }
                }
                else
                {
                    section.Children.Add(new SectionBase(dataList[i]));
                }
        }

        /// <summary>
        /// 获取节长度
        /// </summary>
        /// <param name="dataList"></param>
        /// <param name="startPos"></param>
        /// <param name="hasEndTag"></param>
        /// <param name="endTagName"></param>
        /// <returns></returns>
        private int GetSectionLength(IReadOnlyList<ScriptItem> dataList, int startPos, bool hasEndTag,
          string endTagName)
        {
            var count = dataList.Count;
            for (var i = startPos + 1; i < count; i++)
            {
                if (dataList[i].Type != ScriptType.Section) continue;
                var sName = GetStringItem(dataList[i].Data);
                if (!hasEndTag || sName == endTagName) return i - startPos;
            }

            return count - startPos;
        }

        private bool GetHasEndingAndGroupLength(IReadOnlyList<ScriptItem> dataList, int startpos, string endingName, out int len)
        {
            int endSectionId = this._pack.Strtable.GetStringTableId(endingName);
            var count = dataList.Count;

            if (endSectionId == -1)//没有结束标签 只需要找到下一个节点并返回长度即可
            {
                for (var i = startpos + 1; i < count; i++)
                {
                    if (dataList[i].Type != ScriptType.Section) continue;
                    len = i - startpos;
                    return false;
                }
                len = count - startpos;
                return false;
            }
            else
            {
                int? tempLen = null;
                for (var i = startpos + 1; i < count; i++)
                {
                    if (dataList[i].Type != ScriptType.Section) continue;
                    if (dataList[i].Data == endSectionId)
                    {
                        len = i - startpos;
                        return true;
                    }
                    else if (tempLen == null)
                    {
                        tempLen = i - startpos;
                    }
                }
                len = tempLen == null ? count - startpos : tempLen.Value;
                return false;
            }
        }

        private bool Test(IReadOnlyList<ScriptItem> dataList, int startpos, string endingName, out int len)
        {
            len = -1;
            var pos = startpos;
            int endSectionId = this._pack.Strtable.GetStringTableId(endingName);
            var ending = dataList.Count;
            while (pos < ending)
            {
                if (dataList[pos].Type == ScriptType.Section)
                    if (dataList[pos].Data == endSectionId)
                        return true;
                pos++;
            }

            return false;
        }

        private string GetStringItem(int data)
        {
            return _pack.Strtable.GetStringItem(data);
        }

        public string PraseText()
        {
            PraseStructureMain();

            string text = GetText();

            return text;
        }

        public string GetText()
        {
            var sb = new StringBuilder("#PVF_File");
            sb.Append(Environment.NewLine);

            string fileName = this.File.FileName;
            var dic = PraserInfoProviderConfiger.GetDic(fileName, ConfigSnapshot);
            var notSectionFormat = PraserInfoProviderConfiger.GetNotSectionFormatConfig(fileName, this.File.FilePathHeader, ConfigSnapshot);

            for (var i = 0; i < Sections.Count; i++)
            {
                var item = Sections[i];
                if (item is PvfSection)
                {
                    var config = PraserInfoProviderConfiger.GetConfig(dic, this.File, this._pack, item.GetSectionName(), null);

                    sb.Append(config.ProcessSectionText(this._pack, this.File, item, AppSetting.Instance.EditConfig.FirstColumnTab, dic, item.GetSectionName()));
                    sb.Append(Environment.NewLine);
                }
                else
                {
                    if (notSectionFormat == null)
                    {
                        sb.Append(Environment.NewLine);
                        sb.Append(item.Item.GetItemText(
                                this._pack,
                                item.Item.Type == ScriptType.StringLinkIndex && i + 1 < Sections.Count
                                    ? Sections[i + 1].Item
                                    : null
                            ));
                    }
                    else
                    {
                        if (i == 0)
                        {
                            sb.Append(Environment.NewLine);
                        }
                        notSectionFormat.Format(sb, Sections, item, _pack, i, out i);
                    }
                }
            }

            return sb.ToString();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="item"></param>
        /// <param name="i"></param>
        /// <returns></returns>
        public string GetItemVlaue(SectionBase item, int i)
        {
            return item.Item.GetItemText(this._pack, item.Item.Type == ScriptType.StringLinkIndex ? Sections[i + 1].Item : null);
        }

        public List<WebApiFileData> WebApiGetFileData()
        {
            List<WebApiFileData> results = new();
            for (var i = 0; i < Sections.Count; i++)
            {
                var item = Sections[i];
                if (item is PvfSection sect)
                {
                    results.Add(WebApiGetFileDataSection(sect));
                }
                else
                {
                    results.Add(new WebApiFileData()
                    {
                        DataType = item.Item.Type,
                        Value = item.Item.GetItemText(this._pack, item.Item.Type == ScriptType.StringLinkIndex ? Sections[i + 1].Item : null),
                    });
                }
            }
            return results;
        }

        private WebApiFileData WebApiGetFileDataSection(PvfSection section)
        {
            WebApiFileData fileDataUseWebApi = new();
            var count = section.Children.Count;
            if (section.HasEndSection()) count--;

            fileDataUseWebApi.SectionName = section.GetSectionName();
            fileDataUseWebApi.DataType = ScriptType.Section;
            fileDataUseWebApi.HasEndSection = section.HasEndSection();
            int sectionLen = count - 1;

            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection sect)
                {
                    fileDataUseWebApi.Children.Add(WebApiGetFileDataSection(sect));
                }
                else
                {
                    ScriptItem? nextItem = null;
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                    {
                        nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                        if (nextItem != null)
                        {
                            index += 1;
                        }
                    }

                    string value = item.Item.GetItemText(this._pack, nextItem);
                    fileDataUseWebApi.Children.Add(new WebApiFileData()
                    {
                        DataType = item.Item.Type,
                        Value = value
                    });
                }
            }

            return fileDataUseWebApi;
        }

        public bool GetSectionValue(PvfGroup pvf, string sectionName, List<SectionBase> sections, out string? val)
        {
            val = null;
            if (sections == null)
            {
                return false;
            }
            var section = sections.Where(it => it.GetSectionName() == sectionName).FirstOrDefault();
            if (section != null && section.Children.Count >= 2)
            {
                ScriptItem nextItem = null;
                if (section.Children[1].Item.Type == ScriptType.StringLinkIndex && section.Children.Count >= 3)
                {
                    nextItem = section.Children[2].Item;
                }
                val = section.Children[1].Item.GetItemTextNotChar(pvf, nextItem);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 获取技能提升数据  [skill levelup]
        /// </summary>
        /// <param name="pvf"></param>
        /// <param name="section"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool GetSkillLevelup(List<SectionBase> sectionRoots, out List<SkillLevelupData> items)
        {
            items = new List<SkillLevelupData>();
            if (sectionRoots == null) return false;

            var section = sectionRoots.Where(it => it.GetSectionName() == "[skill levelup]").FirstOrDefault();
            if (section == null) return false;

            if (section.Children.Count < 2)
            {
                return false;
            }
            int count = section.HasEndSection() ? section.Children.Count - 2 : section.Children.Count - 1;

            if (count % 3 == 0)
            {
                int len = count / 3;
                var sections = section.Children;
                int inDex = 1;
                for (int i = 1; i < len + 1; i++)
                {
                    var chs = sections.GetRange(inDex, 3);
                    SkillLevelupData itemAuraExplainData = new SkillLevelupData();
                    if (chs[0].Item.Type == ScriptType.String)
                    {
                        itemAuraExplainData.JobType = chs[0].Item.GetItemTextNotChar(this._pack);
                    }
                    if (chs[1].Item.Type == ScriptType.Int)
                    {
                        itemAuraExplainData.SkillId = chs[1].Item.Data;
                    }
                    if (chs[2].Item.Type == ScriptType.Int)
                    {
                        itemAuraExplainData.UpLevel = chs[2].Item.Data;
                    }
                    items.Add(itemAuraExplainData);
                    inDex += 3;
                }
            }
            return items.Count > 0;
        }

        public bool GetGetSkillLevelUpString(List<SectionBase> sections, out StringBuilder bui)
        {
            bui = new StringBuilder();
            if (sections == null) return false;

            if (!this.GetSkillLevelup(sections, out var items)) return false;
            foreach (var item in items)
            {
                string? lstName;
                switch (item.JobType)
                {
                    case "[common]"://通用 随便找个lst获取通用技能
                    case "[all]"://通用 随便找个lst获取通用技能
                        lstName = "skill/swordman";
                        break;

                    case "[swordman]"://男鬼剑士
                        lstName = "skill/swordman";
                        break;

                    case "[fighter]"://女格斗家
                        lstName = "skill/fighter";
                        break;

                    case "[gunner]"://男神枪手
                        lstName = "skill/gunner";
                        break;

                    case "[mage]"://女魔法师
                        lstName = "skill/mage";
                        break;

                    case "[priest]"://男圣职者
                        lstName = "skill/priest";
                        break;

                    case "[at gunner]"://女神枪手
                        lstName = "skill/atgunner";
                        break;

                    case "[at fighter]"://男格斗家
                        lstName = "skill/atfighter";
                        break;

                    case "[at mage]"://男魔法师
                        lstName = "skill/atmage";
                        break;

                    case "[demonic swordman]"://黑暗武士
                        lstName = "skill/demonicswordman";
                        break;

                    case "[creator mage]"://缔造者
                        lstName = "skill/creatormage";
                        break;

                    case "[at swordman]"://女鬼剑士
                        lstName = "skill/atswordman";
                        break;

                    case "[thief]"://暗夜使者
                        lstName = "skill/thief";
                        break;

                    case "[knight]"://守护者
                        lstName = "skill/knight";
                        break;

                    case "[demonic lancer]"://魔枪士
                        lstName = "skill/demoniclancer";
                        break;

                    case "[at priest]"://女圣职者
                        lstName = "skill/atpriest";
                        break;

                    case "[gun blader]"://枪剑士
                        lstName = "skill/gunblader";
                        break;

                    default:
                        lstName = null;
                        break;
                }
                if (lstName == null)
                {
                    bui.AppendLine("无法识别的职业类型 请联系作者");
                    return true;
                }
                if (GetJobSkillName(lstName, item.SkillId, out var skillName))
                {
                    if (PvfFileHelper.JobDefaultStringConvertEnum(item.JobType, out var jobEnum))
                    {
                    }
                    bui.AppendLine($"[{skillName}]技能lv +{item.UpLevel}  [{jobEnum}]");
                }
                else
                {
                    bui.AppendLine(skillName);
                }
            }
            return bui.Length > 0;
        }

        private bool GetJobSkillName(string skillLstName, int skillId, out string skillName)
        {
            var filePath = this._pack.ListFileTable.ItemCodeConvertFilePath(skillLstName, skillId);
            if (filePath == null)
            {
                skillName = $"在：{skillLstName}找不到 技能ID：{skillId}";
                return false;
            }
            skillName = this._pack.GetItemName(filePath);
            if (string.IsNullOrEmpty(skillName))
            {
                skillName = "未知技能";
            }
            return true;
        }

        /// <summary>
        /// 获取 [item aura]
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool GetItemAuraExplainData(List<SectionBase> sections, out List<ItemAuraExplainData>? items)
        {
            items = new List<ItemAuraExplainData>();
            if (sections == null || sections.Count == 0) return false;
            var sourceItems = sections.Where(it => it.GetSectionName() == "[item aura]");
            if (sourceItems == null || !sourceItems.Any()) return false;
            foreach (var item in sourceItems)
            {
                if (item.Children != null && item.Children.Count == 5)
                {
                    ItemAuraExplainData itemAuraExplainData = new ItemAuraExplainData();
                    if (item.Children[1].Item.Type == ScriptType.String)
                    {
                        itemAuraExplainData.Command = item.Children[1].Item.GetItemTextNotChar(this._pack);
                    }
                    if (item.Children[2].Item.Type == ScriptType.String)
                    {
                        itemAuraExplainData.CalculationType = item.Children[2].Item.GetItemTextNotChar(this._pack);
                    }
                    if (item.Children[3].Item.Type == ScriptType.Int)
                    {
                        itemAuraExplainData.Value1 = item.Children[3].Item.Data;
                    }
                    if (item.Children[4].Item.Type == ScriptType.Int)
                    {
                        itemAuraExplainData.Value1 = item.Children[4].Item.Data;
                    }
                    items.Add(itemAuraExplainData);
                }
            }

            return items.Count > 0;
        }

        public bool GetItemAuraExplainDataString(List<SectionBase> sections, out StringBuilder bui)
        {
            bui = new StringBuilder();
            if (sections == null) return false;

            if (!this.GetItemAuraExplainData(sections, out var items) || items == null || items.Count == 0) return false;
            foreach (var item in items)
            {
                //文字前空两格 在换行时就达到了游戏内一样的换行缩进效果
                switch (item.Command)
                {
                    case "physical defense":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的体力。");
                        break;

                    case "physical attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的力量。");
                        break;

                    case "magical attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的智力。");
                        break;

                    case "magical defense":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的精神。");
                        break;

                    case "equipment physical attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的物理攻击力。");
                        break;

                    case "equipment physical defense":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的物理防御力。");
                        break;

                    case "equipment magical attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的魔法攻击力。");
                        break;

                    case "equipment magical defense":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的魔法防御力。");
                        break;

                    case "jump power":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的跳跃力。");
                        break;

                    case "fire resistance":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的火属性抗性。");
                        break;

                    case "water resistance":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的冰属性抗性。");
                        break;

                    case "dark resistance":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的暗属性抗性。");
                        break;

                    case "light resistance":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的光属性抗性。");
                        break;

                    case "all elemental resistance":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的所有属性抗性。");
                        break;

                    case "all activestatus resistance":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的所有异常状态的抗性。");
                        break;

                    case "freeze resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的冰冻抗性增加{item.Value1}点。");
                        break;

                    case "stun resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的眩晕抗性增加{item.Value1}点。");
                        break;

                    case "blind resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的失明抗性增加{item.Value1}点。");
                        break;

                    case "confuse resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的混乱抗性增加{item.Value1}点。");
                        break;

                    case "sleep resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的睡眠抗性增加{item.Value1}点。");
                        break;

                    case "hold resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的束缚抗性增加{item.Value1}点。");
                        break;

                    case "slow resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的缓速抗性增加{item.Value1}点。");
                        break;

                    case "curse resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的诅咒抗性增加{item.Value1}点。");
                        break;

                    case "poison resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的中毒抗性增加{item.Value1}点。");
                        break;

                    case "bleeding resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的出血抗性增加{item.Value1}点。");
                        break;

                    case "lightning resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的感电抗性增加{item.Value1}点。");
                        break;

                    case "stone resistance":
                        bui.AppendLine($"  装备时，使{item.Value2}px范围内队员的石化抗性增加{item.Value1}点。");
                        break;

                    case "hp max":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的HP");
                        break;

                    case "mp max":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的MP");
                        break;

                    case "move speed":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的移动速度。");
                        break;

                    case "attack speed":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的攻击速度。");
                        break;

                    case "cast speed":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的施放速度。");
                        break;

                    case "physical critical hit":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}%的物理暴击率。");
                        break;

                    case "magicalcritical hit":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}%的魔法暴击率。");
                        break;

                    case "hp regen rate":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员每分钟恢复{item.Value1}的HP。");
                        break;

                    case "fire attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的火属性强化。");
                        break;

                    case "water attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的冰属性强化。");
                        break;

                    case "dark attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的暗属性强化。");
                        break;

                    case "light attack":
                        bui.AppendLine($"  装备时，可以使{item.Value2}px范围内的队员增加{item.Value1}的光属性强化。");
                        break;
                }
            }
            return bui.Length > 0;
        }

        public bool GetSectionValueArray(SectionBase? sectionB, out List<string> arr)
        {
            arr = new List<string>();
            if (sectionB == null) return false;

            var section = (PvfSection)sectionB;
            if (section.Children == null || section.Children.Count == 0) return false;
            int count = section.Children.Count;
            if (section.HasEndSection()) count--;
            var sections = section.Children;
            for (int i = 1; i < count; i++)
            {
                var item = sections[i];
                if (item is SectionBase)
                {
                    ScriptItem next = null;
                    if (item.Item.Type == ScriptType.StringLinkIndex)
                    {
                        next = sections[i + 1].Item;
                    }
                    arr.Add(item.Item.GetItemTextNotChar(this._pack, next));
                    if (next != null)
                    {
                        i++;
                    }
                }
            }
            return arr.Count > 0;
        }

        /// <summary>
        /// 获取节点内的数据集合 只能是INT类型
        /// </summary>
        /// <param name="sectionB"></param>
        /// <param name="arr"></param>
        /// <returns></returns>
        public bool GetSectionIntArray(SectionBase? sectionB, out List<int> arr)
        {
            arr = new List<int>();
            if (sectionB == null) return false;

            var section = (PvfSection)sectionB;
            if (section.Children == null || section.Children.Count == 0) return false;
            int count = section.Children.Count;
            if (section.HasEndSection()) count--;
            var sections = section.Children;
            for (int i = 1; i < count; i++)
            {
                var item = sections[i];
                if (item is SectionBase)
                {
                    if (item.Item.Type != ScriptType.Int)
                    {
                        return false;
                    }
                    arr.Add(item.Item.Data);
                }
            }
            return arr.Count > 0;
        }

        /// <summary>
        /// 获取节点内的数据集合 只能是string类型
        /// </summary>
        /// <param name="sectionB"></param>
        /// <param name="arr"></param>
        /// <returns></returns>
        public bool GetSectionStringArray(SectionBase? sectionB, out List<string> arr)
        {
            arr = new List<string>();
            if (sectionB == null) return false;

            var section = (PvfSection)sectionB;
            if (section.Children == null || section.Children.Count == 0) return false;
            int count = section.Children.Count;
            if (section.HasEndSection()) count--;
            var sections = section.Children;
            for (int i = 1; i < count; i++)
            {
                var item = sections[i];
                if (item is SectionBase)
                {
                    if (item.Item.Type != ScriptType.String)
                    {
                        return false;
                    }
                    arr.Add(this._pack.Strtable.GetStringItem(item.Item.Data));
                }
            }
            return arr.Count > 0;
        }

        public void RemoveSection(string sectionName)
        {
            if (Sections?.Any() == false) return;
            var delSection = Sections?.FirstOrDefault(it => it.GetSectionName() == sectionName);
            if (delSection != null)
            {
                this.Sections?.Remove(delSection);
            }
        }
    }
}
