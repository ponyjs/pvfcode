using DevExpress.Mvvm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode
{
    /// <summary>
    /// Pvf客户端发布选项
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class PvfReleaseClientOptions : ViewModelBase
    {
        // 设置掉落文件为空白 SetDropFileNull
        public bool SetDropFileBlank
        {
            get { return GetProperty(() => SetDropFileBlank); }
            set { SetProperty(() => SetDropFileBlank, value); }
        }

        //删除装备文件的：[creation rate] DeleteEquFileCreationRateSection
        public bool DeleteEquCreationRate
        {
            get { return GetProperty(() => DeleteEquCreationRate); }
            set { SetProperty(() => DeleteEquCreationRate, value); }
        }

        //礼包文件添加炸弹 SetPackageFile
        public bool AddGiftBomb
        {
            get { return GetProperty(() => AddGiftBomb); }
            set { SetProperty(() => AddGiftBomb, value); }
        }

        //清空任务文件： [/monster reward item]  SetQuestMonsterRewardItem
        public bool ClearQuestMonsterRewardItem
        {
            get { return GetProperty(() => ClearQuestMonsterRewardItem); }
            set { SetProperty(() => ClearQuestMonsterRewardItem, value); }
        }

        // 删除任务文件的 ：[clear reward item] DeleteNquestClearRewardItem
        public bool DeleteQuestClearRewardItem
        {
            get { return GetProperty(() => DeleteQuestClearRewardItem); }
            set { SetProperty(() => DeleteQuestClearRewardItem, value); }
        }

        // 删除任务文件的 ：[enemy reward item] DeleteNquestEnemyRewardItem
        public bool DeleteQuestEnemyRewardItem
        {
            get { return GetProperty(() => DeleteQuestEnemyRewardItem); }
            set { SetProperty(() => DeleteQuestEnemyRewardItem, value); }
        }

        // 删除地图文件的：[dungeon] DeleteMapDungeon
        public bool DeleteMapDungeon
        {
            get { return GetProperty(() => DeleteMapDungeon); }
            set { SetProperty(() => DeleteMapDungeon, value); }
        }

        // 设置地图文件的 [monster] 代码为1 SetMapMonsterCode1
        public bool SetMapMonsterCode1
        {
            get { return GetProperty(() => SetMapMonsterCode1); }
            set { SetProperty(() => SetMapMonsterCode1, value); }
        }

        // 设置地图文件的 [ai character] 代码为随机ApcId
        public bool SetMapAiCharacterCodeRandomApcId
        {
            get { return GetProperty(() => SetMapAiCharacterCodeRandomApcId); }
            set { SetProperty(() => SetMapAiCharacterCodeRandomApcId, value); }
        }

        // 设置抽奖机的概率为1000
        public bool SetLotteryRate1000
        {
            get { return GetProperty(() => SetLotteryRate1000); }
            set { SetProperty(() => SetLotteryRate1000, value); }
        }

        //删除 .mob文件的 [common champion drop item]
        public bool DeleteMobCommonChampionDropItem
        {
            get { return GetProperty(() => DeleteMobCommonChampionDropItem); }
            set { SetProperty(() => DeleteMobCommonChampionDropItem, value); }
        }

        //删除 .mob文件的：[item]
        public bool DeleteMobItem
        {
            get { return GetProperty(() => DeleteMobItem); }
            set { SetProperty(() => DeleteMobItem, value); }
        }

        //删除设计图内的 [success rate] [maintain ability] [broadcast type] [fail output]
        public bool DeletePackageSections
        {
            get { return GetProperty(() => DeletePackageSections); }
            set { SetProperty(() => DeletePackageSections, value); }
        }

        // 将魔盒文件的：[random list]替换成一个无色小晶块
        public bool ReplaceMoboxRandomList
        {
            get { return GetProperty(() => ReplaceMoboxRandomList); }
            set { SetProperty(() => ReplaceMoboxRandomList, value); }
        }

        // 删除宠物蛋的：[output index]
        public bool DeletePetEggOutputIndex
        {
            get { return GetProperty(() => DeletePetEggOutputIndex); }
            set { SetProperty(() => DeletePetEggOutputIndex, value); }
        }

        // 清空etc/chn_server_limititemusageinfo.etc 文件内的：[refill item]
        public bool ClearEtcRefillItem
        {
            get { return GetProperty(() => ClearEtcRefillItem); }
            set { SetProperty(() => ClearEtcRefillItem, value); }
        }

        // 删除副本文件的：[map specification] [special passive object item] [start map] [boss map]
        public bool DeleteDungeonMapSpecification
        {
            get { return GetProperty(() => DeleteDungeonMapSpecification); }
            set { SetProperty(() => DeleteDungeonMapSpecification, value); }
        }

        //混淆袖珍罐内的真假装备
        public bool ConfusePetCanItem
        {
            get { return GetProperty(() => ConfusePetCanItem); }
            set { SetProperty(() => ConfusePetCanItem, value); }
        }

        // 设置装备文件的 [emancipate] 内的 	[output]下物品ID为无色小晶块
        public bool SetEquEmancipateOutput
        {
            get { return GetProperty(() => SetEquEmancipateOutput); }
            set { SetProperty(() => SetEquEmancipateOutput, value); }
        }

        // 设置设计图产出数量为1-2000随机 产出的物品也混淆为随机真假装备
        public bool SetPackageOutput
        {
            get { return GetProperty(() => SetPackageOutput); }
            set { SetProperty(() => SetPackageOutput, value); }
        }

        public void Select(bool value)
        {
            // 设置所有变量的值
            SetDropFileBlank = value;
            DeleteEquCreationRate = value;
            AddGiftBomb = value;
            ClearQuestMonsterRewardItem = value;
            DeleteQuestClearRewardItem = value;
            DeleteQuestEnemyRewardItem = value;
            DeleteMapDungeon = value;
            SetMapMonsterCode1 = value;
            SetMapAiCharacterCodeRandomApcId = value;
            SetLotteryRate1000 = value;
            DeleteMobCommonChampionDropItem = value;
            DeleteMobItem = value;
            DeletePackageSections = value;
            ReplaceMoboxRandomList = value;
            DeletePetEggOutputIndex = value;
            ClearEtcRefillItem = value;
            DeleteDungeonMapSpecification = value;
            ConfusePetCanItem = value;
            SetEquEmancipateOutput = value;
            SetPackageOutput = value;
        }
    }
}