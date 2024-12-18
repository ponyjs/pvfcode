using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Views.PvfTreeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.ViewModels.ShopManager
{
    public class WinShopManagerVm : ViewModelBase
    {
        private const string ShopFilePath = "etc/newcashshop.etc";

        private PvfGroup Pvf
        {
            get { return AppCore.ViewModelBase.PVF; }
        }

        //礼包编号排序
        [Command]
        public void OnPackageCodeSort()
        {
            try
            {
                var text = Pvf.GetFileText(ShopFilePath);
                if (!text.Contains("[package]"))
                    throw new Exception("商城中不存在礼包：[package]节点");
                string packageText = Utools.StrHelper.Between(text, "[package]", "[/package]");
                var rows = packageText.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                if (rows == null || !rows.Any())
                    throw new Exception("没有可排序的内容");
                var maxId = GetMaxId(ShopSectionType.package);
                StringBuilder bui = new StringBuilder();
                foreach (var item in rows)
                {
                    var arr = item.Split("\t", StringSplitOptions.RemoveEmptyEntries);
                    arr[0] = maxId.ToString();
                    bui.AppendLine(string.Join("\t", arr));
                    maxId++;
                }

                if (!Utools.StrHelper.TraitFindReplceMain(text, StringComparison.Ordinal, "[package]", "[/package]", $"[package]\r\n{bui.ToString()}\r\n[/package]", out string newText))
                    throw new Exception("替换内容失败");

                AppCore.ViewModelBase.PVF.SaveFileText(ShopFilePath, newText);
                AppCore.ShowMsg("OK");
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
        }

        private string GetSectionName(ShopSectionType shopSectionType)
        {
            switch (shopSectionType)
            {
                default:
                    return $"{shopSectionType.ToString()}";
                    break;
            }
            //return "";
        }

        private int GetMaxId(ShopSectionType createType)
        {
            string sectionName = GetSectionName(createType);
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

            var firstNumbers = groupedNumbers.Select(x => x.First()).ToList();
            var maxNumber = firstNumbers.Max() + 1;
            return maxNumber;
        }
    }
}