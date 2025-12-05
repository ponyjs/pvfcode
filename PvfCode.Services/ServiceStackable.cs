using PvfCode.Services.PreviewPvfFileFolder.Stackable;
using PvfCode.Services.PreviewPvfFileFolder.Stackable.Models;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utools;
using WinCopies;
using WinCopies.Util;
using static PvfCode.Services.PreviewPvfFileFolder.Stackable.Models.BoosterInfo;

namespace PvfCode.Services
{
    public class ServiceStackable
    {
        private readonly PvfGroup Pvf;
        private readonly PvfFile File;
        public readonly ScriptFileParserNew ScriptParserNew;

        public ServiceStackable(PvfGroup pvf, PvfFile file)
        {
            this.Pvf = pvf;
            this.File = file;
            ScriptParserNew = new ScriptFileParserNew(file, pvf);
            ScriptParserNew.PraseStructureMain();
        }

        private bool CheckFile()
        {
            if (this.File == null || this.File.Data == null || this.File.DataLen < 7 || ScriptParserNew.Sections == null || ScriptParserNew.Sections.Count == 0) return false;
            return true;
        }

        public bool GetBoosterInfo(out BoosterInfo? boosterInfo)
        {
            boosterInfo = null;
            if (!CheckFile()) return false;
            var booserSection = this.ScriptParserNew.Sections.Where(it => it.GetSectionName() == "[booster info]").FirstOrDefault();
            if (booserSection == null || booserSection.Children.Count == 0) return false;
            boosterInfo = new BoosterInfo(this.Pvf, this.File);
            var logger = AppSetting.Instance.GetIlogger();
            StringBuilder err = new StringBuilder();
            for (int i = 1; i < booserSection.Children.Count - 1; i++)
            {
                var section = booserSection.Children[i];
                if (section is PvfSection)
                {
                    if (!BoosterInfo.StrConvertBoosterType(section.GetSectionName(), out var type))
                    {
                        err.AppendLine($"无法识别的 [booster info] 子类型：{section.GetSectionName()} file://{this.File.FileName}");
                        continue;
                    }
                    if (section.Children.Count < 5)
                    {
                        err.AppendLine($"数据格式错误：{section.GetSectionName()} file://{this.File.FileName}");
                    }
                    bool status = false;
                    string? errmess = null;
                    BoosterInfoItemRoot? result = null;
                    switch (type.Value)
                    {
                        case BoosterType.Special_Avatar:
                            status = Special_Avatar.Create(type.Value, section.Children.GetRange(1, section.HasEndSection() ? section.Children.Count - 2 : section.Children.Count - 1), out result, out errmess);
                            break;

                        case BoosterType.Avatar:
                            status = Avatar.Create(type.Value, section.Children.GetRange(1, section.HasEndSection() ? section.Children.Count - 2 : section.Children.Count - 1), out result, out errmess);
                            break;

                        default:
                            status = BoosterInfoItemBase.Create(type.Value, section.Children.GetRange(1, section.HasEndSection() ? section.Children.Count - 2 : section.Children.Count - 1), out result, out errmess);
                            break;
                    }
                    if (status)
                    {
                        if (result != null)
                        {
                            boosterInfo.Items.Add(result);
                        }
                    }
                    else
                    {
                        err.AppendLine($"数据错误：{section.GetSectionName()} file://{this.File.FileName}  {errmess}");
                    }
                }
                else
                {
                    err.AppendLine($"[booster info] 标签内不支持非标签直接内容 file://{this.File.FileName}");
                }
            }

            if (err.Length > 0)
            {
                logger.Error(err.ToString());
            }

            return boosterInfo.Items.Count > 0;
        }

        public bool GetBoosterInfoBytes()
        {
            return false;
        }

        public bool FindSectionIndex(int sectionId, out int indexOut)
        {
            indexOut = -1;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < this.File.DataLen - 4; index += 5)
            {
                if (this.File.Data[index] == 5)
                {
                    if (BitConverter.ToInt32(this.File.Data, index + 1) == sectionId)
                    {
                        indexOut = index;
                        return true;
                    }
                }
            }
            return false;
        }

        public bool GetRecipe(out RecipeViewModel? recipe)
        {
            recipe = null;
            if (!CheckFile()) return false;
            var recipeSection = this.ScriptParserNew.Sections.Where(it => it.GetSectionName() == "[int data]").FirstOrDefault();
            if (recipeSection == null || recipeSection.Children.Count == 0) return false;
            ScriptParserNew.GetSectionIntArray(recipeSection, out var arr);
            var status = RecipeViewModel.Create(arr, this.Pvf);
            if (status.IsError)
            {
                AppSetting.Instance.GetIlogger()?.Error($"设计图文件：{this.File.FileName} " + status.Msg);
                return false;
            }
            recipe = status.Data;
            return true;
        }

        //方法 获取卡片数据
        public bool GetEnchantCardInfo(out EnchantCardInfo? card)
        {
            var logger = AppSetting.Instance.GetIlogger();
            card = null;
            if (!CheckFile()) return false;
            //获取[int data] 数据 长度为2 0=背景img索引 1=怪物ID
            var intDataSection = this.ScriptParserNew.Sections.Where(it => it.GetSectionName() == "[int data]").FirstOrDefault();
            if (intDataSection == null || intDataSection.Children.Count == 0) return false;
            ScriptParserNew.GetSectionIntArray(intDataSection, out var arr);
            if (arr.Count == 1)
            {
                arr.Add(0);
            }
            if (arr.Count != 2)
            {
                logger.Error($"附魔卡片数据错误 [int data] 长度不等于2 file://{this.File.FileName}");
                return false;
            }
            card = new EnchantCardInfo(this.File, this.Pvf, this.ScriptParserNew);
            card.BackImgIndex = arr[0];
            card.MonsterId = arr[1];
            //获取 [string data] 数据 0=卡片背景Img路径 后面的全是可附魔部位 都是字符串类型
            var stringDataSection = this.ScriptParserNew.Sections.Where(it => it.GetSectionName() == "[string data]").FirstOrDefault();
            if (stringDataSection == null || stringDataSection.Children.Count == 0)
            {
                logger.Error($"附魔卡片数据错误 [string data] 长度不能为0");
                return false;
            }
            ScriptParserNew.GetSectionStringArray(stringDataSection, out var arr2);
            if (arr2.Count < 1)
            {
                logger.Error($"附魔卡片数据错误 [string data] 长度不能为0");
                return false;
            }
            card.BackImgPath = arr2[0];
            if (arr2.Count > 1)
            {
                card.EquipParts = arr2.GetRange(1, arr2.Count - 1);
            }

            //card.Init();
            return true;
        }

        /// <summary>
        /// 获取时装礼包数据
        /// </summary>
        public bool GetUsable_cera_package(out Usable_cera_package? usable_cera_package)
        {
            var logger = AppSetting.Instance.GetIlogger();
            usable_cera_package = null;
            if (!CheckFile()) return false;
            var intDataSection = this.ScriptParserNew.Sections.Where(it => it.GetSectionName() == "[package data]").FirstOrDefault();
            if (intDataSection == null || intDataSection.Children.Count == 0) return false;
            ScriptParserNew.GetSectionIntArray(intDataSection, out var arr);
            if (arr?.Any() != true)
            {
                //logger.Error($"时装礼包数据错误 [package data] 礼包内数据不能为空 file://{this.File.FileName}");
                return false;
            }
            usable_cera_package = new Usable_cera_package(arr, this.File, this.Pvf);
            return true;
        }
    }
}