using DevExpress.Mvvm.Native;
using PvfCode.Dot;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfParsingNew;
using PvfCode.Services.SearchModel;
using WinCopies.Collections;
using WinCopies.Util;

namespace PvfCode.Services.PvfRelease
{
    public class ServicePvfReleaseToClient : PvfReleaseBase
    {
        /// <summary>
        /// 掉落文件列表
        /// </summary>
        private List<string> DropFiles
        {
            get
            {
                return new()
                {
                    "etc/independent_drop.etc",
                    "etc/independentdrop.lst",
                    "etc/itemdropinfo_clearreward.etc",
                    "etc/itemdropinfo_common.etc",
                    "etc/itemdropinfo_control.etc",
                    "etc/itemdropinfo_monseter.etc",
                    "etc/itemdropinfo_monseter_extra.etc",
                    "etc/itemdropinfo_monster_hell.etc",
                    "etc/itemdropinfo_object.etc",
                    "etc/worlddrop.etc "
                };
            }
        }

        public ServicePvfReleaseToClient(PvfGroup pvf) : base(pvf)
        {
        }

        public override async Task<ResultData> Start(PvfReleaseClientOptions options)
        {
            ResultData status = new ResultData();
            if (options.SetDropFileBlank)
            {
                SetDropFileBlank();
                status = await DeleteEquCreationRate(); if (status.IsError) return status;
            }
            if (options.AddGiftBomb)
            {
                status = await AddGiftBomb(); if (status.IsError) return status;
            }
            if (options.ClearQuestMonsterRewardItem)
            {
                status = await ClearQuestMonsterRewardItem(); if (status.IsError) return status;
            }
            if (options.DeleteQuestClearRewardItem)
            {
                status = await DeleteQuestClearRewardItem(); if (status.IsError) return status;
            }
            if (options.DeleteQuestEnemyRewardItem)
            {
                status = await DeleteQuestEnemyRewardItem(); if (status.IsError) return status;
            }
            if (options.DeleteMapDungeon)
            {
                status = await DeleteMapDungeon(); if (status.IsError) return status;
            }
            if (options.SetMapMonsterCode1)
            {
                status = await SetMapMonsterCode1(); if (status.IsError) return status;
            }
            if (options.SetMapAiCharacterCodeRandomApcId)
            {
                status = await SetMapAiCharacterCodeRandomApcId(); if (status.IsError) return status;
            }
            if (options.SetLotteryRate1000)
            {
                status = await SetLotteryRate1000(); if (status.IsError) return status;
            }
            if (options.DeleteMobCommonChampionDropItem)
            {
                status = await DeleteMobCommonChampionDropItem(); if (status.IsError) return status;
            }
            if (options.DeleteMobItem)
            {
                status = await DeleteMobItem(); if (status.IsError) return status;
            }
            if (options.DeletePackageSections)
            {
                status = await DeletePackageSections(); if (status.IsError) return status;
            }
            if (options.ReplaceMoboxRandomList)
            {
                status = await ReplaceMoboxRandomList(); if (status.IsError) return status;
            }
            if (options.DeletePetEggOutputIndex)
            {
                status = await DeletePetEggOutputIndex(); if (status.IsError) return status;
            }
            if (options.ClearEtcRefillItem)
            {
                status = await ClearEtcRefillItem(); if (status.IsError) return status;
            }
            if (options.DeleteDungeonMapSpecification)
            {
                status = await DeleteDungeonMapSpecification(); if (status.IsError) return status;
            }
            if (options.ConfusePetCanItem)
            {
                status = await ConfusePetCanItem(); if (status.IsError) return status;
            }
            if (options.SetEquEmancipateOutput)
            {
                status = await SetEquEmancipateOutput(); if (status.IsError) return status;
            }
            if (options.SetPackageOutput)
            {
                status = await SetPackageOutput(); if (status.IsError) return status;
            }

            await WriteBlankFiles();
            return status;
        }

