using DevExpress.Mvvm;

using PvfCode.ViewModels.independent_drop.DropList;
using PvfCode.ViewModels.independent_drop.Enums;

using Swordfish.NET.Collections;

using System.Collections.Generic;

using System.Text;
using System.Windows.Media;
using Utools;

namespace PvfCode.ViewModels.independent_drop
{
    /// <summary>
    /// 独立掉落 行数据
    /// </summary>
    public class DropListRowData : ViewModelBase
    {
        public DropListRowData(List<string> datas, DropList_independentdrop dropList_Independentdrop)
        {
            this.DropList_independentdrop = dropList_Independentdrop;
            Datas = datas;
        }

        public List<string> Datas { get; set; }

        /// <summary>
        /// 怪物类型
        /// </summary>
        public MonsterType MonsterType
        {
            get
            {
                var val = Datas[0].ToInt();
                if (val > 1)
                {
                    val = 0;
                }
                return (MonsterType)val;
            }
            set
            {
                Datas[0] = ((int)value).ToString();
                this.RaisePropertyChanged(nameof(MonsterType));
                this.RaisePropertyChanged(nameof(MosterOrApcName));
            }
        }

        /// <summary>
        /// 掉落类型 当掉落类型 == Default 时 掉落数量分别代表队伍人数的掉落数量 否则对应5个地图等级的掉落数量
        /// </summary>
        public DropType DropType
        {
            get
            {
                var val = Datas[16].ToInt();
                if (val > 2)
                {
                    val = 0;
                }
                return (DropType)val;
            }
            set
            {
                Datas[16] = ((int)value).ToString();
                this.RaisePropertyChanged(nameof(DropType));
                this.RaisePropertyChanged(nameof(DropListBase));
            }
        }

        /// <summary>
        /// 怪物或APC代码
        /// </summary>
        public int MosterOrApcId
        {
            get
            {
                return Datas[1].ToInt();
            }
            set
            {
                Datas[1] = value.ToString();
                this.RaisePropertyChanged(nameof(MosterOrApcId));
                this.RaisePropertyChanged(nameof(MosterOrApcName));
            }
        }

        /// <summary>
        /// 怪物图标
        /// </summary>
        public ImageSource MonsterImage
        {
            get
            {
                var pvf = AppCore.ViewModelBase.PVF;
                string lstName = MonsterType == MonsterType.怪物 ? "monster" : "aicharacter";
                string? filePath = pvf.ListFileTable.ItemCodeConvertFilePath(lstName, MosterOrApcId);
                if (filePath == null) return null;
                if (pvf.FileList.TryGetValue(filePath, out var file))
                {
                    return ImagePack2Service.Instance.TreeGetIcon(pvf, file, out var source) ? source : null;
                }
                return null;
            }
        }

        /// <summary>
        /// 怪物或APC名称
        /// </summary>
        public string MosterOrApcName
        {
            get
            {
                var pvf = AppCore.ViewModelBase.PVF;
                string lstName = MonsterType == MonsterType.怪物 ? "monster" : "aicharacter";

                string? filePath = pvf.ListFileTable.ItemCodeConvertFilePath(lstName, MosterOrApcId);
                if (filePath == null)
                {
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_CannotFindCode"), MosterOrApcId);
                }
                string name = AppCore.ViewModelBase.PVF.GetItemName(filePath);
                return string.IsNullOrEmpty(name) ? AppSetting.Instance.GetIlogger()?.GetStrNoReplace("CannotFindItemName") : name.Replace("\r\n", string.Empty);
            }
        }

        private DropList_independentdrop _DropList_independentdrop;

        /// <summary>
        /// 此处在新建行时就必须初始化
        /// </summary>
        public DropList_independentdrop DropList_independentdrop
        {
            get
            {
                return _DropList_independentdrop;
            }
            set
            {
                _DropList_independentdrop = value;
                this.RaisePropertyChanged(nameof(DropList_independentdrop));
            }
        }

