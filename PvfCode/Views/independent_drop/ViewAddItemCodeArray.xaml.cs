using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using PvfCode.ViewModels.independent_drop.DropList;

namespace PvfCode.Views.independent_drop
{
    /// <summary>
    /// Interaction logic for ViewAddItemCodeArray.xaml
    /// </summary>
    public partial class ViewAddItemCodeArray : ThemedWindow
    {
        internal List<ListItem> Result;

        public ViewAddItemCodeArray()
        {
            ViewAddItemCodeArrayViewModel viewAddItemCodeArrayViewModel = new ViewAddItemCodeArrayViewModel();
            this.DataContext = viewAddItemCodeArrayViewModel;
            InitializeComponent();
        }
    }

    public class ViewAddItemCodeArrayViewModel : ViewModelBase
    {
        /// <summary>
        /// 代码字符串
        /// </summary>
        public string Str
        {
            get { return GetProperty(() => Str); }
            set { SetProperty(() => Str, value); YesButtonIsEnable = !string.IsNullOrEmpty(value); }
        }

        /// <summary>
        /// 权重
        /// </summary>
        public int DropWeight
        {
            get { return GetProperty(() => DropWeight); }
            set { SetProperty(() => DropWeight, value); }
        }

        public bool YesButtonIsEnable
        {
            get { return GetProperty(() => YesButtonIsEnable); }
            set { SetProperty(() => YesButtonIsEnable, value); }
        }

        public bool CheckItemCodeAny
        {
            get { return GetProperty(() => CheckItemCodeAny); }
            set { SetProperty(() => CheckItemCodeAny, value); }
        }

        /// <summary>
        /// 去重复
        /// </summary>
        public bool RemoveRepeat
        {
            get { return GetProperty(() => CheckItemCodeAny); }
            set { SetProperty(() => CheckItemCodeAny, value); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="close"></param>
        public ViewAddItemCodeArrayViewModel()
        {
            DropWeight = 1000;
            RemoveRepeat = true;
            this.CheckItemCodeAny = true;
            this.Str = "100300011\t100300012\t100300013\t100300014\t100300015";
        }

        /// <summary>
        /// 将输入的代码转换为掉落集合
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        private List<ListItem> ToData(out string err)
        {
            err = null;
            StringBuilder error = new StringBuilder();
            List<ListItem> list = new List<ListItem>();

            IEnumerable<string> arr = this.Str.Split("\t", options: StringSplitOptions.RemoveEmptyEntries);
            if (this.RemoveRepeat)
            {
                arr = arr.ToHashSet();
            }
            var pvf = AppCore.ViewModelBase.PVF;
            List<string> lstNames = new List<string>() { "equipment", "stackable" };

            foreach (var item in arr)
            {
                if (!int.TryParse(item, out int val))
                {
                    error.AppendLine($"错误：{item}非数字");
                    continue;
                }

                if (this.CheckItemCodeAny)
                {
                    if (pvf.ListFileTable.ItemCodeConvertFilePath(lstNames, val) == null)
                    {
                        error.AppendLine($"错误：{item} 在装备和道具中找不到该代码");
                    }
                    else
                    {
                        list.Add(new ListItem
                        {
                            ItemCode = val,
                            DropWeight = DropWeight,
                        });
                    }
                }
                else
                {
                    list.Add(new ListItem
                    {
                        ItemCode = val,
                        DropWeight = DropWeight,
                    });
                }
            }
            err = error.ToString();
            return list;
        }

        [Command]
        public void OnYes(ViewAddItemCodeArray win)
        {
            var list = ToData(out string err);

            if (list.Count > 0)
            {
                win.Result = list;
                win.DialogResult = true;
            }
            if (!string.IsNullOrEmpty(err))
            {
                var command = new DelegateCommand<string>(it => ShowError(err));
                AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel<string>(AppSetting.Instance.AppName, "批量添加独立掉落时有一些错误您应当阅读", AppSetting.Instance.GetRes()?.VisualStudioBlendLogo2015Pre_16x, "详情", command));
            }
        }

        private void ShowError(string err)
        {
            AppCore.ShowDefaultScriptEditorWindow(new ViewScriptEditorViewModel("批量添加独立掉落代码错误信息", err));
        }

        [Command]
        public void OnCancel(ThemedWindow win)
        {
            win.DialogResult = false;
        }
    }
}