        /// <summary>
        ///设置掉落文件为空白
        /// </summary>
        private void SetDropFileBlank()
        {
            foreach (var filePath in DropFiles)
            {
                if (this.Pvf.FileList.TryGetValue(filePath, out PvfFile? file))
                {
                    if (file != null)
                    {
                        Pvf.SaveFileText(file, "#PVF_File");
                    }
                }
            }
        }

        #region EQU

        /// <summary>
        /// 删除装备文件的：[creation rate]
        /// </summary>
        private async Task<ResultData> DeleteEquCreationRate()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[creation rate]",
                SearchFolder = "equipment",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }

            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[creation rate]");
                            if (sections != null)
                            {
                                foreach (var item in sections.ToArray())
                                {
                                    scriptFileParserNew.Sections.Remove(item);
                                }
                                //scriptFileParserNew.Sections.RemoveRangeIfContains(sections);
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 删除宠物蛋的：[output index]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> DeletePetEggOutputIndex()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[output index]",
                SearchFolder = "equipment",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }

            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[output index]");
                            if (sections != null)
                            {
                                foreach (var item in sections.ToArray())
                                {
                                    scriptFileParserNew.Sections.Remove(item);
                                }
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 设置装备文件的 [emancipate] 内的 	[output]下物品ID为无色小晶块
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> SetEquEmancipateOutput()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/emancipate]",
                SearchFolder = "equipment",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sectionRoot = scriptFileParserNew.Sections.FirstOrDefault(it => it is PvfSection section && section.GetSectionName() == "[emancipate]" && section.HasEndSection());
                            if (sectionRoot == null) continue;

