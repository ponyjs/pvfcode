using System.Collections.Generic;
using System.Linq;
using System.Windows;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using PvfCode.ViewModels.independent_drop;
using PvfCode.ViewModels.independent_drop.Enums;

namespace PvfCode.Views.independent_drop
{
    /// <summary>
    /// 批量修改独立掉落
    /// </summary>
    public partial class ViewBatchEditDrop : ThemedWindow
    {
        public ViewBatchEditDrop(List<DropListRowData> selectedItems, Dictionary<int, string> characTypeDic)
        {
            var vm = new BatchEditDropViewModel(selectedItems, characTypeDic);
            this.DataContext = vm;
            InitializeComponent();
        }
    }

    /// <summary>
    /// 批量修改独立掉落 ViewModel
    /// </summary>
    public class BatchEditDropViewModel : ViewModelBase
    {
        private readonly List<DropListRowData> _selectedItems;

        /// <summary>
        /// 选中数量
        /// </summary>
        public int SelectedCount => _selectedItems?.Count ?? 0;

        /// <summary>
        /// 职业类型字典
        /// </summary>
        public Dictionary<int, string> CharacTypeDic { get; }

        /// <summary>
        /// 掉落类型是否允许修改（选中项掉落类型一致时才允许）
        /// </summary>
        public bool DropTypeCanEdit { get; }

        #region 掉落类型

        public bool DropTypeEnabled
        {
            get { return GetProperty(() => DropTypeEnabled); }
            set { SetProperty(() => DropTypeEnabled, value); }
        }

        public DropType DropTypeValue
        {
            get { return GetProperty(() => DropTypeValue); }
            set { SetProperty(() => DropTypeValue, value); }
        }

        #endregion

        #region 职业限制

        public bool CharacTypeEnabled
        {
            get { return GetProperty(() => CharacTypeEnabled); }
            set { SetProperty(() => CharacTypeEnabled, value); }
        }

        public int CharacTypeValue
        {
            get { return GetProperty(() => CharacTypeValue); }
            set { SetProperty(() => CharacTypeValue, value); }
        }

        #endregion

        #region 等级范围

        public bool LevelRangeEnabled
        {
            get { return GetProperty(() => LevelRangeEnabled); }
            set { SetProperty(() => LevelRangeEnabled, value); }
        }

        public int LevelMinValue
        {
            get { return GetProperty(() => LevelMinValue); }
            set { SetProperty(() => LevelMinValue, value); }
        }

        public int LevelMaxValue
        {
            get { return GetProperty(() => LevelMaxValue); }
            set { SetProperty(() => LevelMaxValue, value); }
        }

        #endregion

        #region 掉落概率

        public bool DropRate1Enabled
        {
            get { return GetProperty(() => DropRate1Enabled); }
            set { SetProperty(() => DropRate1Enabled, value); }
        }

        public float DropRate1Value
        {
            get { return GetProperty(() => DropRate1Value); }
            set { SetProperty(() => DropRate1Value, value); }
        }

        public bool DropRate2Enabled
        {
            get { return GetProperty(() => DropRate2Enabled); }
            set { SetProperty(() => DropRate2Enabled, value); }
        }

        public float DropRate2Value
        {
            get { return GetProperty(() => DropRate2Value); }
            set { SetProperty(() => DropRate2Value, value); }
        }

        public bool DropRate3Enabled
        {
            get { return GetProperty(() => DropRate3Enabled); }
            set { SetProperty(() => DropRate3Enabled, value); }
        }

        public float DropRate3Value
        {
            get { return GetProperty(() => DropRate3Value); }
            set { SetProperty(() => DropRate3Value, value); }
        }

        public bool DropRate4Enabled
        {
            get { return GetProperty(() => DropRate4Enabled); }
            set { SetProperty(() => DropRate4Enabled, value); }
        }

        public float DropRate4Value
        {
            get { return GetProperty(() => DropRate4Value); }
            set { SetProperty(() => DropRate4Value, value); }
        }

        public bool DropRate5Enabled
        {
            get { return GetProperty(() => DropRate5Enabled); }
            set { SetProperty(() => DropRate5Enabled, value); }
        }

        public float DropRate5Value
        {
            get { return GetProperty(() => DropRate5Value); }
            set { SetProperty(() => DropRate5Value, value); }
        }

        #endregion

        #region 掉落数量

        public bool DropNumber1Enabled
        {
            get { return GetProperty(() => DropNumber1Enabled); }
            set { SetProperty(() => DropNumber1Enabled, value); }
        }

