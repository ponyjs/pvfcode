using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using PvfCode.Dot;
using PvfCode.Models.Pvf;

using PvfCode.Services.PvfParsingNew;

using PvfCode.ViewModels.independent_drop.DropList;
using PvfCode.ViewModels.independent_drop.Enums;
using PvfCode.ViewModels.independent_drop.ValidationRules;

using PvfCode.Views.independent_drop;
using Swordfish.NET.Collections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

using System.Linq;

using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.independent_drop;
using WinCopies.Collections;
using WinCopies.Util;

namespace PvfCode.ViewModels.independent_drop
{
    /// <summary>
    /// 独立掉落容器
    /// </summary>
    public class Independent_drop_ViewModel : ViewModelBase, IDisposable
    {
        private readonly Action Close;

        /// <summary>
        /// 消息弹窗服务
        /// </summary>
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); } }

        /// <summary>
        /// 删除工作中
        /// </summary>
        public bool DeleteWork { get; set; }

        private DropListRowData _SelectedItem;

        public DropListRowData SelectedItem
        {
            get
            {
                return _SelectedItem;
            }
            set
            {
                _SelectedItem = value;
                if (!DeleteWork)
                {
                    this.RaisePropertyChanged(nameof(SelectedItem));
                }
            }
        }

        public List<DropListRowData> SelectedItems
        {
            get; set;
        }

        public void Dispose()
        {
            SelectedItem = null;
            SelectedItems = null;
            _DropItems = null;
            SearchResult = null;
            DropItems = null;
            IndependentdropLstTable = null;
        }

        /// <summary>
        /// 怪物列表总数
        /// </summary>
        public int DropItemsCount
        {
            get
            {
                return DropItems == null ? 0 : DropItems.Count;
            }
        }

        /// <summary>
        /// 显示搜索结果
        /// </summary>
        private bool ShowSearchResult
        {
            get
            {
                return !string.IsNullOrEmpty(this.SearchKeyword);
            }
        }

        /// <summary>
        /// 角色类型字典表 用于角色类型选择框
        /// </summary>
        public Dictionary<int, string> CharacTypeDic
        {
            get
            {
                Dictionary<int, string> dic = new Dictionary<int, string>();
                dic.Add(-1, AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_NoLimit"));
                foreach (var item in this.PVF.ListFileTable.CodeDic["character"])
                {
                    if (!dic.ContainsKey(item.Key))
                    {
                        var characName = PVF.GetItemName(item.Value.FullPath);
                        if (string.IsNullOrEmpty(characName))
                        {
                            characName = AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_NoName");
                        }
                        dic.Add(item.Key, characName);
                    }
                }
                return dic;
            }
        }

        private ConcurrentObservableCollection<DropListRowData> _DropItems;
        private ConcurrentObservableCollection<DropListRowData> SearchResult;

        /// <summary>
        /// 掉落列表
        /// </summary>
        public ConcurrentObservableCollection<DropListRowData> DropItems
        {
            get
            {
                return !ShowSearchResult ? _DropItems : SearchResult;
            }
            set
            {
                _DropItems = value;
                this.RaisePropertyChanged(nameof(DropItems));
                this.RaisePropertyChanged(nameof(DropItemsCount));
            }
        }

        /// <summary>
        /// 独立掉落文件路径
        /// </summary>
        private const string FilePath = "etc/independent_drop.etc";

        private const string IndependentdropLstFilePath = "etc/independentdrop.lst";

        private Dictionary<int, KeyValuePair<List<ListItem>, LstItem>> IndependentdropLstTable { get; set; }

        /// <summary>
        /// [dungeon drop rate balance] 标签的数据
        /// </summary>
        public Dungeon_drop_rate_balance Dungeon_drop_rate_balance { get; set; }

        private PvfGroup PVF
        { get { return AppCore.ViewModelBase.PVF; } }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="close"></param>
        public Independent_drop_ViewModel(Action close)
        {
            Config = new SearchConfig();
            Close = close;
            DropItems = new();
            SearchResult = new();
            SelectedItems = new();
            ItemCodeSelectedItems = new();
        }

        [Command]
        public async void Loaded()
        {
            await Task.Run(Init);
            //Init();
            await Task.Delay(500);
            this.SelectedItem2 = this.SelectedItem;
        }

        #region Init

        /// <summary>
        /// 初始化
        /// </summary>
        public async void Init()
        {
            IsLoading = true;
            var InitIndependentdropLstFileStatus = InitIndependentdropLstFile();
            if (InitIndependentdropLstFileStatus.IsError)
            {
                AppCore.Logger.Error(InitIndependentdropLstFileStatus.Msg);

                AppCore.ShowMsg(MessageBoxService, InitIndependentdropLstFileStatus.Msg, true);
                IsLoading = false;
                App.Current.Dispatcher.Invoke(() =>
                {
                    this.Close.Invoke();
                });
                return;
            }
            var InitDropItemsStatus = await InitDropItems();
            if (InitDropItemsStatus.IsError)
            {
                AppCore.Logger.Error(InitDropItemsStatus.Msg);
                AppCore.ShowMsg(MessageBoxService, InitDropItemsStatus.Msg, true);
                IsLoading = false;
                App.Current.Dispatcher.Invoke(() =>
                {
                    this.Close.Invoke();
                });

                return;
            }
            IsLoading = false;
            //AppCore.ShowMsg("加载完毕");
        }

        private ResultData InitIndependentdropLstFile()
        {
            ResultData re = new ResultData();
            if (!PVF.FileAny(IndependentdropLstFilePath))
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstLoadFail"), IndependentdropLstFilePath);
                return re;
            }
            var tableData = PVF.GetLstDicTable(IndependentdropLstFilePath);
            if (!tableData.IsError)
            {
                IndependentdropLstTable = new Dictionary<int, KeyValuePair<List<ListItem>, LstItem>>();
                foreach (var item in tableData.Data)
                {
                    if (!PVF.FileList.TryGetValue(item.Value.FullPath, out PvfFile? file))
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstItemPathNotExist"), item.Value.ItemPath);
                        return re;
                    }
                    //解析代码表

                    var status = LoadIndependentdropLst(file);
                    if (status.IsError)
                    {
                        return status;
                    }
                    if (!IndependentdropLstTable.ContainsKey(item.Key))
                    {
                        IndependentdropLstTable.Add(item.Key, new KeyValuePair<List<ListItem>, LstItem>(status.Data, item.Value));
                    }
                }
            }

            return tableData;
        }

        private ResultData<List<ListItem>> LoadIndependentdropLst(PvfFile file)
        {
            ResultData<List<ListItem>> re = new();
            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.PVF);
            scriptFileParserNew.PraseStructureMain();
            var sections = scriptFileParserNew.Sections;
            if (sections.Count != 1)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError"), file.FileName); return re;
            }
            if (sections[0].GetSectionName() != "[list]")
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError_NoListTag"), file.FileName); return re;
            }
            sections = sections[0].Children;
            if (sections.Count == 0)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError"), file.FileName); return re;
            }
            if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
            {
                if (sections.Count % 2 != 0)
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError_NoPair"), file.FileName); return re;
                }
            }
            int currentLen = 0;
            ListItem listItem = null;
            List<ListItem> list = new List<ListItem>();
            int index = 0;
            foreach (var item in sections)
            {
                index++;
                if (index == 1)
                {
                    continue;
                }

                string value = item.Item.GetItemText(this.PVF, null);
                if (value == "[/list]")
                {
                    continue;
                }
                if (!int.TryParse(value, out int val))
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError_NoInt32"), file.FileName, value); return re;
                }
                currentLen++;

                if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                {
                    if (currentLen == 1)
                    {
                        listItem = new ListItem();
                        listItem.ItemCode = val;
                    }
                    else if (currentLen == 2)
                    {
                        listItem.DropWeight = val;
                        currentLen = 0;
                        list.Add(listItem);
                    }
                }
                else {
                    if (currentLen == 1)
                    {
                        listItem = new ListItem();
                        listItem.ItemCode = val;
                    }
                    else if (currentLen == 2)
                    {
                        listItem.DropWeight = val;
                    }
                    else if (currentLen == 3)
                    {
                        listItem.mapping_table = val;
                        currentLen = 0;
                        list.Add(listItem);
                    }
                }
                //应该还要判断下数值数量是否正确
            }
            re.Data = list;
            return re;
        }

        /// <summary>
        /// 初始化掉落列表
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> InitDropItems()
        {
            ResultData re = new ResultData();
            if (!PVF.FileList.TryGetValue(FilePath, out var file))
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), file.FileName); return re;
            }

            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.PVF);
            scriptFileParserNew.PraseStructureMain();
            var sections = scriptFileParserNew.Sections;

            for (var i = 0; i < sections.Count; i++)
            {
                var item = sections[i];
                if (item is PvfSection)
                {
                    string sectionName = item.GetSectionName();
                    if (sectionName == "[independent drop]")
                    {
                        var Load_independent_dropStatus = await Load_independent_drop(scriptFileParserNew, item);
                        if (Load_independent_dropStatus.IsError)
                        {
                            return Load_independent_dropStatus;
                        }
                    }
                    else if (sectionName == "[dungeon drop rate balance]")
                    {
                        //解析[dungeon drop rate balance] 标签
                        var LoadDungeon_drop_rate_balanceStatus = LoadDungeon_drop_rate_balance(item);
                        if (LoadDungeon_drop_rate_balanceStatus.IsError)
                        {
                            return LoadDungeon_drop_rate_balanceStatus;
                        }
                    }
                }
                else
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstDataError"), scriptFileParserNew.GetItemVlaue(item, i));
                    return re;
                }
            }

            return re;
        }

        /// <summary>
        /// 读取 [independent drop]标签
        /// </summary>
        private async Task<ResultData> Load_independent_drop(ScriptFileParserNew scriptFileParserNew, SectionBase section)
        {
            ResultData re = new ResultData();
            var count = section.Children.Count;
            int currentLen = 0;
            List<string> list = new();
            ConcurrentObservableCollection<DropListRowData> items = new();
            DropListRowData row = null;
            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    //[list]
                    if (list.Count != 17)
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstDataError_17"), string.Join("\t", list));
                        return re;
                    }

                    if (row.DropType == Enums.DropType.List)
                    {
                        var listLoadStatus = LoadList(item, row);
                        if (listLoadStatus.IsError)
                        {
                            return listLoadStatus;
                        }
                    }
                    else if (row.DropType == Enums.DropType.DropFile)
                    {
                        //直接读取lstId
                        if (item.Children.Count != 3)
                        {
                            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstDataError_DropFile"), Enums.DropType.DropFile, IndependentdropLstFilePath, string.Join("\t", list));
                            return re;
                        }
                        string value = item.Children[1].Item.GetItemText(this.PVF, null);
                        if (!int.TryParse(value, out int val))
                        {
                            if (value == "[/list]")
                            {
                                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_IndependentdropLstDataError_NoListTag");
                                return re;
                            }
                            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstDataError_NotInt32"), value);
                            return re;
                        }
                        if (!IndependentdropLstTable.TryGetValue(val, out var tb))
                        {
                            tb = new KeyValuePair<List<ListItem>, LstItem>(new List<ListItem>(), new LstItem("aaa", "bbb", -1));
                            //re.Msg = $"独立掉落加载失败：etc/independentdrop.lst文件内找不到编号：{val}";
                            //return re;
                        }
                        RequiredValidationRule.DIC = IndependentdropLstTable;
                        row.DropList_independentdrop = new DropList_independentdrop(val, tb.Key, tb.Value.FullPath, this.IndependentdropLstTable);
                    }
                }
                else
                {
                    //dropRow

                   
                    ScriptItem? nextItem = null;
                    if (AppSetting.Instance.PvfConfig.DefaultVersionType == Models.Pvf.Enums.PvfVersionType.V70_85)
                    {
                        nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                        if (nextItem != null)
                        {
                            index += 1;
                        }
                    }



                    string value = item.Item.GetItemText(this.PVF, nextItem);
                    if (value == "[/list]")
                    {
                        re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_IndependentdropLstDataError_ExtraListTag");
                        return re;
                    }
                    currentLen++;
                    if (currentLen == 1)
                    {
                        list = new();
                    }
                    list.Add(value);
                    if (currentLen == 17)
                    {
                        currentLen = 0;
                        row = new DropListRowData(list, new DropList_independentdrop(-1, new List<ListItem>(), "", this.IndependentdropLstTable));
                        items.Add(row);
                    }
                    if (index == count)
                    {
                        if (currentLen != 17)
                        {
                            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstDataError_17"), string.Join("\t", list));
                            return re;
                        }
                    }
                }
            }

            this.DropItems = new ConcurrentObservableCollection<DropListRowData>();

            await Task.Delay(1);
            this.DropItems.AddRange(items);
            this.UpdateMonsterCount();
            return re;
        }

        /// <summary>
        /// 加载 List标签
        /// </summary>
        private ResultData LoadList(SectionBase section, DropListRowData row)
        {
            ResultData re = new ResultData();
            var count = section.Children.Count;
            int currentLen = 0;

            ConcurrentObservableCollection<ListItem> listItems = new();
            DropListList dropData = new DropListList(listItems);
            ListItem listItem = new();
            List<int> log = new();
            row.DropListList = dropData;
            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                if (item is PvfSection)
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstDataError_ExtraTag"), string.Join("\t", row.Datas), item.GetSectionName());
                    return re;
                }
                else
                {
                    //dropRow

                    ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                    string value = item.Item.GetItemText(this.PVF, nextItem);
                    if (value == "[/list]")
                    {
                        continue;
                    }
                    if (!int.TryParse(value, out int val))
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError_NoInt32_2"), value, string.Join("\t", row.Datas));
                        return re;
                    }

                    currentLen++;
                    if (currentLen == 1)
                    {
                        log = new();
                        listItem = new();
                        listItem.ItemCode = val;
                    }
                    else if (currentLen == 2)
                    {
                        listItem.DropWeight = val;
                        listItems.Add(listItem);
                        currentLen = 0;
                    }
                    log.Add(val);
                    if (index == count)
                    {
                        if (currentLen != 2)
                        {
                            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_IndependentdropLstFormatError_NoInt32_2_2"), string.Join("\t", row.Datas));
                            return re;
                        }
                    }
                }
            }

            return re;
        }

        /// <summary>
        /// 加载 [dungeon drop rate balance] 标签
        /// </summary>
        private ResultData LoadDungeon_drop_rate_balance(SectionBase section)
        {
            ResultData re = new ResultData();

            try
            {
                List<int> list = new List<int>();
                var count = section.Children.Count;

                for (var index = 1; index < count; index++)
                {
                    var item = section.Children[index];
                    if (item is PvfSection)
                    {
                        re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_IndependentdropLstFormatError_NoInt32_3");
                        return re;
                    }
                    else
                    {
                        //dropRow

                        ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                        string value = item.Item.GetItemText(this.PVF, nextItem);
                        if (value == "[/dungeon drop rate balance]")
                        {
                            continue;
                        }
                        if (!int.TryParse(value, out int val))
                        {
                            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ValueNotInt32"), value);
                            return re;
                        }
                        list.Add(val);
                    }
                }
                Dungeon_drop_rate_balance = new Dungeon_drop_rate_balance(list);
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoadDungeonDropRateBalanceError"), ex.Message);
            }
            return re;
        }

        #endregion Init

        #region Command 怪物列表

        [Command]
        public void OnCopyMonsterDropToText(IList<DropListRowData> rows)
        {
            if (rows == null) return;
            StringBuilder bui = new StringBuilder();
            foreach (DropListRowData row in rows)
            {
                bui.AppendLine(row.GetText());
            }
            //string text = row.GetText();
            AppCore.CopyString(bui.ToString());
            AppCore.Logger.Success("选中怪物的独立掉落信息已复制到剪贴板");
        }

        //保存独立掉落
        [Command]
        public void OnSave()
        {
            //保存
            this.IsLoading = true;

            StringBuilder bui = new StringBuilder("#PVF_File\r\n");
            bui.AppendLine("[independent drop]");

            foreach (var item in this._DropItems)
            {
                bui.AppendLine(item.GetText());
            }
            bui.AppendLine("[/independent drop]");
            if (Dungeon_drop_rate_balance != null)
            {
                bui.AppendLine("[dungeon drop rate balance]");
                bui.AppendLine(Dungeon_drop_rate_balance.ToText());
                bui.AppendLine("[/dungeon drop rate balance]");
            }
            this.PVF.SaveFileText(FilePath, bui.ToString());
            AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_CompileSuccess"));
            this.IsLoading = false;
        }

        //删除选中怪物
        [Command]
        public void OnDeleteSelectedMonster()
        {
            if (this.SelectedItems != null && this.SelectedItems.Any())
            {
                if (AppCore.Logger.ShowDialogResult(MessageBoxService, string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeleteMonsterConfirm"), SelectedItems.Count)) != MessageResult.Yes)
                {
                    return;
                }
                this.DeleteWork = true;
                this._DropItems.RemoveRange(SelectedItems.ToArray());
                if (ShowSearchResult)
                {
                    this.SearchResult.RemoveRange(SelectedItems.ToArray());
                }
                this.DeleteWork = false;
                this.RaisePropertyChanged(nameof(SelectedItem));

                UpdateMonsterCount();
            }
        }

        /// <summary>
        /// 这个很奇怪特么的 这里用于绑定到 前端的SelectedItem 添加数据后选中用的
        /// </summary>
        public DropListRowData SelectedItem2 { get; set; }

        //添加怪物
        [Command]
        public void OnAddMonster()
        {
            string str = "0\t-1\t0\t1000000\t1000000\t1000000\t1000000\t1000000\t1\t1\t1\t1\t1\t0\t0\t-1\t1\t";
            var row = new DropListRowData(str.Split("\t", options: StringSplitOptions.RemoveEmptyEntries).ToList(), new DropList_independentdrop(-1, new List<ListItem>(), "", this.IndependentdropLstTable));
            row.DropListList = new DropListList(new ConcurrentObservableCollection<ListItem>()
            {
                new ListItem()
                {
                    ItemCode = -1,
                    DropWeight=1000
                }
            });
            if (AppSetting.Instance.InsertIndependent_drop_ListOrder == Models.Options.Enums.InsertListOrder.首行插入)
                this._DropItems.Insert(0, row);
            else
                this._DropItems.Add(row);
            if (this.ShowSearchResult)
            {
                if (AppSetting.Instance.InsertIndependent_drop_ListOrder == Models.Options.Enums.InsertListOrder.首行插入)
                    this.SearchResult.Insert(0, row);
                else
                    this.SearchResult.Add(row);
            }
            this.SelectedItem = row;
            this.SelectedItems.Add(row);
            SelectedItem2 = row;
            this.RaisePropertyChanged(nameof(this.SelectedItem2));
            UpdateMonsterCount();
        }

        /// <summary>
        /// 选择代码设置怪物
        /// </summary>
        /// <param name="win"></param>
        [Command]
        public void OnSelectMonsterSetValue(Window win)
        {
            var lstName = this.SelectedItem.MonsterType == MonsterType.APC ? "aicharacter" : "monster";
            string title = this.SelectedItem.MonsterType == MonsterType.APC ? AppSetting.Instance.GetIlogger().GetStr("mess_PleaseSelectApc") : AppSetting.Instance.GetIlogger().GetStr("mess_PleaseSelectMonster");
            var code = AppCore.ShowItemCodeSelectView(title, win, new List<string>() { lstName }, true);
            if (code != null)
            {
                this.SelectedItem.MosterOrApcId = code.Value;
            }
        }

        private void UpdateMonsterCount()
        {
            this.RaisePropertyChanged(nameof(this.DropItemsCount));
        }

        /// <summary>
        /// 批量修改选中的怪物掉落
        /// </summary>
        [Command]
        public void OnBatchEdit(Window owner)
        {
            if (this.SelectedItems == null || !this.SelectedItems.Any())
            {
                return;
            }

            var win = new Views.independent_drop.ViewBatchEditDrop(this.SelectedItems, this.CharacTypeDic)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (win.ShowDialog() == true)
            {
                AppCore.Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchEditSuccess"), SelectedItems.Count));
            }
        }

        #endregion Command 怪物列表

        #region [List] 掉落物品

        /// <summary>
        /// 掉落的物品 选中行
        /// </summary>
        public ListItem ItemCodeSelectedItem
        {
            get { return GetProperty(() => ItemCodeSelectedItem); }
            set { SetProperty(() => ItemCodeSelectedItem, value); }
        }

        public ListItem ItemCodeSelectedItem2
        {
            get { return GetProperty(() => ItemCodeSelectedItem2); }
            set { SetProperty(() => ItemCodeSelectedItem2, value); }
        }

        public List<ListItem> ItemCodeSelectedItems
        {
            get; set;
        }

        [Command]
        public void OnShowDropTypeSpecification()
        {
            AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_Independent_drop_DropType_manual"), false, AppSetting.Instance.GetIlogger()?.GetStr("mess_DropType_manual"));
        }

        /// <summary>
        /// 添加掉落物品
        /// </summary>
        [Command]
        public void OnAddDroptItemCode(Window win)
        {
            if (this.SelectedItem != null)
            {
                ViewDropSelectItemCodes view = new ViewDropSelectItemCodes()
                {
                    Owner = win,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
                if (!view.ShowDialog().Value) return;

                var items = view.GetSelectedItmes();
                if (items == null || !items.Any())
                {
                    return;
                }

                this.SelectedItem?.DropListBase?.AddRange(items.ToList());
                var newData = items.FirstOrDefault();
                this.ItemCodeSelectedItem = newData;
                this.ItemCodeSelectedItem2 = newData;

                this.SelectedItem?.DropListBase?.UpdateCount();
            }
        }

        /// <summary>
        /// 批量添加代码
        /// </summary>
        /// <param name="owner"></param>
        [Command]
        public void OnAddDropItemCodes(Window owner)
        {
            ViewAddItemCodeArray win = new ViewAddItemCodeArray()
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            win.ShowDialog();
            if (win.DialogResult.Value)
            {
                if (win.Result != null && win.Result.Count > 0)
                {
                    this.SelectedItem.DropListBase.AddRange(win.Result);
                    var newData = win.Result[win.Result.Count - 1];
                    this.ItemCodeSelectedItem = newData;
                    this.ItemCodeSelectedItem2 = newData;
                    this.ItemCodeSelectedItems.Add(newData);
                    this.RaisePropertyChanged(nameof(ItemCodeSelectedItems));
                    this.SelectedItem?.DropListBase?.UpdateCount();
                }
            }
        }

        public int SetSelectedItemsDropWeightValue
        {
            get { return GetProperty(() => SetSelectedItemsDropWeightValue); }
            set { SetProperty(() => SetSelectedItemsDropWeightValue, value); }
        }

        /// <summary>
        /// 设定选中物品掉落权重
        /// </summary>
        [Command]
        public void OnSetSelectedItemsDropWeight()
        {
            //设定选中物品掉落权重
            if (ItemCodeSelectedItems != null && ItemCodeSelectedItems.Any())
            {
                foreach (var item in ItemCodeSelectedItems)
                {
                    item.DropWeight = SetSelectedItemsDropWeightValue;
                }
            }
        }

        /// <summary>
        /// DropType=Default 选择掉落代码
        /// </summary>
        /// <param name="owner"></param>
        [Command]
        public void OnSelectItemCode(Window owner)
        {
            var code = AppCore.ShowItemCodeSelectView(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectItem"), owner, new List<string>() { "equipment", "stackable" }, true);
            if (code != null)
            {
                this.SelectedItem.ItemCode = code.Value;
            }
        }

        [Command]
        public void OnSelectItemCodeList(Window owner)
        {
            var codes = AppCore.ShowItemCodeListSelectView(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectItemBatch"), owner, new List<string>() { "equipment", "stackable" }, false);
            if (codes.Count() > 0)
            {
                //this.SelectedItem.DropListBase.AddRange(codes.ToList());
            }
        }

        /// <summary>
        /// 删除选中的掉落物品
        /// </summary>
        [Command]
        public void OnDeleteSelectedDropItemCode()
        {
            if (ItemCodeSelectedItems != null && ItemCodeSelectedItems.Any())
            {
                if (AppCore.Logger.ShowDialogResult(this.MessageBoxService, string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeleteItemConfirm"), ItemCodeSelectedItems.Count), null) != MessageResult.Yes)
                {
                    return;
                }
                this.SelectedItem?.DropListBase?.Items?.RemoveRange(ItemCodeSelectedItems.ToArray());
                this.SelectedItem?.DropListBase?.UpdateCount();
            }
        }

        /// <summary>
        /// 转到 etc/independentdrop.lst文件
        /// </summary>
        [Command]
        public void OnGoToIndependentdropLstFile()
        {
            AppCore.ViewModelBase.RootDocument.AddDocument("etc/independentdrop.lst", true);
        }

        [Command]
        public void OnCopyName(string name)
        {
            AppCore.CopyString(name);
        }

        #endregion [List] 掉落物品

        #region 搜索

        public string SearchKeyword
        {
            get { return GetProperty(() => SearchKeyword); }
            set { SetProperty(() => SearchKeyword, value, SearchKeywordChanged); }
        }

        private void SearchKeywordChanged()
        {
            if (string.IsNullOrEmpty(SearchKeyword))
            {
                SearchResult = new();
                this.RaisePropertyChanged(nameof(DropItems));
                this.UpdateMonsterCount();
            }
        }

        public SearchConfig Config { get; set; }

        [Command]
        public async void OnSearch(SearchType searchType)
        {
            if (string.IsNullOrEmpty(SearchKeyword))
            {
                return;
            }
            Config.SearchKeyword = SearchKeyword;

            Config.SearchType = searchType;
            this.Config.KeywordConvertNumberList();
            await Task.Run(SearchStart);
        }

        /// <summary>
        /// 开始搜索
        /// </summary>
        private Task SearchStart()
        {
            ConcurrentBag<DropListRowData> rows = new ConcurrentBag<DropListRowData>();

            Parallel.ForEach(this._DropItems, (item) =>
            {
                if (item.Search(this.Config))
                {
                    rows.Add(item);
                }
            });
            this.SearchResult = new ConcurrentObservableCollection<DropListRowData>();
            this.SearchResult.AddRange(rows);
            this.RaisePropertyChanged(nameof(DropItems));
            this.UpdateMonsterCount();
            return Task.CompletedTask;
        }

        #endregion 搜索
    }
}