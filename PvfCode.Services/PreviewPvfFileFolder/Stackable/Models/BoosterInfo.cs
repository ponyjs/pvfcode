using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using Microsoft.AspNetCore.WebUtilities;
using PvfCode.Services.PreviewPvfFileFolder.MvvmService;
using PvfCode.Services.PvfParsingNew;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PvfCode.Services.PreviewPvfFileFolder.Stackable.Models
{
    /// <summary>
    /// [booster info]
    /// </summary>
    public class BoosterInfo : ViewModelBase
    {
        private readonly PvfGroup Pvf;
        private readonly PvfFile File;

        public BoosterInfo(PvfGroup pvf, PvfFile file)
        {
            this.Pvf = pvf;
            this.File = file;
            Items = new();
        }

        public List<BoosterInfoItemRoot> Items { get; set; }

        public ObservableCollection<PreviewItemListVm> PreviewItemListVmItems
        {
            get { return GetProperty(() => PreviewItemListVmItems); }
            set { SetProperty(() => PreviewItemListVmItems, value); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public bool ShowPreviewItemListVmItems
        {
            get { return GetProperty(() => ShowPreviewItemListVmItems); }
            set { SetProperty(() => ShowPreviewItemListVmItems, value); }
        }

        public string Text
        {
            get { return GetText(); }
        }

        public string GetText()
        {
            StringBuilder sb = new();
            Dictionary<BoosterType, int> keyValuePairs = new Dictionary<BoosterType, int>();
            foreach (var item in Items)
            {
                if (keyValuePairs.ContainsKey(item.Type))
                {
                    keyValuePairs[item.Type]++;
                }
                else
                {
                    keyValuePairs.Add(item.Type, 1);
                }
            }
            foreach (var item in keyValuePairs)
            {
                sb.AppendLine($"{BoosterTypeToName(item.Key)} [{item.Value}]种 {Items.Where(it => it.Type == item.Key).Select(it => it.Items.Count).Sum()}个物品");
            }
            return sb.ToString();
        }

        [Command]
        public void OnAddAllFilesToSearchPanel()
        {
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (!isCtrl)
            {
                OnShowFileItems();
                return;
            }
            if (this.Items == null || this.Items.Count == 0) return;
            HashSet<int> itemCodes = new HashSet<int>();
            this.Items.ForEach(it =>
            {
                it.Items.ForEach(ot =>
                {
                    itemCodes.Add(ot.ItemCode);
                });
            });

            var files = Pvf.ListFileTable.ItemCodeConvertFilePath(itemCodes);
            if (files != null)
            {
                files.Add(this.File.FileName);
                var name = Pvf.GetItemName(this.File);
                AppSetting.Instance.GetIlogger()?.AddFileListToNewSearchPanel(files, string.IsNullOrEmpty(name) ? File.FileName : name);
            }
        }

        //显示具体的代码列表
        [Command]
        public async void OnShowFileItems()
        {
            //ShowPreviewItemListVmItems = false;
            ShowPreviewItemListVmItems = true;
            if (PreviewItemListVmItems != null)
            {
                ShowPreviewItemListVmItems = true;

                return;
            }
            IsLoading = true;
            var previewItemListVmItems = new ObservableCollection<PreviewItemListVm>();
            await Task.Run(() =>
            {
                this.Items.ForEach(item =>
                {
                    var files = item.GetFiles(this.Pvf);

                    previewItemListVmItems.Add(new PreviewItemListVm(files, this.Pvf, BoosterTypeToName(item.Type)));
                });
            });
            IsLoading = false;
        

            PreviewItemListVmItems = previewItemListVmItems;
        }

        [Command]
        public void OnCloseFileItemsPanel()
        {
            this.ShowPreviewItemListVmItems = false;
        }

        /// <summary>
        /// 	[avatar]
        /// </summary>
        public class Avatar : BoosterInfoItemBase
        {
            public Avatar(int itemCode, int weigh, int itemNumber, int value1, int value2) : base(itemCode, weigh, itemNumber)
            {
                this.Value1 = value1;
                this.Value2 = value2;
            }

            public int Value1 { get; set; }

            public int Value2 { get; set; }

            public static bool Create(BoosterType boosterType, List<SectionBase> datas, out BoosterInfoItemRoot? result, out string? error)
            {
                result = null;

                if ((datas.Count - 1) % 5 != 0)
                {
                    error = "数据长度不正确！";
                    return false;
                }
                if (datas[0].Item.Type != ScriptType.Int)
                {
                    error = $"起始数据类型不正确 必须为 int 类型：{datas[0].Item.Type} pos:0";
                    return false;
                }
                StringBuilder err = new StringBuilder();
                List<BoosterInfoItemBase> items = new List<BoosterInfoItemBase>();
                for (int i = 1; i < datas.Count; i += 5)
                {
                    if (datas[i].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2}");
                    }
                    if (datas[i + 1].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2 + 1}");
                    }
                    if (datas[i + 2].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2 + 2}");
                    }
                    if (datas[i + 3].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2 + 3}");
                    }
                    if (datas[i + 4].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2 + 4}");
                    }
                    Special_Avatar boosterInfoItemBase = new Special_Avatar(datas[i].Item.Data, datas[i + 1].Item.Data, datas[i + 2].Item.Data, datas[i + 3].Item.Data, datas[i + 4].Item.Data);
                    items.Add(boosterInfoItemBase);
                }
                error = err.Length > 0 ? err.ToString() : null;
                if (items.Count > 0)
                {
                    result = new BoosterInfoItemRoot(datas[0].Item.Data, items) { Type = boosterType };
                    return true;
                }
                return false;
            }
        }

        public class Special_Avatar : Avatar
        {
            public Special_Avatar(int itemCode, int weigh, int itemNumber, int value1, int value2) : base(itemCode, weigh, itemNumber, value1, value2)
            {
            }
        }

        public class BoosterInfoItemBase
        {
            /// <summary>
            /// 可获得类型数量
            /// </summary>
            public int GainCount { get; set; }

            /// <summary>
            /// 物品代码
            /// </summary>
            public int ItemCode { get; set; }

            /// <summary>
            /// 获得几率
            /// </summary>
            public int Weigh { get; set; }

            /// <summary>
            /// 获得数量
            /// </summary>
            public int ItemNumber { get; set; }

            public virtual string ItemName { get; set; }

            public BoosterInfoItemBase(int itemCode, int weigh, int itemNumber)
            {
                this.ItemCode = itemCode;
                this.Weigh = weigh;
                this.ItemNumber = itemNumber;
            }

            public static bool Create(BoosterType boosterType, List<SectionBase> datas, out BoosterInfoItemRoot? result, out string? error)
            {
                result = null;

                if ((datas.Count - 1) % 3 != 0)
                {
                    error = "数据长度不正确！";
                    return false;
                }
                if (datas[0].Item.Type != ScriptType.Int)
                {
                    error = $"起始数据类型不正确 必须为 int 类型：{datas[0].Item.Type} pos:0";
                    return false;
                }
                StringBuilder err = new StringBuilder();
                List<BoosterInfoItemBase> items = new List<BoosterInfoItemBase>();
                for (int i = 1; i < datas.Count; i += 3)
                {
                    if (datas[i].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2}");
                    }
                    if (datas[i + 1].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2 + 1}");
                    }
                    if (datas[i + 2].Item.Type != ScriptType.Int)
                    {
                        err.AppendLine($"数据类型不正确 必须为int 类型：{datas[i].Item.Type} pos:{i + 2 + 2}");
                    }

                    BoosterInfoItemBase boosterInfoItemBase = new BoosterInfoItemBase(datas[i].Item.Data, datas[i + 1].Item.Data, datas[i + 2].Item.Data);
                    items.Add(boosterInfoItemBase);
                }
                error = err.Length > 0 ? err.ToString() : null;
                if (items.Count > 0)
                {
                    result = new BoosterInfoItemRoot(datas[0].Item.Data, items) { Type = boosterType };
                    return true;
                }
                return false;
            }
        }

        public class BoosterInfoItemRoot
        {
            public BoosterType Type { get; set; }

            public int GainCount { get; set; }
            public List<BoosterInfoItemBase> Items { get; set; }

            public BoosterInfoItemRoot(int gainCount, List<BoosterInfoItemBase> items)
            {
                this.GainCount = gainCount;
                this.Items = items;
            }

            public List<KeyValuePair<int, PvfFile>>? GetFiles(PvfGroup pvf)
            {
                if (this.Items == null || Items.Count == 0) return null;

                List<KeyValuePair<int, PvfFile>> fileList = new();
                var ListFileTable = pvf.ListFileTable;
                foreach (var item in Items)
                {
                    string path = ListFileTable.ItemCodeConvertFilePath(item.ItemCode);
                    if (string.IsNullOrEmpty(path))
                    {
                        fileList.Add(new KeyValuePair<int, PvfFile>(item.ItemNumber, null));
                    }
                    else
                    {
                        fileList.Add(new KeyValuePair<int, PvfFile>(item.ItemNumber, pvf.GetFile(path)));
                    }
                }

                return fileList.Count > 0 ? fileList : null;
            }
        }

        public static bool StrConvertBoosterType(string str, out BoosterType? type)
        {
            switch (str)
            {
                case "[creature]": type = BoosterType.Creature; return true;
                case "[equipment]": type = BoosterType.equipment; return true;
                case "[etc]": type = BoosterType.ETC; return true;
                case "[cera]": type = BoosterType.Cera; return true;
                case "[special avatar]": type = BoosterType.Special_Avatar; return true;
                case "[avatar]": type = BoosterType.Avatar; return true;
                case "[stackable]": type = BoosterType.Stackable; return true;
                case "[emblem]": type = BoosterType.Emblem; return true;
            }
            type = null; return false;
        }

        public static string BoosterTypeToName(BoosterType boosterType)
        {
            switch (boosterType)
            {
                case BoosterType.Creature: return "宠物";

                case BoosterType.ETC:
                    return "其他";

                case BoosterType.equipment:
                    return "装备";

                case BoosterType.Cera:
                    return "商城";
                    ;

                case BoosterType.Special_Avatar:
                    return "特殊装扮";

                case BoosterType.Avatar:
                    return "装扮";

                case BoosterType.Stackable:
                    return "道具";

                case BoosterType.Emblem:
                    return "徽章";
            }
            return "未知BoosterType";
        }

        /// <summary>
        /// 内部物品预览数据
        /// </summary>
        public class PreviewItemListVm
        {
            public string Title { get; set; }

            public ConcurrentObservableCollection<FileItemIconPreviewViewModel> FilePreviewItems { get; set; }
            public FileItemIconPreviewViewModel CurrentItem { get; set; }
            public PreviewItemListVm(List<KeyValuePair<int, PvfFile>> files, PvfGroup pvf, string title)
            {
                this.Title = title;
                this.FilePreviewItems = new();
                List<FileItemIconPreviewViewModel> list = new List<FileItemIconPreviewViewModel>();
                if (files != null)
                {
                    files.ForEach(file =>
                    {
                        list.Add(new FileItemIconPreviewViewModel(pvf, file.Value, file.Key));
                    });
                }
                FilePreviewItems.AddRange(list);
            }
        }
    }

    /// <summary>
    /// 道具类型为 [booster] 时的子类型
    /// </summary>
    public enum BoosterType
    {
        /// <summary>
        /// [creature]
        /// </summary>
        Creature,

        /// <summary>
        /// [etc]
        /// </summary>
        ETC,

        /// <summary>
        /// [equipment]
        /// </summary>
        equipment,

        /// <summary>
        /// [cera]
        /// </summary>
        Cera,

        /// <summary>
        /// [special avatar]
        /// </summary>
        Special_Avatar,

        /// <summary>
        /// [avatar]
        /// </summary>
        Avatar,

        /// <summary>
        /// [stackable]
        /// </summary>
        Stackable,

        /// <summary>
        /// [emblem]  徽章
        /// </summary>
        Emblem
    }
}