using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.Xpf.Editors;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using static System.Windows.Forms.AxHost;

namespace PvfCode.Services.PreviewPvfFileFolder.Stackable
{
    /// <summary>
    /// 附魔卡片
    /// </summary>
    public class EnchantCardInfo : ViewModelBase
    {
        public ImageSource BackImageSource
        {
            get { return GetProperty(() => BackImageSource); }
            set { SetProperty(() => BackImageSource, value); }
        }

        public EnchantCardInfoLevelIconInfo LevelImgLeft
        {
            get { return GetProperty(() => LevelImgLeft); }
            set { SetProperty(() => LevelImgLeft, value); }
        }

        public EnchantCardInfoLevelIconInfo LevelImgRight
        {
            get { return GetProperty(() => LevelImgRight); }
            set { SetProperty(() => LevelImgRight, value); }
        }

        //背景图 Image路径
        public string BackImgPath { get; set; }

        //背景图 Image索引
        public int BackImgIndex { get; set; }

        //装备可用部位 字符串集合
        public List<string> EquipParts { get; set; }

        public string? EquipPartsText
        {
            get
            {
                if (EquipParts == null || EquipParts.Count == 0) return null;
                List<string> arr = new List<string>();
                foreach (var item in EquipParts)
                {
                    if (PvfFileHelper.StrConvertEquipmentType(item, out var type))
                    {
                        if (type != null)
                        {
                            arr.Add(type.ToString());
                        }
                        else
                        {
                            arr.Add("未识别");
                        }
                    }
                    else
                    {
                        arr.Add("未识别");
                    }
                }
                return string.Join("，", arr);
            }
        }

        public int MonsterLevelMini
        {
            get { return GetProperty(() => MonsterLevelMini); }
            set { SetProperty(() => MonsterLevelMini, value); }
        }
        public int MonsterLevelMax
        {
            get { return GetProperty(() => MonsterLevelMini); }
            set { SetProperty(() => MonsterLevelMini, value); }
        }

        //怪物ID
        public int MonsterId { get; set; }

        //附魔属性 [enchant]
        public string EnchantPropertiesString
        {
            get { return GetProperty(() => EnchantPropertiesString); }
            set { SetProperty(() => EnchantPropertiesString, value); }
        }

        /// <summary>
        /// 怪物类别
        /// </summary>
        public MonsterCategoryType? MonsterType { get; set; }

        public ImageSource? MonsterTypeImageSource
        {
            get
            {
                if (MonsterType != null && ImagePack2Service.Instance.MonsterTypeIcons != null && ImagePack2Service.Instance.MonsterTypeIcons.TryGetValue(this.MonsterType.Value, out var img))
                {
                    return img;
                }
                return null;
            }
        }

        //怪物等级是否大于9
        public bool IsMonsterLevelMaxMoreThan9
        {
            get => MonsterLevelMini > 9;
        }

        public string? EquBlueAttributes
        {
            get
            {
                if (ScriptFileParser.Sections != null)
                {
                    var section = ScriptFileParser.Sections.Where(it => it.GetSectionName() == "[enchant]").FirstOrDefault();
                    if (section == null) return null;

                    string? white = PvfFilePreviewHelper.GetEquWhiteAttributes(this.ScriptFileParser, section.Children, this.Pvf);
                    string? blue = PvfFilePreviewHelper.EquBlueAttributes(this.ScriptFileParser, section.Children, this.Pvf);
                    if (this.File.GetNameText(this.Pvf, "[stat desc]", out var stat_desc))
                    {
                        if (!string.IsNullOrEmpty(stat_desc))
                        {
                            stat_desc = stat_desc.Replace("\\n", "");
                        }
                    }
           
                    return white + blue+ stat_desc;
                }
                return null;
            }
        }

        private readonly PvfFile File;
        private readonly PvfGroup Pvf;
        private readonly ScriptFileParserNew ScriptFileParser;

        public EnchantCardInfo(PvfFile file, PvfGroup pvf, ScriptFileParserNew scriptFileParserNew)
        {
            this.File = file;
            this.Pvf = pvf;
            ScriptFileParser = scriptFileParserNew;
            //Init();
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        [Command]
        public async void OnLoaded()
        {
            IsLoading = true;
            await Task.Run(Init);
            IsLoading = false;
        }

        //初始化
        public void Init()
        {
            var logger = AppSetting.Instance.GetIlogger();
            //查找背景图
            if (BackImgPath != null)
            {
                var imageStatus = ImagePack2Service.Instance.GetImage(this.BackImgPath.ToLower(), BackImgIndex);
                if (imageStatus.IsError || imageStatus.Data == null)
                {
                    logger.Error($"在NPK中找不到卡片背景图：{this.BackImgPath},{this.BackImgIndex}");
                }
                else
                {
                    this.BackImageSource = imageStatus.Data;
                    BackImageSource.Freeze();
                }
            }
            //获取怪物文件
            var monsterFilePath = this.Pvf.ListFileTable.ItemCodeConvertFilePath("monster", this.MonsterId);
            if (monsterFilePath == null || !Pvf.FileList.TryGetValue(monsterFilePath, out var monsterFile) || monsterFile == null)
            {
                logger.Error($"找不到卡片怪物文件 ID：{MonsterId}");
            }
            else
            {
                //获取怪物类别
                if (monsterFile.GetMonsterType(this.Pvf, out var monsterType))
                {
                    this.MonsterType = monsterType;
                    this.RaisePropertyChanged(nameof(MonsterTypeImageSource));
                }
                if (monsterFile.GetSectionIntArray(this.Pvf, "[level]", out var levelInfos) && levelInfos.Count == 2)
                {
                    this.MonsterLevelMini = levelInfos[0];
                    this.MonsterLevelMax = levelInfos[1];
                    //查找等级NPK
                    this.File.GetRarity(this.Pvf, out RarityType? RarityType);
                    if (RarityType == null)
                    {
                        RarityType = PvfCode.Models.Pvf.Enums.RarityType.普通;
                    }
                    var imgKeyValue = ImagePack2Service.Instance.GetEnchantCardInfoLevelIcon(MonsterLevelMini, RarityType.Value);
                    if (imgKeyValue != null)
                    {
                        this.LevelImgLeft = imgKeyValue.Value.Key;
                        this.LevelImgRight = imgKeyValue.Value.Value;
                    }
                    this.RaisePropertyChanged(nameof(IsMonsterLevelMaxMoreThan9));
                }
            }
        }
    }

    public class EnchantCardInfoLevelIconInfo
    {
        public ImageSource ImageSource { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        public EnchantCardInfoLevelIconInfo(ImageSource imageSource, int width, int height)
        {
            this.ImageSource = imageSource;
            this.Width = width;
            this.Height = height;
        }
    }
}