using PvfCode.LoggerBase;
using PvfCode.Services.PvfParsingNew;
using PvfCode.Services.SearchModel;
using System.Text;

namespace PvfCode.Services
{
    /// <summary>
    /// 转换 70+PVF
    /// </summary>
    public class ServiceConvertChinaPlusPvf
    {
        private readonly PvfGroup PVF;
        private readonly Ilogger Logger;

        private readonly StringBuilder Bui = new StringBuilder();

        /// <summary>
        /// 是否转换套装文件
        /// </summary>
        private readonly bool IsConvertequipmentpartset;

        /// <summary>
        /// 是否转换 add标签
        /// </summary>

        private readonly bool IsConvertAddSection;

        public ServiceConvertChinaPlusPvf(PvfGroup pvf, bool isConvertequipmentpartset, bool isConvertAddSection)
        {
            this.IsConvertequipmentpartset = isConvertequipmentpartset;
            IsConvertAddSection = isConvertAddSection;
            Logger = AppSetting.Instance.GetIlogger();
            this.PVF = pvf;
            InitSections();
        }

        /// <summary>
        /// 开始转换
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            if (IsConvertequipmentpartset)
            {
                await Convert_equipmentpartset();
            }
            if (IsConvertAddSection)
            {
                await ConvertSectionContainsNameIsAdd();
            }

            this.Logger.Success("转换完毕：" + Bui.ToString());
            //await Convert_equipmentpartset();
        }

        private const string equipmentpartsetFilePath = "etc/equipmentpartset.etc";

