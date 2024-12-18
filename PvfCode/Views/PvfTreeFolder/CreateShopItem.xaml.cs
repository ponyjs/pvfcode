using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using PvfCode.Services.PvfParsingNew;
using PvfCode.ViewModels.TreeFolder;
using static PvfCode.Views.PvfTreeFolder.CreateShopItemViewModel;

namespace PvfCode.Views.PvfTreeFolder
{
    /// <summary>
    /// Interaction logic for CreateShopItem.xaml
    /// </summary>
    public partial class CreateShopItem : ThemedWindow
    {
        public CreateShopItem(List<string> files)
        {
            this.DataContext = new CreateShopItemViewModel(files);
            InitializeComponent();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            App.Current.MainWindow?.Activate();
        }
    }

    public class CreateShopItemViewModel : ViewModelBase
    {
        private const string shopFileNmae = "etc/newcashshop.etc";
        private readonly List<string> Files;

        public int Price
        {
            get { return GetProperty(() => Price); }
            set { SetProperty(() => Price, value); }
        }

        public int ItemCount
        {
            get { return GetProperty(() => ItemCount); }
            set { SetProperty(() => ItemCount, value); }
        }

        public Visibility ItemCountVisibility
        {
            get
            {
                switch (this.Type)
                {
                    case ShopSectionType.package:
                        return Visibility.Collapsed;

                    default:
                        return Visibility.Visible;
                }
            }
        }

        public ShopSectionType Type
        {
            get { return GetProperty(() => Type); }
            set { SetProperty(() => Type, value); this.RaisePropertyChanged(nameof(ItemCountVisibility)); }
        }

        public CreateShopItemViewModel(List<string> files)
        {
            this.Files = files;
        }

        [Command]
        public async void OnOk(Window win)
        {
            var files = AppCore.ViewModelBase.PVF.GetFiles(Files);
            StringBuilder bui = new StringBuilder();

            var maxId = GetMaxId(Type);
            int num = 0;
            foreach (var item in files)
            {
                maxId++;
                if (item.ItemCode != null)
                {
                    switch (Type)
                    {
                        case ShopSectionType.package:
                            bui.AppendLine($"{maxId}\t{item.ItemCode}\t0\t0\t{Price}\t``\t4\t0\t-1\t-1");
                            break;

                        default:
                            bui.AppendLine($"{maxId}\t{item.ItemCode}\t{ItemCount}\t0\t0\t{Price}\t``\t0\t0");
                            break;
                    }
                    num++;
                }
            }

            var text = AppCore.ViewModelBase.PVF.GetFileText(shopFileNmae);
            var endSectionName = $"[/{GetSectionName()}]";
            if (!text.Contains(endSectionName))
                throw new Exception("未能找到结束标签：" + endSectionName);
            string newText = text.Insert(text.LastIndexOf(endSectionName), Environment.NewLine + bui.ToString() + Environment.NewLine);

            AppCore.ViewModelBase.PVF.SaveFileText(shopFileNmae, newText);

            AppCore.Logger.ShowNotification(new LoggerBase.NotificationViewModel(AppSetting.Instance.AppName, $"已生成：{num}行。", Res.Instance.VisualStudioBlendLogo2015Pre_16x));
            win?.Close();
        }

        private string GetSectionName()
        {
            switch (this.Type)
            {
                default:
                    return $"{this.Type.ToString()}";
            }
            //return "";
        }

        private int GetMaxId(ShopSectionType createType)
        {
            string sectionName = GetSectionName();
            int len = 9;
            switch (createType)
            {
                case ShopSectionType.package:
                    len = 10;
                    break;

                default:

                    break;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            var shopFile = pvf.GetFile("etc/newcashshop.etc");
            if (!shopFile.GetSectionIntArray(pvf, $"[{sectionName}]", out var ids))
                throw new Exception($"未能获取到节点：[{sectionName}]");

            var groupedNumbers = ids
                .Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / len)
                .Select(x => x.Select(v => v.Value).ToList())
                .ToList();
            //获取 groupedNumbers 中的最大值

            var allValuesFlattened = groupedNumbers
                .SelectMany(group => group);

            var globalMaxValue = allValuesFlattened.Max();
            //var firstNumbers = groupedNumbers.Select(x => x.First()).ToList();
            //var maxNumber = firstNumbers.Max() + 1;
            var maxNumber = globalMaxValue + 1;
            return maxNumber;
        }
    }

    /// <summary>
    /// 生成类型
    /// </summary>
    public enum ShopSectionType
    {
        /// <summary>
        /// 默认
        /// </summary>
        item,

        /// <summary>
        /// 礼包
        /// </summary>
        premium,

        creature,
        package
    }
}