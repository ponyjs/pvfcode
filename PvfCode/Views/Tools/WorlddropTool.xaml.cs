using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using PvfCode.ViewModels.Tools;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;

namespace PvfCode.Views.Tools
{
    /// <summary>
    /// WorlddropTool.xaml 的交互逻辑
    /// </summary>
    public partial class WorlddropTool : ThemedWindow
    {
        public WorlddropTool()
        {
            this.DataContext = new WorlddropToolViewModel();
            InitializeComponent();
        }

        private void ItemTableView_RowDoubleClick(object sender, RowDoubleClickEventArgs e)
        {
            if (sender is not TableView view || view.FocusedColumn == null)
            {
                return;
            }

            var fieldName = view.FocusedColumn.FieldName;
            if (fieldName == nameof(WorlddropItemData.ItemCode) || fieldName == nameof(WorlddropItemData.DropWeight))
            {
                view.ShowEditor();
            }
        }
    }

    /// <summary>
    /// 全局爆率管理器 ViewModel
    /// </summary>
    internal class WorlddropToolViewModel : ViewModelBase
    {
        private const string WorlddropFileName = "etc/worlddrop.etc";

        /// <summary>
        /// 消息弹窗服务
        /// </summary>
        protected virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(ServiceSearchMode.PreferParents); } }

        private PvfGroup Pvf => AppCore.ViewModelBase.PVF;

        private readonly Stack<WorlddropSnapshot> _undoStack = new();
        private readonly Stack<WorlddropSnapshot> _redoStack = new();
        private readonly HashSet<WorlddropLevelData> _attachedLevels = new();
        private readonly HashSet<WorlddropItemData> _attachedItems = new();
        private WorlddropSnapshot _lastSnapshot;
        private bool _ignoreHistoryChanges;

        public bool CanUndo => _undoStack.Count > 0;

        public bool CanRedo => _redoStack.Count > 0;

        /// <summary>
        /// 等级列表
        /// </summary>
        public ConcurrentObservableCollection<WorlddropLevelData> LevelList { get; set; }

        /// <summary>
        /// 等级数量
        /// </summary>
        public int LevelCount => LevelList?.Count ?? 0;

        /// <summary>
        /// 选中的等级
        /// </summary>
        public WorlddropLevelData SelectedLevel
        {
            get { return GetProperty(() => SelectedLevel); }
            set { SetProperty(() => SelectedLevel, value); }
        }

        /// <summary>
        /// 选中的物品列表
        /// </summary>
        public List<WorlddropItemData> SelectedItems { get; set; }

        /// <summary>
        /// 批量设置权重值
        /// </summary>
        public int BatchWeightValue
        {
            get { return GetProperty(() => BatchWeightValue); }
            set { SetProperty(() => BatchWeightValue, value); }
        }

        public WorlddropToolViewModel()
        {
            LevelList = new ConcurrentObservableCollection<WorlddropLevelData>();
            LevelList.CollectionChanged += LevelList_CollectionChanged;
            SelectedItems = new List<WorlddropItemData>();
            BatchWeightValue = 1000;
        }

        /// <summary>
        /// 加载数据
        /// </summary>
        [Command]
        public void Loaded()
        {
            LoadData();
        }

        /// <summary>
        /// 重新加载
        /// </summary>
        [Command]
        public void OnReload()
        {
            if (AppCore.Logger.ShowDialogResult(MessageBoxService,
                AppSetting.Instance.GetIlogger()?.GetStr("mess_ReloadConfirm")) != MessageResult.Yes)
            {
                return;
            }
            LoadData();
        }

        /// <summary>
        /// 加载worlddrop数据
        /// </summary>
        private void LoadData()
        {
            _ignoreHistoryChanges = true;
            DetachAllHistoryHandlers();
            LevelList.Clear();
            SelectedLevel = null;
            _ignoreHistoryChanges = false;

            if (!Pvf.FileAny(WorlddropFileName))
            {
                ResetHistory();
                AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_WorlddropFileNotExist"), true);
                return;
            }

            var file = Pvf.GetFile(WorlddropFileName);
            if (!file.GetSectionIntArray(Pvf, "[world drop]", out var arr))
            {
                ResetHistory();
                AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_WorlddropSectionNotExist"), true);
                return;
            }

            // 解析数据
            var levelDataList = ParseWorlddropData(arr);
            _ignoreHistoryChanges = true;
            LevelList.AddRange(levelDataList);
            _ignoreHistoryChanges = false;

            if (LevelList.Count > 0)
            {
                SelectedLevel = LevelList[0];
            }

            RaisePropertyChanged(nameof(LevelCount));
            ResetHistory();
        }

        /// <summary>
        /// 解析worlddrop数据
        /// </summary>
        private List<WorlddropLevelData> ParseWorlddropData(List<int> arr)
        {
            var result = new List<WorlddropLevelData>();
            WorlddropLevelData currentLevel = null;
            int num = 0;
            int itemCode = 0;

            foreach (var item in arr)
            {
                if (item == -1)
                {
                    // 分隔符，保存当前等级数据
                    if (currentLevel != null)
                    {
                        result.Add(currentLevel);
                    }
                    currentLevel = null;
                    num = 0;
                    continue;
                }

                num++;
                if (num == 1)
                {
                    // 第一个数字是等级
                    currentLevel = new WorlddropLevelData(item);
                }
                else if (num == 2)
                {
                    // 第二个数字固定为0，跳过
                    continue;
                }
                else if (num % 2 == 1)
                {
                    // 奇数位是物品代码
                    itemCode = item;
                }
                else
                {
                    // 偶数位是权重
                    currentLevel?.Items.Add(new WorlddropItemData(itemCode, item));
                }
            }

            return result;
        }

        #region 撤销恢复

        [Command]
        public void OnUndo()
        {
            if (!CanUndo)
            {
                return;
            }

            var current = CaptureSnapshot();
            var previous = _undoStack.Pop();
            _redoStack.Push(current);
            ApplySnapshot(previous);
            _lastSnapshot = CaptureSnapshot();
            RaiseHistoryStateChanged();
        }

        [Command]
        public void OnRedo()
        {
            if (!CanRedo)
            {
                return;
            }

            var current = CaptureSnapshot();
            var next = _redoStack.Pop();
            _undoStack.Push(current);
            ApplySnapshot(next);
            _lastSnapshot = CaptureSnapshot();
            RaiseHistoryStateChanged();
        }

        private void ExecuteHistoryAction(Action action)
        {
            var before = CaptureSnapshot();
            _ignoreHistoryChanges = true;
            try
            {
                action();
            }
            finally
            {
                _ignoreHistoryChanges = false;
            }

            var after = CaptureSnapshot();
            if (SnapshotEquals(before, after))
            {
                _lastSnapshot = after;
                return;
            }

            _undoStack.Push(before);
            _redoStack.Clear();
            _lastSnapshot = after;
            RaiseHistoryStateChanged();
        }

        private void RegisterHistoryChange()
        {
            if (_ignoreHistoryChanges)
            {
                return;
            }

            var current = CaptureSnapshot();
            if (_lastSnapshot == null)
            {
                _lastSnapshot = current;
                return;
            }

            if (SnapshotEquals(_lastSnapshot, current))
            {
                return;
            }

            _undoStack.Push(_lastSnapshot);
            _redoStack.Clear();
            _lastSnapshot = current;
            RaiseHistoryStateChanged();
        }

        private void ResetHistory()
        {
            _undoStack.Clear();
            _redoStack.Clear();
            _lastSnapshot = CaptureSnapshot();
            RaiseHistoryStateChanged();
        }

        private void RaiseHistoryStateChanged()
        {
            RaisePropertyChanged(nameof(CanUndo));
            RaisePropertyChanged(nameof(CanRedo));
        }

        private WorlddropSnapshot CaptureSnapshot()
        {
            return new WorlddropSnapshot
            {
                SelectedLevelIndex = SelectedLevel == null ? -1 : LevelList.IndexOf(SelectedLevel),
                Levels = LevelList
                    .Select(level => new WorlddropLevelSnapshot
                    {
                        Level = level.Level,
                        Items = level.Items
                            .Select(item => new WorlddropItemSnapshot
                            {
                                ItemCode = item.ItemCode,
                                DropWeight = item.DropWeight
                            })
                            .ToList()
                    })
                    .ToList()
            };
        }

        private void ApplySnapshot(WorlddropSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return;
            }

            _ignoreHistoryChanges = true;
            try
            {
                DetachAllHistoryHandlers();
                LevelList.Clear();
                foreach (var level in snapshot.Levels)
                {
                    var levelData = new WorlddropLevelData(level.Level);
                    foreach (var item in level.Items)
                    {
                        levelData.Items.Add(new WorlddropItemData(item.ItemCode, item.DropWeight));
                    }
                    LevelList.Add(levelData);
                }

                SelectedLevel = snapshot.SelectedLevelIndex >= 0 && snapshot.SelectedLevelIndex < LevelList.Count
                    ? LevelList[snapshot.SelectedLevelIndex]
                    : LevelList.FirstOrDefault();
                RaisePropertyChanged(nameof(LevelCount));
            }
            finally
            {
                _ignoreHistoryChanges = false;
            }
        }

        private bool SnapshotEquals(WorlddropSnapshot left, WorlddropSnapshot right)
        {
            if (left == null || right == null)
            {
                return left == right;
            }

            if (left.SelectedLevelIndex != right.SelectedLevelIndex || left.Levels.Count != right.Levels.Count)
            {
                return false;
            }

            for (int levelIndex = 0; levelIndex < left.Levels.Count; levelIndex++)
            {
                var leftLevel = left.Levels[levelIndex];
                var rightLevel = right.Levels[levelIndex];
                if (leftLevel.Level != rightLevel.Level || leftLevel.Items.Count != rightLevel.Items.Count)
                {
                    return false;
                }

                for (int itemIndex = 0; itemIndex < leftLevel.Items.Count; itemIndex++)
                {
                    var leftItem = leftLevel.Items[itemIndex];
                    var rightItem = rightLevel.Items[itemIndex];
                    if (leftItem.ItemCode != rightItem.ItemCode || leftItem.DropWeight != rightItem.DropWeight)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private void LevelList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                DetachAllHistoryHandlers();
                foreach (var level in LevelList)
                {
                    AttachLevel(level);
                }
            }

            if (e.OldItems != null)
            {
                foreach (WorlddropLevelData level in e.OldItems)
                {
                    DetachLevel(level);
                }
            }

            if (e.NewItems != null)
            {
                foreach (WorlddropLevelData level in e.NewItems)
                {
                    AttachLevel(level);
                }
            }

            RaisePropertyChanged(nameof(LevelCount));
            RegisterHistoryChange();
        }

        private void AttachLevel(WorlddropLevelData level)
        {
            if (level == null || !_attachedLevels.Add(level))
            {
                return;
            }

            level.PropertyChanged += Level_PropertyChanged;
            level.Items.CollectionChanged += Items_CollectionChanged;
            foreach (var item in level.Items)
            {
                AttachItem(item);
            }
        }

        private void DetachLevel(WorlddropLevelData level)
        {
            if (level == null || !_attachedLevels.Remove(level))
            {
                return;
            }

            level.PropertyChanged -= Level_PropertyChanged;
            level.Items.CollectionChanged -= Items_CollectionChanged;
            foreach (var item in level.Items)
            {
                DetachItem(item);
            }
        }

        private void AttachItem(WorlddropItemData item)
        {
            if (item == null || !_attachedItems.Add(item))
            {
                return;
            }

            item.PropertyChanged += Item_PropertyChanged;
        }

        private void DetachItem(WorlddropItemData item)
        {
            if (item == null || !_attachedItems.Remove(item))
            {
                return;
            }

            item.PropertyChanged -= Item_PropertyChanged;
        }

        private void DetachAllHistoryHandlers()
        {
            foreach (var item in _attachedItems.ToList())
            {
                DetachItem(item);
            }

            foreach (var level in _attachedLevels.ToList())
            {
                DetachLevel(level);
            }
        }

        private void Level_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WorlddropLevelData.Level))
            {
                RegisterHistoryChange();
            }
        }

        private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                foreach (var item in _attachedItems.ToList())
                {
                    DetachItem(item);
                }
                foreach (var level in _attachedLevels)
                {
                    foreach (var item in level.Items)
                    {
                        AttachItem(item);
                    }
                }
            }

            if (e.OldItems != null)
            {
                foreach (WorlddropItemData item in e.OldItems)
                {
                    DetachItem(item);
                }
            }

            if (e.NewItems != null)
            {
                foreach (WorlddropItemData item in e.NewItems)
                {
                    AttachItem(item);
                }
            }

            RegisterHistoryChange();
        }

        private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(WorlddropItemData.ItemCode) || e.PropertyName == nameof(WorlddropItemData.DropWeight))
            {
                RegisterHistoryChange();
            }
        }

        private class WorlddropSnapshot
        {
            public int SelectedLevelIndex { get; set; }

            public List<WorlddropLevelSnapshot> Levels { get; set; }
        }

        private class WorlddropLevelSnapshot
        {
            public int Level { get; set; }

            public List<WorlddropItemSnapshot> Items { get; set; }
        }

        private class WorlddropItemSnapshot
        {
            public int ItemCode { get; set; }

            public int DropWeight { get; set; }
        }

        #endregion

        /// <summary>
        /// 保存数据
        /// </summary>
        [Command]
        public void OnSave()
        {
            if (LevelList == null || LevelList.Count == 0)
            {
                AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_NoDataToSave"), true);
                return;
            }

            // 按等级排序
            var sortedList = LevelList.OrderBy(x => x.Level).ToList();

            StringBuilder bui = new StringBuilder("#PVF_File\r\n[world drop]\r\n");
            foreach (var level in sortedList)
            {
                bui.AppendLine($"\t{level.Level}\t0");
                foreach (var item in level.Items)
                {
                    bui.AppendLine($"\t{item.ItemCode}\t{item.DropWeight}");
                }
                bui.AppendLine("\t-1");
            }
            bui.AppendLine("[/world drop]");

            Pvf.SaveFileText(WorlddropFileName, bui.ToString());
            AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_SaveSuccess"));
        }

        #region 等级操作

        /// <summary>
        /// 插入等级
        /// </summary>
        [Command]
        public void OnInsertLevel(Window owner)
        {
            // 默认等级：如果有选中的等级，则在其后插入；否则插入到末尾
            int defaultLevel = 1;
            int insertIndex = LevelList.Count;

            if (SelectedLevel != null)
            {
                insertIndex = LevelList.IndexOf(SelectedLevel) + 1;
                defaultLevel = SelectedLevel.Level + 1;
            }
            else if (LevelList.Count > 0)
            {
                defaultLevel = LevelList.Max(x => x.Level) + 1;
            }

            // 获取已存在的等级
            var existingLevels = new HashSet<int>(LevelList.Select(x => x.Level));

            // 弹出对话框
            var dialog = new WorlddropInsertLevelDialog(defaultLevel, existingLevels)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() == true && dialog.ResultLevels != null && dialog.ResultLevels.Count > 0)
            {
                // 按等级排序后插入
                var sortedLevels = dialog.ResultLevels.OrderBy(x => x).ToList();
                WorlddropLevelData lastInserted = null;

                ExecuteHistoryAction(() =>
                {
                    foreach (var level in sortedLevels)
                    {
                        var levelData = new WorlddropLevelData(level);
                        LevelList.Add(levelData);
                        lastInserted = levelData;
                    }

                    // 选中最后插入的等级
                    if (lastInserted != null)
                    {
                        SelectedLevel = lastInserted;
                    }

                    RaisePropertyChanged(nameof(LevelCount));
                });

                if (sortedLevels.Count == 1)
                {
                    AppCore.Logger.Success(string.Format(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_InsertLevelSuccess") ?? "成功插入等级 {0}",
                        sortedLevels[0]));
                }
                else
                {
                    AppCore.Logger.Success(string.Format(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_InsertLevelRangeSuccess") ?? "成功插入 {0} 个等级（{1} - {2}）",
                        sortedLevels.Count, sortedLevels.First(), sortedLevels.Last()));
                }
            }
        }

        /// <summary>
        /// 删除选中等级
        /// </summary>
        [Command]
        public void OnDeleteLevel()
        {
            if (SelectedLevel == null)
            {
                return;
            }

            if (AppCore.Logger.ShowDialogResult(MessageBoxService,
                string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeleteLevelConfirm"), SelectedLevel.Level)) != MessageResult.Yes)
            {
                return;
            }

            ExecuteHistoryAction(() =>
            {
                LevelList.Remove(SelectedLevel);
                SelectedLevel = LevelList.FirstOrDefault();
                RaisePropertyChanged(nameof(LevelCount));
            });
        }

        /// <summary>
        /// 从其他等级复制
        /// </summary>
        [Command]
        public void OnCopyFromLevel(Window owner)
        {
            if (LevelList.Count < 2)
            {
                AppCore.ShowMsg(MessageBoxService, AppSetting.Instance.GetIlogger()?.GetStr("mess_NeedMoreLevels"), true);
                return;
            }

            // 弹出选择等级对话框（传入所有等级数据）
            var dialog = new WorlddropCopyLevelDialog(LevelList.ToList())
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() == true &&
                dialog.SourceLevels != null && dialog.SourceLevels.Count > 0 &&
                dialog.TargetLevels != null && dialog.TargetLevels.Count > 0)
            {
                int totalItemsAdded = 0;
                int totalSourceItems = 0;

                // 获取源等级的所有物品
                var sourceLevels = LevelList.Where(x => dialog.SourceLevels.Contains(x.Level)).ToList();
                var itemsToAdd = new List<WorlddropItemData>();

                foreach (var sourceLevel in sourceLevels)
                {
                    foreach (var item in sourceLevel.Items)
                    {
                        itemsToAdd.Add(item.Clone());
                        totalSourceItems++;
                    }
                }

                List<WorlddropLevelData> targetLevels = null;
                ExecuteHistoryAction(() =>
                {
                    // 将物品添加到所有目标等级
                    targetLevels = LevelList.Where(x => dialog.TargetLevels.Contains(x.Level)).ToList();
                    foreach (var targetLevel in targetLevels)
                    {
                        foreach (var item in itemsToAdd)
                        {
                            targetLevel.Items.Add(item.Clone());
                            totalItemsAdded++;
                        }
                        targetLevel.UpdateItemCount();
                    }
                });

                // 显示成功消息
                AppCore.Logger.Success(string.Format(
                    AppSetting.Instance.GetIlogger()?.GetStr("mess_CopyToMultipleLevelsSuccess") ??
                    "已从 {0} 个源等级（共 {1} 个物品）复制到 {2} 个目标等级（共添加 {3} 条记录）",
                    sourceLevels.Count, totalSourceItems, targetLevels.Count, totalItemsAdded));
            }
        }

        #endregion

        #region 物品操作

        /// <summary>
        /// 添加物品
        /// </summary>
        [Command]
        public void OnAddItem(Window owner)
        {
            if (SelectedLevel == null)
            {
                return;
            }

            var code = AppCore.ShowItemCodeSelectView(
                AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectItem"),
                owner,
                new List<string> { "equipment", "stackable" },
                true);

            if (code != null)
            {
                ExecuteHistoryAction(() =>
                {
                    var item = new WorlddropItemData(code.Value, BatchWeightValue);
                    SelectedLevel.Items.Add(item);
                    SelectedLevel.UpdateItemCount();
                });
            }
        }

        /// <summary>
        /// 批量添加物品
        /// </summary>
        [Command]
        public void OnBatchAddItem(Window owner)
        {
            if (SelectedLevel == null)
            {
                return;
            }

            var dialog = new WorlddropBatchAddDialog(BatchWeightValue)
            {
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() == true && dialog.Result != null)
            {
                if (dialog.ApplyToLevelRange)
                {
                    // 应用到等级区间
                    int addedCount = 0;
                    var levelsInRange = LevelList.Where(l => l.Level >= dialog.FromLevel && l.Level <= dialog.ToLevel).ToList();

                    if (levelsInRange.Count == 0)
                    {
                        AppCore.ShowMsg(MessageBoxService,
                            string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoLevelsInRange") ?? "等级区间 {0}-{1} 中没有找到等级",
                            dialog.FromLevel, dialog.ToLevel), true);
                        return;
                    }

                    ExecuteHistoryAction(() =>
                    {
                        foreach (var level in levelsInRange)
                        {
                            foreach (var item in dialog.Result)
                            {
                                level.Items.Add(item.Clone());
                                addedCount++;
                            }
                            level.UpdateItemCount();
                        }
                    });

                    AppCore.Logger.Success(string.Format(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchAddToRangeSuccess") ?? "成功向等级 {0}-{1} 的 {2} 个等级添加了 {3} 个物品（共 {4} 条记录）",
                        dialog.FromLevel, dialog.ToLevel, levelsInRange.Count, dialog.Result.Count, addedCount));
                }
                else
                {
                    // 仅添加到当前等级
                    ExecuteHistoryAction(() =>
                    {
                        foreach (var item in dialog.Result)
                        {
                            SelectedLevel.Items.Add(item);
                        }
                        SelectedLevel.UpdateItemCount();
                    });
                    AppCore.Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchAddSuccess"), dialog.Result.Count));
                }
            }
        }

        /// <summary>
        /// 删除选中物品
        /// </summary>
        [Command]
        public void OnDeleteItem()
        {
            if (SelectedLevel == null || SelectedItems == null || !SelectedItems.Any())
            {
                return;
            }

            if (AppCore.Logger.ShowDialogResult(MessageBoxService,
                string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DeleteItemConfirm"), SelectedItems.Count)) != MessageResult.Yes)
            {
                return;
            }

            var itemsToRemove = SelectedItems.ToList();
            ExecuteHistoryAction(() =>
            {
                foreach (var item in itemsToRemove)
                {
                    SelectedLevel.Items.Remove(item);
                }
            });
        }

        /// <summary>
        /// 批量设置权重
        /// </summary>
        [Command]
        public void OnBatchSetWeight()
        {
            if (SelectedItems == null || !SelectedItems.Any())
            {
                return;
            }

            var selectedItems = SelectedItems.ToList();
            ExecuteHistoryAction(() =>
            {
                foreach (var item in selectedItems)
                {
                    item.DropWeight = BatchWeightValue;
                }
            });

            AppCore.Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BatchSetWeightSuccess"), selectedItems.Count, BatchWeightValue));
        }

        #endregion
    }
}