        private DropListList _DropListList;

        public DropListList DropListList
        {
            get
            {
                if (_DropListList == null)
                {
                    _DropListList = new DropListList(new ConcurrentObservableCollection<ListItem>());
                }
                return _DropListList;
            }
            set
            {
                _DropListList = value;
                this.RaisePropertyChanged(nameof(DropListList));
            }
        }

        public DropListBase DropListBase
        {
            get
            {
                if (this.DropType == DropType.List)
                {
                    return DropListList;
                }
                else
                {
                    return DropList_independentdrop;
                }
            }
        }

        #region 掉落类型是默认时 第3位=掉落的代码

        public int ItemCode
        {
            get
            {
                return this.Datas[2].ToInt();
            }
            set
            {
                this.Datas[2] = this.DropType != DropType.Default ? "0" : value.ToString();
                this.RaisePropertyChanged(nameof(ItemCode));
                this.RaisePropertyChanged(nameof(ItemName));
            }
        }

        public string ItemName
        {
            get
            {
                if (this.DropType != DropType.Default)
                {
                    return string.Empty;
                }
                string? filePath = AppCore.ViewModelBase.PVF.ListFileTable.ItemCodeConvertFilePath(new List<string> { "stackable", "equipment" }, this.ItemCode);
                if (filePath == null)
                {
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindCode"), ItemCode);
                }
                string name = AppCore.ViewModelBase.PVF.GetItemName(filePath);
                return string.IsNullOrEmpty(name) ? AppSetting.Instance.GetIlogger()?.GetStr("CannotFindItemName") : name.Replace("\r\n", string.Empty);
            }
        }

        #endregion 掉落类型是默认时 第3位=掉落的代码

        #region 爆率