        public int DropNumber1Value
        {
            get { return GetProperty(() => DropNumber1Value); }
            set { SetProperty(() => DropNumber1Value, value); }
        }

        public bool DropNumber2Enabled
        {
            get { return GetProperty(() => DropNumber2Enabled); }
            set { SetProperty(() => DropNumber2Enabled, value); }
        }

        public int DropNumber2Value
        {
            get { return GetProperty(() => DropNumber2Value); }
            set { SetProperty(() => DropNumber2Value, value); }
        }

        public bool DropNumber3Enabled
        {
            get { return GetProperty(() => DropNumber3Enabled); }
            set { SetProperty(() => DropNumber3Enabled, value); }
        }

        public int DropNumber3Value
        {
            get { return GetProperty(() => DropNumber3Value); }
            set { SetProperty(() => DropNumber3Value, value); }
        }

        public bool DropNumber4Enabled
        {
            get { return GetProperty(() => DropNumber4Enabled); }
            set { SetProperty(() => DropNumber4Enabled, value); }
        }

        public int DropNumber4Value
        {
            get { return GetProperty(() => DropNumber4Value); }
            set { SetProperty(() => DropNumber4Value, value); }
        }

        public bool DropNumber5Enabled
        {
            get { return GetProperty(() => DropNumber5Enabled); }
            set { SetProperty(() => DropNumber5Enabled, value); }
        }

        public int DropNumber5Value
        {
            get { return GetProperty(() => DropNumber5Value); }
            set { SetProperty(() => DropNumber5Value, value); }
        }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public BatchEditDropViewModel(List<DropListRowData> selectedItems, Dictionary<int, string> characTypeDic)
        {
            _selectedItems = selectedItems;
            CharacTypeDic = characTypeDic;

            // 检测选中项的掉落类型是否一致
            if (selectedItems != null && selectedItems.Count > 0)
            {
                var firstDropType = selectedItems[0].DropType;
                DropTypeCanEdit = selectedItems.All(x => x.DropType == firstDropType);
                DropTypeValue = firstDropType;
            }
            else
            {
                DropTypeCanEdit = false;
                DropTypeValue = DropType.List;
            }

            // 初始化默认值
            CharacTypeValue = -1;
            LevelMinValue = 0;
            LevelMaxValue = 0;
            DropRate1Value = 100;
            DropRate2Value = 100;
            DropRate3Value = 100;
            DropRate4Value = 100;
            DropRate5Value = 100;
            DropNumber1Value = 1;
            DropNumber2Value = 1;
            DropNumber3Value = 1;
            DropNumber4Value = 1;
            DropNumber5Value = 1;
        }

        /// <summary>
        /// 应用修改
        /// </summary>
        [Command]
        public void OnApply(ThemedWindow win)
        {
            if (_selectedItems == null || _selectedItems.Count == 0)
            {
                win.DialogResult = false;
                return;
            }

            foreach (var item in _selectedItems)
            {
                if (DropTypeEnabled)
                    item.DropType = DropTypeValue;

                if (CharacTypeEnabled)
                    item.CharacType = CharacTypeValue;

                if (LevelRangeEnabled)
                {
                    item.LevelMin = LevelMinValue;
                    item.LevelMax = LevelMaxValue;
                }

                if (DropRate1Enabled)
                    item.PercentageDropGrade1 = DropRate1Value;

                if (DropRate2Enabled)
                    item.PercentageDropGrade2 = DropRate2Value;

                if (DropRate3Enabled)
                    item.PercentageDropGrade3 = DropRate3Value;

                if (DropRate4Enabled)
                    item.PercentageDropGrade4 = DropRate4Value;

                if (DropRate5Enabled)
                    item.PercentageDropGrade5 = DropRate5Value;

                if (DropNumber1Enabled)
                    item.DropGrade1Number = DropNumber1Value;

                if (DropNumber2Enabled)
                    item.DropGrade2Number = DropNumber2Value;

                if (DropNumber3Enabled)
                    item.DropGrade3Number = DropNumber3Value;

                if (DropNumber4Enabled)
                    item.DropGrade4Number = DropNumber4Value;

                if (DropNumber5Enabled)
                    item.DropGrade5Number = DropNumber5Value;
            }

            win.DialogResult = true;
        }

        /// <summary>
        /// 取消
        /// </summary>
        [Command]
        public void OnCancel(ThemedWindow win)
        {
            win.DialogResult = false;
        }
    }
}
