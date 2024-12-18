using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Pvf.Enums.Stackable;
using PvfCode.Services.PreviewPvfFileFolder.Stackable.Models;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Services.PreviewPvfFileFolder.Stackable
{
    /// <summary>
    /// 道具默认类型
    /// </summary>
    public class StackablePreviewBase : StackableOrEquPreviewBase
    {
        private ServiceStackable Service;

        public StackableType? StackableType
        {
            get
            {
                return this.File.GetStackableType(this.Pvf, out var type) ? type : null;
            }
        }

        /// <summary>
        /// 将道具类型转换为游戏内实际显示的文字
        /// </summary>
        /// <returns></returns>
        public string? StackableTypeToGameText
        {
            get
            {
                if (StackableType == null) return null;

                switch (this.StackableType.Value)
                {
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_炼金控偶_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_附魔卡片_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_2:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_3:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_4:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_5:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_7:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_8:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_10:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_无特殊_11:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_自动售卖机使用券_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_自动售卖机使用券_1:
                        return "材料";

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.徽章_镶嵌使用_0:
                        return "装扮徽章";

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.任务品_都是任务品无特殊作用_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.任务品_都是任务品无特殊作用_2:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.任务品_都是任务品无特殊作用_3:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.任务品_都是任务品无特殊作用_5:
                        return "任务";

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_杂七杂八_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_装备类_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_药剂类_2:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_装备类_5:
                        return "设计图";

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_随机盒子_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_可选盒子_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_礼包_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_礼包_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点券盒子_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点券盒子_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点卷礼包_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_契约包_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_宠物经验道具_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_宠物盒子_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_cosplay道具_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_时装染色剂_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_附魔宝珠_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_其他_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_其他_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_其他_8:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_疲劳药_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_宠物饲料_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_全局效果_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_5:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_7:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_10:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_11:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_12:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_13:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_14:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_15:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_16:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_17:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_18:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_19:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_20:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_21:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_24:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点券魔锤魔盒_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_魔锤魔盒_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_城镇烟花_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_使用后可接受任务_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_布置地雷_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_布置投掷品_3:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_瞬间移动药剂_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_投掷品_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_投掷品_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_投掷品_2:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_投掷品_3:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_分解机_强化器等_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_洗点水_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_副职业提取器_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_不会消耗的道具_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_不会消耗的道具_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_罐子_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_NPC罐子_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_升级装备用的_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_可选属性的时装礼包_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_0:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_3:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_4:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_5:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_6:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_药剂等_10:
                        return "消耗品";

                    default:
                        break;
                }

                return null;
            }
        }

        /// <summary>
        /// 携带上限
        /// </summary>
        public string? StackLimit
        {
            get
            {
                if (this.Service.ScriptParserNew.GetSectionValue(this.Pvf, "[stack limit]", this.Service.ScriptParserNew.Sections, out string? val))
                {
                    return $"携带上限：{val}个";
                }
                return null;
            }
        }

        public override void InitStackable()
        {
            Service = new ServiceStackable(this.Pvf, this.File);
            BoosterInfo = GetBoosterInfo();
            GetRecipeViewModel();
            GetEnchantCardInfo();
            InitEnchantWasteInfo();
            InitUsable_cera_package();
        }

        private BoosterInfo? GetBoosterInfo()
        {
            if (this.StackableType == null) return null;

            switch (this.StackableType.Value)
            {
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点券盒子_0:
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_礼包_0:
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_礼包_1:
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点券盒子_1:
                    break;

                default:
                    return null;
            }

            if (Service.GetBoosterInfo(out var info))
            {
                return info;
            }
            return null;
        }

        public BoosterInfo? BoosterInfo
        {
            get { return GetProperty(() => BoosterInfo); }
            set { SetProperty(() => BoosterInfo, value); }
        }

        /// <summary>
        /// 设计图ViewModel
        /// </summary>
        public RecipeViewModel? RecipeViewModel
        {
            get; set;
        }

        /// <summary>
        /// 获取设计图数据
        /// </summary>
        private void GetRecipeViewModel()
        {
            if (StackableType == null) return;

            switch (StackableType.Value)
            {
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_杂七杂八_0:

                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_装备类_1:

                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_药剂类_2:

                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_装备类_5:
                    if (this.Service.GetRecipe(out var val))
                    {
                        this.RecipeViewModel = val;
                    }
                    break;
            }
        }

        public EnchantCardInfo? EnchantCardInfo
        {
            get { return GetProperty(() => EnchantCardInfo); }
            set { SetProperty(() => EnchantCardInfo, value); }
        }

        private void GetEnchantCardInfo()
        {
            if (this.StackableType != PvfCode.Models.Pvf.Enums.Stackable.StackableType.材料_附魔卡片_1) return;
            if (this.Service.GetEnchantCardInfo(out var val))
            {
                EnchantCardInfo = val;
            }
        }

        public EnchantWasteInfo? EnchantWasteInfo
        {
            get { return GetProperty(() => EnchantWasteInfo); }
            set { SetProperty(() => EnchantWasteInfo, value); }
        }

        private void InitEnchantWasteInfo()
        {
            if (this.StackableType != PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_附魔宝珠_0) return;
            EnchantWasteInfo = new EnchantWasteInfo(this.File, this.Pvf);
        }

        public Usable_cera_package? Usable_cera_package
        {
            get { return GetProperty(() => Usable_cera_package); }
            set { SetProperty(() => Usable_cera_package, value); }
        }

        private void InitUsable_cera_package()
        {
            if (this.StackableType == null) return;

            switch (this.StackableType.Value)
            {
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点卷礼包_0:
                case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_可选属性的时装礼包_0:
                    break;

                default:
                    return;
            }

            if (this.Service.GetUsable_cera_package(out var val))
            {
                Usable_cera_package = val;
            }
        }

        public StackablePreviewBase(PvfGroup pvf, PvfFile file, ImageSource? imageSource = null) : base(pvf, file, imageSource)
        {
        }

        //将设计图所有文件添加到查找视图

        [Command]
        public void OnAddRecipeAllFilesToSearchPanel()
        {
            // //将设计图所有文件添加到查找视图
            if (this.RecipeViewModel == null) return;
            //获取设计图所有文件不存在的则添加到错误列表
            StringBuilder err = new StringBuilder();
            List<string> files = new List<string>();
            foreach (var item in this.RecipeViewModel.Items)
            {
                var file = item.GetFile();
                if (file == null)
                {
                    err.AppendLine($"找不到对应的文件 代码：{file.ItemCode}");
                    continue;
                }
                files.Add(file.FileName);
            }
            if (RecipeViewModel.ResultItem != null)
            {
                var resultFile = RecipeViewModel.ResultItem.GetFile();
                if (resultFile == null)
                {
                    err.AppendLine($"找不到对应的文件 代码：{RecipeViewModel.ResultItem.ItemCode}");
                }
                else
                {
                    files.Add(resultFile.FileName);
                }
            }
            if (this.File != null)
            {
                files.Add(this.File.FileName);
            }
            var logger = AppSetting.Instance.GetIlogger();
            if (err.Length > 0)
            {
                logger.Error(err.ToString());
            }
            if (files.Count > 0)
            {
                logger.AddFileListToNewSearchPanel(files, this.ItemName);
            }
        }
    }
}