                            var sections = sectionRoot.Children.Where(it => it is PvfSection setion && setion.GetSectionName() == "[output]" && setion.HasEndSection());
                            if (sections != null)
                            {
                                foreach (var item in sections)
                                {
                                    if (item.Children == null || !item.Children.Any() || item.Children.Count != 4 || item.Children[1].Item.Type != ScriptType.Int)
                                    {
                                        continue;
                                    }
                                    item.Children[1].Item.Data = 3037;
                                }

                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        #endregion EQU

        #region Stk

        /// <summary>
        /// 设置礼包文件
        /// </summary>
        private async Task<ResultData> AddGiftBomb()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/booster info]",
                SearchFolder = "stackable",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            try
            {
                foreach (var filePath in searchResult.Data)
                {
                    if (Pvf.FileList.TryGetValue(filePath, out var file))
                    {
                        if (file != null)
                        {
                            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                            scriptFileParserNew.PraseStructureMain();
                            if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                            {
                                bool success = false;
                                var sectionRoot = scriptFileParserNew.Sections.FirstOrDefault(it => it is PvfSection sect && sect.GetSectionName() == "[booster info]" && sect.HasEndSection());
                                if (sectionRoot == null || sectionRoot.Children == null) continue;
                                var sections = sectionRoot.Children.Where(it => it is PvfSection sect && sect.HasEndSection());
                                if (sections == null) continue;
                                foreach (var section in sections)
                                {
                                    if (section.Children.Count >= 3)
                                    {
                                        if (section.GetSectionName() == "[avatar]")
                                        {
                                            //暂时先排除 avatar单行为5个一行 和下面的不一样

                                            continue;
                                        }
                                        else
                                        {
                                            section.Children.RemoveRange(2, section.Children.Count - 3);
                                            section.Children.Insert(2, new SectionBase()
                                            {
                                                Item = new ScriptItem()
                                                {
                                                    Data = 3037,
                                                    Type = ScriptType.Int
                                                }
                                            });
                                            section.Children.Insert(3, new SectionBase()
                                            {
                                                Item = new ScriptItem()
                                                {
                                                    Data = 1000,
                                                    Type = ScriptType.Int
                                                }
                                            });
                                            section.Children.Insert(4, new SectionBase()
                                            {
                                                Item = new ScriptItem()
                                                {
                                                    Data = 1,
                                                    Type = ScriptType.Int
                                                }
                                            });
                                        }

                                        success = true;
                                    }
                                }
                                if (success)
                                {
                                    Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                re.Msg = "SetPackageFile Error:" + ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 删除设计图内的 [success rate] [maintain ability] [broadcast type] [fail output]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> DeletePackageSections()
        {
            Dictionary<string, bool> deleteSections = new()
            {
                { "[success rate]", false },
                { "[maintain ability]", false },
                { "[broadcast type]", false },
                { "[fail output]", true }
            };

            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[success rate]",
                SearchFolder = "stackable",
                Type = SearchType.Strings
            }, this.Pvf);

            //get search result
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            bool success = false;
                            foreach (var item in deleteSections)
                            {
                                if (DeleteSection(scriptFileParserNew.Sections, item.Key, item.Value))
                                {
                                    success = true;
                                }
                            }
                            if (success)
                            {
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return new ResultData();
        }

        /// <summary>
        /// 将魔盒文件的：[random list]替换成一个无色
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> ReplaceMoboxRandomList()
        {
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/random list]",
                SearchFolder = "stackable",
                Type = SearchType.Strings
            }, this.Pvf);

            //get search result
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sectionRoot = scriptFileParserNew.Sections.FirstOrDefault(it => it is PvfSection sect && sect.GetSectionName() == "[random]" && sect.HasEndSection());
                            if (sectionRoot == null || sectionRoot.Children == null)
                            {
                                continue;
                            }
                            var sections = sectionRoot.Children.Where(it => it is PvfSection sect && sect.GetSectionName() == "[random list]" && sect.HasEndSection());
                            if (sections != null && sections.Any())
                            {
                                foreach (var section in sections)
                                {
                                    if (section.Children != null && section.Children.Count > 6)
                                    {
                                        section.Children.RemoveRange(5, section.Children.Count - 6);

                                        section.Children.Insert(5, new SectionBase()
                                        {
                                            Item = new ScriptItem()
                                            {
                                                Data = 3037,
                                                Type = ScriptType.Int
                                            }
                                        });
                                        section.Children.Insert(6, new SectionBase()
                                        {
                                            Item = new ScriptItem()
                                            {
                                                Data = 2000,
                                                Type = ScriptType.Int
                                            }
                                        });
                                        section.Children.Insert(7, new SectionBase()
                                        {
                                            Item = new ScriptItem()
                                            {
                                                Data = 1,
                                                Type = ScriptType.Int
                                            }
                                        });
                                        section.Children.Insert(8, new SectionBase()
                                        {
                                            Item = new ScriptItem()
                                            {
                                                Data = 0,
                                                Type = ScriptType.Int
                                            }
                                        });

                                        Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return new ResultData();
        }

        /// <summary>
        /// 设置袖珍罐里面的装备为假装备
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> ConfusePetCanItem()
        {
            string equLstFilePath = "equipment/equipment.lst";
            string stackableLstFilePath = "stackable/stackable.lst";
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
            {
                equLstFilePath = "list/equipment.lst";
                stackableLstFilePath = "list/stackable.lst";
            }
            
            
            //先拿到equ的lst数据
            var lstTabResult = Pvf.GetLstDicTable(equLstFilePath);

            if (lstTabResult.IsError)
            {
                return new ResultData();
            }
            var equOlDic = lstTabResult.Data;
            var stackableLstResult = Pvf.GetLstDicTable(stackableLstFilePath);
            if (lstTabResult.IsError) return new ResultData();
            var stackableOlDic = stackableLstResult.Data;

            Dictionary<int, string> stackableNewTable = new Dictionary<int, string>();

            Dictionary<int, string> equNewTable = new Dictionary<int, string>();

            //准备完毕开始加雷

            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[upgradable legacy]",
                SearchFolder = "stackable",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            //缓存新增的ID 避免重复增加 <旧的ID,新的ID>
            Dictionary<int, int> newItemCodeDIc = new Dictionary<int, int>();
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var section = scriptFileParserNew.Sections.FirstOrDefault(it => it is PvfSection sect && sect.GetSectionName() == "[int data]" && sect.HasEndSection());
                            if (section != null)
                            {
                                int currentLen = 0;
                                bool success = false;
                                for (int i = 3; i < section.Children.Count - 1; i++)
                                {
                                    currentLen++;
                                    if (currentLen == 1)
                                    {
                                        var data = section.Children[i].Item;
                                        if (data.Type == ScriptType.Int)
                                        {
                                            var olitemCode = data.Data;
                                            bool isEqu = equOlDic.ContainsKey(olitemCode);

                                            if (!newItemCodeDIc.TryGetValue(olitemCode, out int newItemCode))
                                            {
                                                //生成一个新的ID 它不能和stackable 或equ重复
                                                newItemCode = new Random(Guid.NewGuid().GetHashCode()).Next(0, equOlDic.Count + 1000);
                                                while (stackableOlDic.ContainsKey(newItemCode) || equOlDic.ContainsKey(newItemCode))
                                                {
                                                    newItemCode = new Random(Guid.NewGuid().GetHashCode()).Next(0, equOlDic.Count + 10000);
                                                }
                                                newItemCode = RandomCloneEquFile(isEqu ? equNewTable : stackableNewTable, isEqu ? equOlDic : stackableOlDic, olitemCode, newItemCode, isEqu, true);
                                                //newItemCodeDIc 缓存新生成的ID
                                                if (newItemCode != -1)
                                                {
                                                    newItemCodeDIc.Add(olitemCode, newItemCode);
                                                }
                                            }

                                            //这些装备ID可能不存在 当不存在时则不替换！
                                            if (newItemCode != -1)
                                            {
                                                data.Data = newItemCode;
                                                if (!success)
                                                {
                                                    success = true;
                                                }
                                            }
                                        }
                                    }
                                    else if (currentLen == 3)
                                    {
                                        currentLen = 0;
                                    }
                                }
                                if (success)
                                {
                                    Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                                }
                            }
                        }
                    }
                }
            }

            if (equNewTable.Count > 0)
            {
                Insertlst(equLstFilePath, equNewTable);
            }
            if (stackableNewTable.Count > 0)
            {
                Insertlst(stackableLstFilePath, stackableNewTable);
            }
            return re;
        }

        /// <summary>
        /// 设置设计图产出数量为1-2000随机 产出的物品也克隆为假物品
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> SetPackageOutput()
        {
            string equLstFilePath = "equipment/equipment.lst";
            string stackableLstFilePath = "stackable/stackable.lst";
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V110_NOW)
            {
                equLstFilePath = "list/equipment.lst";
                stackableLstFilePath = "list/stackable.lst";
            }
            
            //先拿到equ的lst数据
            var lstTabResult = Pvf.GetLstDicTable(equLstFilePath);
            if (lstTabResult.IsError)
            {
                return new ResultData();
            }
            var equOlDic = lstTabResult.Data;
            var stackableLstResult = Pvf.GetLstDicTable(stackableLstFilePath);
            if (lstTabResult.IsError) return new ResultData();
            var stackableOlDic = stackableLstResult.Data;

            Dictionary<int, string> stackableNewTable = new Dictionary<int, string>();

            Dictionary<int, string> equNewTable = new Dictionary<int, string>();

            //缓存新增的ID 避免重复增加 <旧的ID,新的ID>
            Dictionary<int, int> newItemCodeDIc = new Dictionary<int, int>();
            //准备完毕开始加雷

            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                ScriptContent = "[stackable type]\r\n\t`[recipe]`",
                SearchFolder = "stackable",
                Type = SearchType.ScriptContent,
                ScriptContentSearchMode = SearchModel.Enums.ScriptContentSearchMode.二进制
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }

            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var section = scriptFileParserNew.Sections.FirstOrDefault(it => it is PvfSection sect && sect.GetSectionName() == "[int data]" && sect.HasEndSection());
                            if (section != null && section.Children.Count > 5)
                            {
                                var lastSection = section.Children[section.Children.Count - 2];
                                if (lastSection.Item.Type == ScriptType.Int && lastSection.Item.Data != 0)
                                {
                                    //最后一个值为0才是常规图纸 忽略非常规图纸！
                                    continue;
                                }

                                //设置产出数量为随机1-2000
                                section.Children[section.Children.Count - 3].Item.Data = new Random(Guid.NewGuid().GetHashCode()).Next(1, 2000);

                                //为产出物品随机克隆
                                var itemSection = section.Children[section.Children.Count - 4];
                                var olitemCode = itemSection.Item.Data;
                                bool isEqu = equOlDic.ContainsKey(olitemCode);
                                if (!newItemCodeDIc.TryGetValue(olitemCode, out int newItemCode))
                                {
                                    //生成一个新的ID 它不能和stackable 或equ重复
                                    newItemCode = new Random(Guid.NewGuid().GetHashCode()).Next(0, equOlDic.Count + 1000);
                                    while (stackableOlDic.ContainsKey(newItemCode) || equOlDic.ContainsKey(newItemCode))
                                    {
                                        newItemCode = new Random(Guid.NewGuid().GetHashCode()).Next(0, equOlDic.Count + 10000);
                                    }
                                    newItemCode = RandomCloneEquFile(isEqu ? equNewTable : stackableNewTable, isEqu ? equOlDic : stackableOlDic, olitemCode, newItemCode, isEqu, true);
                                    //newItemCodeDIc 缓存新生成的ID
                                    if (newItemCode != -1)
                                    {
                                        newItemCodeDIc.Add(olitemCode, newItemCode);
                                    }
                                }

                                //这些装备ID可能不存在 当不存在时则不替换！
                                if (newItemCode != -1)
                                {
                                    itemSection.Item.Data = newItemCode;
                                }
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            if (equNewTable.Count > 0)
            {
                Insertlst(equLstFilePath, equNewTable);
            }
            if (stackableNewTable.Count > 0)
            {
                Insertlst(stackableLstFilePath, stackableNewTable);
            }
            return re;
        }