        /// <summary>
        /// 转换套装文件
        /// </summary>
        /// <returns></returns>
        private Task Convert_equipmentpartset()
        {
            var file = PVF.GetFile(equipmentpartsetFilePath);
            if (file == null)
            {
                return Task.CompletedTask;
            }

            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.PVF);
            scriptFileParserNew.PraseStructureMain();
            if (scriptFileParserNew.Sections == null)
            {
                return Task.CompletedTask;
            }
            int index = 0;
            foreach (var section in scriptFileParserNew.Sections)
            {
                if (section.GetSectionName() == "[equipment part set]")
                {
                    index++;
                    var sections = section.Children;
                    if (sections.Count < 5)
                    {
                        Bui.AppendLine($"ChinaPvf套装文件转换失败：[equipment part set]下的数值数量不正确 index:{index} file://{equipmentpartsetFilePath}");
                        continue;
                    }

                    if (sections[2].Item.Type != ScriptType.String && sections[2].Item.Type != ScriptType.StringLinkIndex)
                    {
                        Bui.AppendLine($"ChinaPvf套装文件转换失败：[equipment part set] index：{index}  下第2个值应为：string 此处为：{sections[2].Item.Type} file://{equipmentpartsetFilePath}");
                        continue;
                    }
                    if (sections[3].Item.Type != ScriptType.StringLinkIndex && sections[3].Item.Type != ScriptType.String)
                    {
                        Bui.AppendLine($"ChinaPvf套装文件转换失败：[equipment part set]下第3个值应为：StringLinkIndex index:{index}  此处为：{sections[2].Item.Type} file://{equipmentpartsetFilePath}");
                        continue;
                    }

                    ScriptItem? nextItem = sections[2].Item.Type == ScriptType.StringLinkIndex ? sections[3].Item : null;

                    string filePath = sections[2].Item.GetItemText(this.PVF, nextItem);

                    nextItem = sections[3].Item.Type == ScriptType.StringLinkIndex ? sections[4].Item : null;
                    string setName = sections[3].Item.GetItemText(this.PVF, nextItem);

                    if (string.IsNullOrEmpty(filePath))
                    {
                        Bui.AppendLine($"ChinaPvf套装文件转换失败： index:{index} [equipment part set]下的文件路径为空 file://{equipmentpartsetFilePath}");
                        continue;
                    }
                    if (string.IsNullOrEmpty(setName))
                    {
                        Bui.AppendLine($"ChinaPvf套装文件转换失败：index:{index} [equipment part set]下的[set name] 名称为空 file://{equipmentpartsetFilePath}");
                        continue;
                    }

                    //删除 套装名称
                    if (sections[3].Item.Type == ScriptType.StringLinkIndex)
                    {
                        sections.RemoveRange(2, 2);
                    }
                    else
                    {
                        sections.RemoveRange(3, 1);
                    }

                    filePath = $"equipment/{filePath.Replace("`", string.Empty).ToLower()}";

                    var equFile = PVF.GetFile(filePath);
                    if (equFile == null)
                    {
                        Bui.AppendLine($"ChinaPvf套装文件转换失败： index{index} [equipment part set]下的套装文件路径指向文件不存在：{filePath} 名称为空 file://{equipmentpartsetFilePath}");
                        continue;
                    }

                    ScriptFileParserNew equ = new ScriptFileParserNew(equFile, this.PVF);
                    equ.PraseStructureMain();
                    if (equ.Sections == null)
                    {
                        equ.Sections = new List<SectionBase>();
                    }

                    var setNameSections = equ.Sections.FindAll(it => it.GetSectionName() == "[set name]");
                    if (setNameSections != null)
                    {
                        foreach (var item in setNameSections)
                        {
                            equ.Sections.Remove(item);
                        }
                    }
                    string text = $"#PVF_File\r\n\r\n[set name]\r\n{setName}\r\n{equ.GetText().Replace("#PVF_File", "")}";

                    var saveStatus = PVF.SaveFileText(equFile, text);
                }
            }

            string equipmentpartsetText = scriptFileParserNew.GetText();
            PVF.SaveFileText(file, equipmentpartsetText);

            return Task.CompletedTask;
        }

        private const string AddSectionStrings = "[add equipment physical attack]\r\n[add equipment magical attack]\r\n[add equipment physical defense]\r\n[add equipment magical defense]\r\n[add separate attack]\r\n[add physical attack]\r\n[add magical attack]\r\n[add physical defense]\r\n[add magical defense]\r\n[add attack speed]\r\n[add cast speed]\r\n[add move speed]\r\n[add physical critical hit]\r\n[add magical critical hit]\r\n[add HP MAX]\r\n[add MP MAX]\r\n[add HP regen speed]\r\n[add MP regen speed]\r\n[add MP MAX rate]\r\n[add stuck]\r\n[add stuck resistance]\r\n[add hit recovery]\r\n[add jump power]\r\n[add anti evil]\r\n[add fire attack]\r\n[add water attack]\r\n[add light attack]\r\n[add dark attack]\r\n[add fire resistance]\r\n[add water resistance]\r\n[add light resistance]\r\n[add dark resistance]\r\n[add all activestatus resistance]\r\n[add all elemental resistance]\r\n[add all elemental attack]\r\n[add inventory limit]\r\n[add room list move speed rate]\r\n";

        /// <summary>
        /// 转换包含 ADD的标签
        /// </summary>
        /// <returns></returns>
        private async Task ConvertSectionContainsNameIsAdd()
        {
            //HashSet<string> sectionHas = AddSectionStrings.Split("\r\n", options: StringSplitOptions.RemoveEmptyEntries).ToHashSet();
            foreach (var item in SectionsInfo)
            {
                await ConvertAddSection(item);
            }
            //删除
            await DeleteSection("[add value]");
        }

        private Dictionary<string, int> SectionsInfo = new Dictionary<string, int>();

        private void InitSections()
        {
            SectionsInfo.Add("[add physical attack]", 1);//标签名字 值数量
            SectionsInfo.Add("[add magical attack]", 1);//标签名字 值数量
            SectionsInfo.Add("[add physical defense]", 1);//标签名字 值数量
            SectionsInfo.Add("[add magical defense]", 1);//标签名字 值数量
            SectionsInfo.Add("[add attack speed]", 1);//标签名字 值数量
            SectionsInfo.Add("[add cast speed]", 1);//标签名字 值数量
            SectionsInfo.Add("[add move speed]", 1);//标签名字 值数量
            SectionsInfo.Add("[add physical critical hit]", 1);//标签名字 值数量
            SectionsInfo.Add("[add magical critical hit]", 1);//标签名字 值数量
            SectionsInfo.Add("[add stuck resistance]", 1);//标签名字 值数量
            SectionsInfo.Add("[add anti evil]", 1);//标签名字 值数量
            SectionsInfo.Add("[add price]", 1);//标签名字 值数量
            SectionsInfo.Add("[add stuck]", 1);//这个是-数

            SectionsInfo.Add("[add equipment physical attack]", 2);//标签名字 值数量
            SectionsInfo.Add("[add equipment magical attack]", 2);
            SectionsInfo.Add("[add equipment physical defense]", 2);//标签名字 值数量
            SectionsInfo.Add("[add equipment magical defense]", 2);//标签名字 值数量
            SectionsInfo.Add("[add separate attack]", 2);//标签名字 值数量
        }

        private async Task ConvertAddSection(KeyValuePair<string, int> source)
        {
            string taiWanSectionName = source.Key.Remove(1, 4);

            int successCount = 0;

            SearchService searchService = new SearchService(new SearchConfig()
            {
                Keyword = source.Key,
                SearchFolder = "equipment",
            }, this.PVF, false);
            var searchStatus = await searchService.Search();
            if (searchStatus != null && searchStatus.Data != null && searchStatus.Data.Count > 0)
            {
                var files = PVF.GetFiles(searchStatus.Data);
                foreach (var file in files)
                {
                    try
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.PVF);
                        scriptFileParserNew.PraseStructureMain();

                        //判断是不是套装文件
                        if (scriptFileParserNew.Sections.Any(it => it.GetSectionName() == "[piece set ability]"))
                        {
                            //如果是套装文件则只需要处理二级节点
                            var equipmentPartSetSections = scriptFileParserNew.Sections.FindAll(it => it.GetSectionName() == "[piece set ability]");
                            if (equipmentPartSetSections != null)
                            {
                                bool success = false;
                                foreach (var partSetSection in equipmentPartSetSections)
                                {
                                    if (Convert_piece_set_ability(file, partSetSection.Children, source, taiWanSectionName))
                                    {
                                        success = true;
                                    }
                                }
                                if (success)
                                {
                                    PVF.SaveFileText(file, scriptFileParserNew.GetText());
                                }
                            }
                        }

                        if (ConvertSectionsNameIsAddSection(file, scriptFileParserNew.Sections, source, taiWanSectionName))
                        {
                            PVF.SaveFileText(file, scriptFileParserNew.GetText());
                        }
                    }
                    catch (Exception ex)
                    {
                        this.Bui.AppendLine($"转换Add标签失败： file://{file.FileName} error:{ex.Message}");
                        continue;
                    }
                }
            }
        }

        /// <summary>
        /// 套装文件内具有多层数据 单独转换
        /// </summary>
        private bool Convert_piece_set_ability(PvfFile file, List<SectionBase> sections, KeyValuePair<string, int> source, string taiWanSectionName)
        {
            bool success = false;

            foreach (var item in sections)
            {
                if (item is PvfSection)
                {
                    if (item.Children != null && item.Children.Count > 0)
                    {
                        bool temp = ConvertSectionsNameIsAddSection(file, item.Children, source, taiWanSectionName);
                        if (!success && temp)
                        {
                            success = true;
                        }
                        //如果该节点下面还有标签节点
                        if (item.HasChildrenSection())
                        {
                            temp = Convert_piece_set_ability(file, item.Children, source, taiWanSectionName);
                            if (!success && temp)
                            {
                                success = true;
                            }
                        }
                    }
                }
            }

            return success;
        }

        private bool ConvertSectionsNameIsAddSection(PvfFile file, List<SectionBase> sections, KeyValuePair<string, int> source, string taiWanSectionName)
        {
            var section = sections.Find(it => it.GetSectionName() == source.Key);
            if (section == null)
            {
                //this.Bui.AppendLine($"转换失败：没有找到：{source.Key} file://{file.FileName}");
                return false;
            }
            var taiWanSection = sections.Find(it => it.GetSectionName() == taiWanSectionName);
            if (taiWanSection == null)
            {
                //保留
                section.SetSectionName(taiWanSectionName);
            }
            else
            {
                if (taiWanSection.GetValueCount() != source.Value)
                {
                    this.Bui.AppendLine($"转换失败：{taiWanSection.GetSectionName()}标签下的值应为：{source.Value}个参数 file://{file.FileName}");
                    return false;
                }

                if (section.GetValueCount() != source.Value)
                {
                    this.Bui.AppendLine($"转换失败：{section.GetSectionName()}标签下的值应为{source.Value}个参数 file://{file.FileName}");
                    return false;
                }
                //合并

                var taiWanSections = taiWanSection.Children;
                var chinaSections = section.Children;
                for (int i = 1; i < taiWanSections.Count; i++)
                {
                    var twItem = taiWanSections[i];
                    var cnItem = chinaSections[i];

                    if (twItem.Item.Type != ScriptType.Int && twItem.Item.Type != ScriptType.Float)
                    {
                        this.Bui.AppendLine($"转换失败：{taiWanSection.GetSectionName()}标签下的值不为：int Index{i} file://{file.FileName}");
                        continue;
                    }

                    if (cnItem.Item.Type != ScriptType.Int && cnItem.Item.Type != ScriptType.Float)
                    {
                        this.Bui.AppendLine($"转换失败：{section.GetSectionName()}标签下的值不为：int Index{i} file://{file.FileName}");
                        continue;
                    }
                    //两个值相加
                    int item1 = 0;
                    if (double.TryParse(twItem.Item.GetItemText(PVF, twItem.Item), out double val1))
                    {
                        item1 = (int)val1;
                    }
                    else
                    {
                        item1 = twItem.Item.Data;
                    }
                    int item2 = 0;
                    if (double.TryParse(cnItem.Item.GetItemText(PVF, cnItem.Item), out double val2))
                    {
                        item2 = (int)val2;
                    }
                    else
                    {
                        item2 = cnItem.Item.Data;
                    }

                    twItem.Item.Data = item1 + item2;
                    //twItem.Item.Data += cnItem.Item.Data;
                }
                //转换成功 删除china标签
                sections.Remove(section);
            }

            return true;
        }

        /// <summary>
        /// 删除指定标签
        /// </summary>
        /// <returns></returns>
        private async Task DeleteSection(string sectionName)
        {
            SearchService searchService = new SearchService(new SearchConfig()
            {
                Keyword = sectionName,
                SearchFolder = "equipment",
            }, this.PVF, false);
            var searchStatus = await searchService.Search();
            if (searchStatus != null && searchStatus.Data != null && searchStatus.Data.Count > 0)
            {
                var files = PVF.GetFiles(searchStatus.Data);
                foreach (var file in files)
                {
                    ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.PVF);
                    scriptFileParserNew.PraseStructureMain();
                    var sections = scriptFileParserNew.Sections.FindAll(it => it.GetSectionName() == sectionName);
                    if (sections != null)
                    {
                        foreach (var item in sections)
                        {
                            scriptFileParserNew.Sections.Remove(item);
                        }
                        PVF.SaveFileText(file, scriptFileParserNew.GetText());
                    }
                }
            }
        }
    }
}