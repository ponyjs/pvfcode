using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WinCopies.Util;

namespace PvfCode.Views.Tools
{
    /// <summary>
    /// WorlddropTool.xaml 的交互逻辑
    /// </summary>
    public partial class WorlddropTool : ThemedWindow
    {
        public WorlddropTool()
        {
            this.DataContext = new WorlddropToolVm();
            InitializeComponent();
        }
    }

    internal class WorlddropToolVm : ViewModelBase
    {
        private const string WorlddropFileName = "etc/worlddrop.etc";

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        public int DeleteLevelMin
        {
            get { return GetProperty(() => DeleteLevelMin); }
            set { SetProperty(() => DeleteLevelMin, value); }
        }

        public int DeleteLevelMax
        {
            get { return GetProperty(() => DeleteLevelMax); }
            set { SetProperty(() => DeleteLevelMax, value); }
        }

        public string DeleteInputValue
        {
            get { return GetProperty(() => DeleteInputValue); }
            set { SetProperty(() => DeleteInputValue, value); }
        }

        public WorlddropToolVm()
        {
            DeleteLevelMax = 200;
            DeleteLevelMin = 1;
        }

        [Command]
        public void OnDelete()
        {
            if (string.IsNullOrEmpty(this.DeleteInputValue))
            {
                AppCore.ShowMsg("请先输入要删除的代码"); return;
            }
            var targetCodes = DeleteInputValueConvertCodes();
            if (targetCodes.Count == 0)
                throw new Exception("没有符合条件的代码！");
            if (!Pvf.FileAny(WorlddropFileName))
                throw new Exception("全局掉落文件不存在！");
            var file = Pvf.GetFile(WorlddropFileName);
            if (!file.GetSectionIntArray(this.Pvf, "[world drop]", out var arr))
                throw new Exception("全局掉落文件不存在:[world drop]节点");
            //arr是 List<int>
            //以 -1分割
            var index = 0;

            Dictionary<int, List<int>> dropLevelList = new();
            List<int> list = new();
            int level = 0;
            int num = 0;
            foreach (var item in arr)
            {
                if (item == -1)
                {
                    list = new ();
                    num = 0;
                    index++;
                    continue;
                }
                num++;
                if (num == 1)
                {
                    level = item;
                    continue;
                }
                else if (num == 2)
                {
                    dropLevelList.Add(level, list);
                }
                else
                {
                    list.Add(item);
                }
            }
            Dictionary<int, List<KeyValuePair<int, int>>> dropLevelList2 = new();
            //然后再重新分割
            foreach (var item in dropLevelList)
            {
                if (item.Value.Count % 2 == 0)
                    dropLevelList2.Add(item.Key, ConvertToKeyValuePairs(item.Value));
                else
                    throw new Exception($"等级：{item.Key}的代码数量异常无法分配为2个一组。请检查源数据！");
            }
            //然后再删除
            foreach (var item in dropLevelList2)
            {
                if (item.Key >= DeleteLevelMin && item.Key <= DeleteLevelMax)
                {
                    var codes = item.Value;
                    foreach (var item2 in targetCodes)
                    {
                        foreach (var item3 in codes.ToArray())
                        {
                            if (item3.Key == item2)
                            {
                                codes.Remove(item3);
                            }
                        }
                    }
                }
            }
            //dropLevelList2 排序 按key 从小到大排序
            var dropLevelList3 = dropLevelList2.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
            StringBuilder bui = new StringBuilder("#PVF_File\r\n[world drop]\r\n");
            foreach (var item in dropLevelList3)
            {
                bui.AppendLine($"{item.Key}\t0");
                foreach (var item2 in item.Value)
                {
                    bui.AppendLine($"{item2.Key}\t{item2.Value}");
                }
                bui.AppendLine("-1");
            }
            this.Pvf.SaveFileText(WorlddropFileName, bui.ToString());
            AppCore.ShowMsg($"删除成功 总数：{targetCodes.Count}");
        }

        /// <summary>
        /// 将要删除的内容转换为代码
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private List<int> DeleteInputValueConvertCodes()
        {
            string[] arr = this.DeleteInputValue.Split(new string[] { "\t", "\r\n", " " }, StringSplitOptions.None);
            List<int> codes = new List<int>();
            foreach (var item in arr)
            {
                if (int.TryParse(item, out var code))
                {
                    codes.Add(code);
                }
                else
                {
                    throw new Exception($"{item}不是数字，请检查！");
                }
            }
            return codes;
        }

        private static List<KeyValuePair<int, int>> ConvertToKeyValuePairs(List<int> list)
        {
            List<KeyValuePair<int, int>> result = new();

            for (int i = 0; i < list.Count; i += 2)
            {
                result.Add(new KeyValuePair<int, int>(list[i], list[i + 1]));
            }

            return result;
        }
    }
}