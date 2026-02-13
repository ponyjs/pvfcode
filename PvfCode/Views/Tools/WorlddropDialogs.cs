using DevExpress.Xpf.Core;
using PvfCode.ViewModels.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.Views.Tools
{
    /// <summary>
    /// 从其他等级复制对话框
    /// </summary>
    public partial class WorlddropCopyLevelDialog : ThemedWindow
    {
        public List<int> SourceLevels { get; private set; }
        public List<int> TargetLevels { get; private set; }
        private List<WorlddropLevelData> _allLevelDataList;

        public WorlddropCopyLevelDialog(List<WorlddropLevelData> allLevelDataList)
        {
            InitializeComponent();
            _allLevelDataList = allLevelDataList;

            // 两个表格都显示所有等级
            gridSourceLevels.ItemsSource = allLevelDataList;
            gridTargetLevels.ItemsSource = allLevelDataList;

            // 监听选择变化
            gridSourceLevels.SelectionChanged += GridSourceLevels_SelectionChanged;
            gridTargetLevels.SelectionChanged += GridTargetLevels_SelectionChanged;
        }

        private void GridSourceLevels_SelectionChanged(object sender, DevExpress.Xpf.Grid.GridSelectionChangedEventArgs e)
        {
            txtSourceSelectedCount.Text = gridSourceLevels.SelectedItems.Count.ToString();
        }

        private void GridTargetLevels_SelectionChanged(object sender, DevExpress.Xpf.Grid.GridSelectionChangedEventArgs e)
        {
            txtTargetSelectedCount.Text = gridTargetLevels.SelectedItems.Count.ToString();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            // 验证源等级选择
            if (gridSourceLevels.SelectedItems.Count == 0)
            {
                MessageBox.Show(
                    AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectSourceLevel") ?? "请至少选择一个源等级",
                    "提示",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // 验证目标等级选择
            if (gridTargetLevels.SelectedItems.Count == 0)
            {
                MessageBox.Show(
                    AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectTargetLevel") ?? "请至少选择一个目标等级",
                    "提示",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // 获取源等级
            SourceLevels = new List<int>();
            foreach (WorlddropLevelData item in gridSourceLevels.SelectedItems)
            {
                SourceLevels.Add(item.Level);
            }

            // 获取目标等级
            TargetLevels = new List<int>();
            foreach (WorlddropLevelData item in gridTargetLevels.SelectedItems)
            {
                TargetLevels.Add(item.Level);
            }

            // 检查源和目标是否有重叠
            var overlap = SourceLevels.Intersect(TargetLevels).ToList();
            if (overlap.Count > 0)
            {
                var result = MessageBox.Show(
                    string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_SourceTargetOverlap") ??
                        "源等级和目标等级有重叠（等级：{0}），这些等级将被跳过。是否继续？",
                        string.Join(", ", overlap)),
                    "提示",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                // 从目标等级中移除重叠的等级
                TargetLevels = TargetLevels.Except(overlap).ToList();

                if (TargetLevels.Count == 0)
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_NoValidTargetLevel") ?? "移除重叠后没有有效的目标等级",
                        "提示",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }

    /// <summary>
    /// 批量添加物品对话框
    /// </summary>
    public partial class WorlddropBatchAddDialog : ThemedWindow
    {
        public List<WorlddropItemData> Result { get; private set; }
        public bool ApplyToLevelRange { get; private set; }
        public int FromLevel { get; private set; }
        public int ToLevel { get; private set; }
        private int _defaultWeight;

        public WorlddropBatchAddDialog(int defaultWeight)
        {
            InitializeComponent();
            _defaultWeight = defaultWeight;
            txtWeight.Text = defaultWeight.ToString();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodes.Text))
            {
                return;
            }

            if (!int.TryParse(txtWeight.Text, out int weight))
            {
                weight = _defaultWeight;
            }

            // 检查是否应用到等级区间
            ApplyToLevelRange = chkApplyToRange.IsChecked == true;
            if (ApplyToLevelRange)
            {
                if (!int.TryParse(txtFromLevel.Text, out int fromLevel) ||
                    !int.TryParse(txtToLevel.Text, out int toLevel))
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_InvalidLevelRange") ?? "请输入有效的等级区间",
                        "错误",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (fromLevel > toLevel)
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_FromLevelGreaterThanToLevel") ?? "起始等级不能大于结束等级",
                        "错误",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                FromLevel = fromLevel;
                ToLevel = toLevel;
            }

            Result = new List<WorlddropItemData>();
            var lines = txtCodes.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var parts = line.Split(new[] { '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0)
                    continue;

                // 解析物品代码
                if (!int.TryParse(parts[0].Trim(), out int itemCode))
                    continue;

                // 解析权重（如果提供了第二个参数）
                int itemWeight = weight; // 默认使用全局权重
                if (parts.Length >= 2 && int.TryParse(parts[1].Trim(), out int customWeight))
                {
                    itemWeight = customWeight;
                }

                Result.Add(new WorlddropItemData(itemCode, itemWeight));
            }

            if (Result.Count > 0)
            {
                DialogResult = true;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }

    /// <summary>
    /// 插入等级对话框
    /// </summary>
    public partial class WorlddropInsertLevelDialog : ThemedWindow
    {
        public List<int> ResultLevels { get; private set; }
        private HashSet<int> _existingLevels;

        public WorlddropInsertLevelDialog(int defaultLevel, HashSet<int> existingLevels)
        {
            InitializeComponent();
            _existingLevels = existingLevels;

            spinSingleLevel.Value = defaultLevel;
            spinFromLevel.Value = defaultLevel;
            spinToLevel.Value = defaultLevel + 9;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            ResultLevels = new List<int>();

            if (rbSingle.IsChecked == true)
            {
                // 单个等级
                int level = (int)spinSingleLevel.Value;

                if (level < 1)
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_InvalidLevelNumber") ?? "请输入有效的等级号（大于0的整数）",
                        "提示",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (_existingLevels.Contains(level))
                {
                    MessageBox.Show(
                        string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LevelAlreadyExists") ?? "等级 {0} 已存在！", level),
                        "提示",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                ResultLevels.Add(level);
            }
            else
            {
                // 等级区间
                int fromLevel = (int)spinFromLevel.Value;
                int toLevel = (int)spinToLevel.Value;

                if (fromLevel < 1 || toLevel < 1)
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_InvalidLevelNumber") ?? "请输入有效的等级号（大于0的整数）",
                        "提示",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (fromLevel > toLevel)
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_FromLevelGreaterThanToLevel") ?? "起始等级不能大于结束等级",
                        "提示",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // 收集要插入的等级（跳过已存在的）
                var skippedLevels = new List<int>();
                for (int i = fromLevel; i <= toLevel; i++)
                {
                    if (_existingLevels.Contains(i))
                    {
                        skippedLevels.Add(i);
                    }
                    else
                    {
                        ResultLevels.Add(i);
                    }
                }

                if (ResultLevels.Count == 0)
                {
                    MessageBox.Show(
                        AppSetting.Instance.GetIlogger()?.GetStr("mess_AllLevelsExist") ?? "区间内所有等级都已存在！",
                        "提示",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // 如果有跳过的等级，提示用户
                if (skippedLevels.Count > 0)
                {
                    var result = MessageBox.Show(
                        string.Format(
                            AppSetting.Instance.GetIlogger()?.GetStr("mess_SomeLevelsExist") ??
                            "以下等级已存在将被跳过：{0}\n\n是否继续插入其他 {1} 个等级？",
                            string.Join(", ", skippedLevels),
                            ResultLevels.Count),
                        "提示",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result != MessageBoxResult.Yes)
                    {
                        return;
                    }
                }
            }

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