        private void Insertlst(string filePath, Dictionary<int, string> newLst)
        {
            //写入后再将这些文件写入到lst
            var lstFile = Pvf.GetFile(filePath);
            if (lstFile == null)
            {
                //如果文件不存在则添加
                var file = new PvfFile(filePath);
                Pvf.InitFileEntity(file);
                Pvf.FileList.Add(filePath, file);
                AppSetting.Instance.GetIlogger()?.TreeListAddFiles(new Collections.Pooled.PooledList<string>() { filePath });
            }
            string lstText = Pvf.GetFileText(filePath);
            List<string> list = lstText.Split("\r\n").ToList();
            var headerLen = $"{lstFile.FilePathHeader}/".Length;

            foreach (var item in newLst)
            {
                var index = new Random(Guid.NewGuid().GetHashCode()).Next(0, list.Count - 1);
                list.Insert(index, $"{item.Key}\t`{item.Value.Substring(headerLen, item.Value.Length - headerLen)}`");
            }
            Pvf.SaveFileText(filePath, "#PVF_File\r\n" + string.Join("\r\n", list));
        }

        /// <summary>
        /// 随机克隆一个 名称一样的 假装备
        /// </summary>
        /// <param name="newDic"></param>
        /// <param name="olDic"></param>
        /// <param name="itemCode"></param>
        /// <returns>返回装备ID</returns>
        private int RandomCloneEquFile(Dictionary<int, string> newDic, Dictionary<int, LstItem> olDic, int itemCode, int newItemCode, bool isEqu, bool completeCloneFile)
        {
            string olFilePsth;
            if (!olDic.TryGetValue(itemCode, out var lstitemData) || lstitemData == null)
            {
                return -1;
            }
            olFilePsth = lstitemData.FullPath;
            var olFile = Pvf.GetFile(olFilePsth);
            if (olFile == null)
            {
                //原文件不存在则不克隆
                return -1;
            }
            var itemName = Pvf.GetItemName(olFilePsth);

            string ex = isEqu ? ".equ" : ".stk";
            string newFilePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(olFilePsth), $"{newItemCode}{ex}").Replace("\\", "/");
            var numNamePlus = 0;
            while (Pvf.FileAny(newFilePath))
            {
                numNamePlus++;
                newFilePath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(olFilePsth), $"{newItemCode}_{numNamePlus}{ex}").Replace("\\", "/"); ;
            }
            olDic.Add(newItemCode, null);
            //是否完整克隆
            if (completeCloneFile)
            {
                var newFIle = (PvfFile)olFile.Clone();
                newFIle.Rename(newFilePath);
                Pvf.InitFileEntity(newFIle);
                Pvf.FileList.Add(newFilePath, newFIle);
            }
            else
            {
                var file = new PvfFile(newFilePath);
                Pvf.InitFileEntity(file);
                Pvf.FileList.Add(newFilePath, file);
                //获取旧装备的品级

                int rarity = 0;
                if (olFile != null)
                {
                    olFile.GetRarity(Pvf, out rarity);
                }
                Pvf.SaveFileText(newFilePath, $"#PVF_File\r\n[name]\r\n`{itemName}`\r\n[rarity]\r\n{rarity}");
            }

            newDic.Add(newItemCode, newFilePath);
            return newItemCode;
        }

        #endregion Stk

        #region n_quest

        /// <summary>
        /// 设置任务文件的 [/monster reward item]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> ClearQuestMonsterRewardItem()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/monster reward item]",
                SearchFolder = "n_quest",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        //若该文档内不存在：[dungeon info] 则不清空
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0 && scriptFileParserNew.Sections.Any(it => it is PvfSection && it.GetSectionName() == "[dungeon info]" && it.HasEndSection()))
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[monster reward item]" && it.HasEndSection());
                            if (sections != null)
                            {
                                foreach (var section in sections)
                                {
                                    if (section.Children.Count >= 3)
                                    {
                                        //Count-几 待验证
                                        section.Children.RemoveRange(1, section.Children.Count - 2);
                                    }
                                }
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 删除任务文件的 ：[clear reward item]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> DeleteQuestClearRewardItem()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/clear reward item]",
                SearchFolder = "n_quest",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[clear reward item]" && it.HasEndSection());
                            if (sections != null)
                            {
                                this.ClearSectionContent(sections, "[clear reward item]", true);
                                //scriptFileParserNew.Sections.RemoveRangeIfContains(sections.ToArray());
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 删除任务文件的 ：[enemy reward item]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> DeleteQuestEnemyRewardItem()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/enemy reward item]",
                SearchFolder = "n_quest",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[enemy reward item]" && it.HasEndSection());
                            if (sections != null)
                            {
                                scriptFileParserNew.Sections.RemoveRangeIfContains(sections.ToArray());
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        #endregion n_quest

        #region map

        /// <summary>
        /// 删除地图文件的：[dungeon]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> DeleteMapDungeon()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/dungeon]",
                SearchFolder = "map",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[dungeon]" && it.HasEndSection());
                            if (sections != null)
                            {
                                foreach (var section in sections)
                                {
                                    if (section.Children.Count >= 3)
                                    {
                                        //Count-几 待验证
                                        section.Children.RemoveRange(1, section.Children.Count - 2);
                                    }
                                }
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 设置地图文件的 [monster] 代码为1
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> SetMapMonsterCode1()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/monster]",
                SearchFolder = "map",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[monster]" && it.HasEndSection());
                            if (sections != null)
                            {
                                foreach (var item in sections)
                                {
                                    if (item.Children == null || !item.Children.Any())
                                    {
                                        continue;
                                    }
                                    int currentLen = 0;
                                    for (int i = 1; i < item.Children.Count - 2; i++)
                                    {
                                        currentLen++;
                                        var data = item.Children[i];
                                        if (currentLen == 1 && data.Item.Type == ScriptType.Int)
                                        {
                                            data.Item.Data = 1;
                                        }

                                        if (currentLen == 10)
                                        {
                                            currentLen = 0;
                                        }
                                    }
                                }

                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 设置地图文件的 [ai character] 代码为随机ApcId
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> SetMapAiCharacterCodeRandomApcId()
        {
            ResultData re = new ResultData();
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/ai character]",
                SearchFolder = "map",
                Type = SearchType.Strings
            }, this.Pvf);
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            int characId = 0;
            //从 apc列表中随机拉取一个ID来写入
            if (this.Pvf.ListFileTable.CodeDic.TryGetValue("aicharacter", out var val))
            {
                if (val != null && val.Count > 0)
                {
                    //随机取出一个APC ID
                    characId = val.Keys.OrderBy(u => Guid.NewGuid()).First();
                }
                else
                {
                    return re;
                }
            }
            else
            {
                return re;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections.Where(it => it is PvfSection setion && setion.GetSectionName() == "[ai character]" && it.HasEndSection());
                            if (sections != null)
                            {
                                foreach (var item in sections)
                                {
                                    if (item.Children == null || !item.Children.Any())
                                    {
                                        continue;
                                    }
                                    int currentLen = 0;
                                    for (int i = 1; i < item.Children.Count - 2; i++)
                                    {
                                        currentLen++;
                                        var data = item.Children[i];
                                        if (currentLen == 1 && data.Item.Type == ScriptType.Int)
                                        {
                                            data.Item.Data = characId;
                                        }

                                        if (currentLen == 8)
                                        {
                                            currentLen = 0;
                                        }
                                    }
                                }

                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return re;
        }

        #endregion map

        #region 抽奖机

        /// <summary>
        /// 抽奖机文件列表
        /// </summary>
        private HashSet<string> PcroomFileList
        {
            get
            {
                return new()
                {
                    "etc/pcroom.vm",
                    "etc/pcroom3.vm",
                    "etc/pcroom4.vm",
                };
            }
        }

        /// <summary>
        /// 设置抽奖机的概率为1000
        /// </summary>
        /// <returns></returns>
        private Task<ResultData> SetLotteryRate1000()
        {
            foreach (var filePath in PcroomFileList)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            var sections = scriptFileParserNew.Sections[0].Children.Where(it => it is PvfSection setion && setion.GetSectionName() == "[output]");
                            if (sections != null)
                            {
                                foreach (var item in sections)
                                {
                                    if (item.Children == null || !item.Children.Any())
                                    {
                                        continue;
                                    }
                                    int currentLen = 0;
                                    for (int i = 1; i < item.Children.Count - 2; i++)
                                    {
                                        currentLen++;
                                        var data = item.Children[i];
                                        if (currentLen == 2 && data.Item.Type == ScriptType.Int)
                                        {
                                            data.Item.Data = 1000;
                                        }

                                        if (currentLen == 4)
                                        {
                                            currentLen = 0;
                                        }
                                    }
                                }

                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return Task.FromResult(new ResultData());
        }

        #endregion 抽奖机

        #region mob

        /// <summary>
        /// 设置 mob文件的：[item] [common champion drop item]
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> DeleteMobItem()
        {
            //Delete Mob File
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/item]",
                SearchFolder = "monster",
                Type = SearchType.Strings
            }, this.Pvf);

            //get search result
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            if (DeleteSection(scriptFileParserNew.Sections, "[item]", true))
                            {
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return new ResultData();
        }

        //删除 .mob文件的 [common champion drop item]
        private async Task<ResultData> DeleteMobCommonChampionDropItem()
        {
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = "[/common champion drop item]",
                SearchFolder = "monster",
                Type = SearchType.Strings
            }, this.Pvf);

            //get search result
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            if (DeleteSection(scriptFileParserNew.Sections, "[common champion drop item]", true))
                            {
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return new ResultData();
        }

        #endregion mob

        #region ETC

        /// <summary>
        /// 清空etc/chn_server_limititemusageinfo.etc 文件内的：[refill item]
        /// </summary>
        private Task<ResultData> ClearEtcRefillItem()
        {
            ResultData re = new ResultData();
            if (Pvf.FileList.TryGetValue("etc/chn_server_limititemusageinfo.etc", out var file))
            {
                if (file != null)
                {
                    ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                    scriptFileParserNew.PraseStructureMain();
                    if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                    {
                        ClearSectionContent(scriptFileParserNew.Sections, "[refill item]", true);
                        Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                    }
                }
            }
            return Task.FromResult(re);
        }

        #endregion ETC

        #region dgn

        /// <summary>
        /// 删除副本文件的：[map specification]
        /// </summary>
        private async Task<ResultData> DeleteDungeonMapSpecification()
        {
            var status = await DeleteSection("[/map specification]", "dungeon", "[map specification]"); if (status.IsError) return status;
            status = await DeleteSection("[/special passive object item]", "dungeon", "[special passive object item]"); if (status.IsError) return status;
            status = await DeleteSection("[/start map]", "dungeon", "[start map]"); if (status.IsError) return status;
            status = await DeleteSection("[/boss map]", "dungeon", "[boss map]"); if (status.IsError) return status;
            return new ResultData();
        }

        #endregion dgn

        private async Task<ResultData> DeleteSection(string searchkeyword, string searchFolder, string sectionName, bool hasEndSection = true)
        {
            SearchService search = new SearchService(new SearchConfig()
            {
                Keyword = searchkeyword,
                SearchFolder = searchFolder,
                Type = SearchType.Strings
            }, this.Pvf);

            //get search result
            var searchResult = await search.Search();
            if (searchResult.IsError)
            {
                return searchResult;
            }
            foreach (var filePath in searchResult.Data)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    if (file != null)
                    {
                        ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
                        scriptFileParserNew.PraseStructureMain();
                        if (scriptFileParserNew.Sections != null && scriptFileParserNew.Sections.Count > 0)
                        {
                            if (DeleteSection(scriptFileParserNew.Sections, sectionName, hasEndSection))
                            {
                                Pvf.SaveFileText(file, scriptFileParserNew.GetText());
                            }
                        }
                    }
                }
            }
            return new ResultData();
        }

        private bool DeleteSection(IList<SectionBase> sections, string sectionName, bool hasEndSection)
        {
            if (sections == null) return false;
            var list = sections.Where(it => it is PvfSection section && section.GetSectionName() == sectionName && section.HasEndSection() == hasEndSection);
            bool success = false;
            if (list != null)
            {
                sections.RemoveRangeIfContains(list.ToArray());
                success = true;
            }
            return success;
        }

        private bool ClearSectionContent(IEnumerable<SectionBase> sections, string sectionName, bool hasEndSection)
        {
            if (sections == null) return false;
            var list = sections.Where(it => it is PvfSection section && section.GetSectionName() == sectionName && section.HasEndSection() == hasEndSection);
            bool success = false;
            if (list != null)
            {
                foreach (var item in list)
                {
                    if (item.Children != null && item.Children.Count >= 3)
                    {
                        item.Children.RemoveRange(1, item.Children.Count - 2);
                        success = true;
                    }
                }
            }
            return success;
        }

        public override Task<ResultData> Start()
        {
            return null;
        }
    }
}