        /// <summary>
        /// 普通
        /// </summary>
        public float DropGrade1
        {
            get
            {
                var val = this.Datas[3].ToFloat();
                if (val > 1000000)
                {
                    val = 1000000;
                }
                return val;
            }
            set
            {
                this.Datas[3] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade1));
                this.RaisePropertyChanged(nameof(PercentageDropGrade1));
            }
        }

        /// <summary>
        /// 冒险
        /// </summary>
        public float DropGrade2
        {
            get
            {
                var val = this.Datas[4].ToFloat();
                if (val > 1000000)
                {
                    val = 1000000;
                }
                return val;
            }
            set
            {
                this.Datas[4] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade2));
                this.RaisePropertyChanged(nameof(PercentageDropGrade2));
            }
        }

        /// <summary>
        /// 王者
        /// </summary>
        public float DropGrade3
        {
            get
            {
                var val = this.Datas[5].ToFloat();
                if (val > 1000000)
                {
                    val = 1000000;
                }
                return val;
            }
            set
            {
                this.Datas[5] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade3));
                this.RaisePropertyChanged(nameof(PercentageDropGrade3));
            }
        }

        /// <summary>
        /// 地狱
        /// </summary>
        public float DropGrade4
        {
            get
            {
                var val = this.Datas[6].ToFloat();
                if (val > 1000000)
                {
                    val = 1000000;
                }
                return val;
            }
            set
            {
                this.Datas[6] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade4));
                this.RaisePropertyChanged(nameof(PercentageDropGrade4));
            }
        }

        /// <summary>
        /// 英雄
        /// </summary>
        public float DropGrade5
        {
            get
            {
                var val = this.Datas[7].ToFloat();
                if (val > 1000000)
                {
                    val = 1000000;
                }
                return val;
            }
            set
            {
                this.Datas[7] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade5));
                this.RaisePropertyChanged(nameof(PercentageDropGrade5));
            }
        }

        /// <summary>
        /// 普通级掉落概率 百分比
        /// </summary>
        public float PercentageDropGrade1
        {
            get
            {
                return DropGrade1 / 10000;
            }
            set
            {
                if (value > 100)
                {
                    value = 100;
                }
                this.DropGrade1 = (float)(value * 10000);
            }
        }

        /// <summary>
        /// 冒险级掉落概率 百分比
        /// </summary>
        public float PercentageDropGrade2
        {
            get
            {
                return DropGrade2 / 10000;
            }
            set
            {
                if (value > 100)
                {
                    value = 100;
                }
                this.DropGrade2 = (float)(value * 10000);
            }
        }

        /// <summary>
        /// 王者级掉落概率 百分比
        /// </summary>
        public float PercentageDropGrade3
        {
            get
            {
                return DropGrade3 / 10000;
            }
            set
            {
                if (value > 100)
                {
                    value = 100;
                }
                this.DropGrade3 = (float)(value * 10000);
            }
        }

        /// <summary>
        /// 地狱级掉落概率 百分比
        /// </summary>
        public float PercentageDropGrade4
        {
            get
            {
                return DropGrade4 / 10000;
            }
            set
            {
                if (value > 100)
                {
                    value = 100;
                }
                this.DropGrade4 = (float)(value * 10000);
            }
        }

        /// <summary>
        /// 英雄级掉落概率 百分比
        /// </summary>
        public float PercentageDropGrade5
        {
            get
            {
                return DropGrade5 / 10000;
            }
            set
            {
                if (value > 100)
                {
                    value = 100;
                }
                this.DropGrade5 = (float)(value * 10000);
            }
        }

        /// <summary>
        /// 普通级掉落数量 当掉落类型为0时此处代表1人队伍掉落数量
        /// </summary>
        public int DropGrade1Number
        {
            get
            {
                return this.Datas[8].ToInt();
            }
            set
            {
                this.Datas[8] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade1Number));
            }
        }

        /// <summary>
        /// 冒险级掉落数量 当掉落类型为0时此处代表2人队伍掉落数量
        /// </summary>
        public int DropGrade2Number
        {
            get
            {
                return this.Datas[9].ToInt();
            }
            set
            {
                this.Datas[9] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade2Number));
            }
        }

        /// <summary>
        /// 王者级掉落数量 当掉落类型为0时此处代表2人队伍掉落数量
        /// </summary>
        public int DropGrade3Number
        {
            get
            {
                return this.Datas[10].ToInt();
            }
            set
            {
                this.Datas[10] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade3Number));
            }
        }

        /// <summary>
        /// 地狱级掉落数量 当掉落类型为0时此处代表2人队伍掉落数量
        /// </summary>
        public int DropGrade4Number
        {
            get
            {
                return this.Datas[11].ToInt();
            }
            set
            {
                this.Datas[11] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade4Number));
            }
        }

        /// <summary>
        /// 英雄级掉落数量 当掉落类型=Default时  此处代表最大掉落数量
        /// </summary>
        public int DropGrade5Number
        {
            get
            {
                return this.Datas[12].ToInt();
            }
            set
            {
                this.Datas[12] = value.ToString();
                this.RaisePropertyChanged(nameof(DropGrade5Number));
            }
        }

        #endregion 爆率

        #region 等级范围

        /// <summary>
        /// 最低掉落等级 低于此等级则不掉落
        /// </summary>
        public int LevelMin
        {
            get
            {
                return (int)this.Datas[13].ToFloat();
            }
            set
            {
                this.Datas[13] = value.ToString();
                this.RaisePropertyChanged(nameof(LevelMin));
            }
        }

        /// <summary>
        /// 最高掉落等级 高于此等级则不掉落
        /// </summary>
        public int LevelMax
        {
            get
            {
                return (int)this.Datas[14].ToFloat();
            }
            set
            {
                this.Datas[14] = value.ToString();
                this.RaisePropertyChanged(nameof(LevelMax));
            }
        }

        #endregion 等级范围

        /// <summary>
        /// 职业类型 -1代表所有职业
        /// </summary>
        public int CharacType
        {
            get
            {
                return ((int)this.Datas[15].ToInt());
            }
            set
            {
                this.Datas[15] = value.ToString();
                this.RaisePropertyChanged(nameof(CharacType));
                this.RaisePropertyChanged(nameof(CharacTypeName));
            }
        }

        public string CharacTypeName
        {
            get
            {
                if (CharacType == -1)
                {
                    return AppSetting.Instance.GetIlogger()?.GetStr("mess_NoLimit");
                }
                var pvf = AppCore.ViewModelBase.PVF;
                string lstName = "character";

                string? filePath = pvf.ListFileTable.ItemCodeConvertFilePath(lstName, CharacType);
                if (filePath == null)
                {
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_CannotFindCode"), CharacType);
                }
                string name = AppCore.ViewModelBase.PVF.GetItemName(filePath);
                return string.IsNullOrEmpty(name) ? AppSetting.Instance.GetIlogger()?.GetStr("CannotFindItemName") : name.Replace("\r\n", string.Empty);
            }
        }

        public string GetText()
        {
            StringBuilder bui = new StringBuilder();
            //

            if (this.DropType != DropType.Default)
            {
                this.ItemCode = 0;//必须为0
                bui.Append(string.Join("\t", Datas));
                bui.Append("\r\n");
                //
                bui.AppendLine("[list]");
                var status = this.DropListBase.ToText();
                bui.AppendLine(status.Data);

                bui.AppendLine("[/list]");
            }
            else
            {
                bui.Append(string.Join("\t", Datas));
            }
            return bui.ToString();
        }

        public bool Search(SearchConfig config)
        {
            if (config.WholeWordMatch)
            {
                switch (config.SearchType)
                {
                    case SearchType.怪物ID:
                        if (config.KeywordCodes.Count > 0)
                        {
                            return config.KeywordCodes.Contains(this.MosterOrApcId);
                        }
                        else
                        {
                            return this.MosterOrApcId.ToString() == config.SearchKeyword;
                        }

                    case SearchType.怪物名称:
                        return this.MosterOrApcName.Equals(config.SearchKeyword);

                    case SearchType.物品ID:
                        if (this.DropType == DropType.Default)
                        {
                            if (config.KeywordCodes.Count > 0)
                            {
                                return config.KeywordCodes.Contains(this.ItemCode);
                            }
                            return this.ItemCode.ToString() == config.SearchKeyword;
                        }
                        else
                        {
                            return this.DropListBase.SearchItemCode(config);
                        }

                    case SearchType.物品名称:
                        if (this.DropType == DropType.Default)
                        {
                            return this.ItemName.Equals(config.SearchKeyword);
                        }
                        else
                        {
                            return this.DropListBase.SearchItemName(config.WholeWordMatch, config.SearchKeyword);
                        }
                }
            }
            else
            {
                switch (config.SearchType)
                {
                    case SearchType.怪物ID:
                        if (config.KeywordCodes.Count > 0)
                        {
                            return config.KeywordCodes.Contains(this.MosterOrApcId);
                        }
                        return this.MosterOrApcId.ToString().Contains(config.SearchKeyword);

                    case SearchType.怪物名称:
                        return this.MosterOrApcName.Contains(config.SearchKeyword);

                    case SearchType.物品ID:

                        if (this.DropType == DropType.Default)
                        {
                            if (config.KeywordCodes.Count > 0)
                            {
                                return config.KeywordCodes.Contains(this.ItemCode);
                            }
                            return this.ItemCode.ToString().Contains(config.SearchKeyword);
                        }
                        else
                        {
                            return this.DropListBase.SearchItemCode(config);
                        }

                    case SearchType.物品名称:
                        if (this.DropType == DropType.Default)
                        {
                            return this.ItemName.Contains(config.SearchKeyword);
                        }
                        else
                        {
                            return this.DropListBase.SearchItemName(config.WholeWordMatch, config.SearchKeyword);
                        }
                }
            }
            return false;
        }
    }
}