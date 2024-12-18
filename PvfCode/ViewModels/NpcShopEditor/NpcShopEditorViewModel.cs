using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Native;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.LayoutControl.TypedStyles;
using DevExpress.Xpf.Printing.PreviewControl.Bars.TypedStyles;
using PvfCode.Services.PreviewPvfFileFolder.NpcShop;
using PvfCode.Services.PvfParsingNew;
using PvfCode.Views.NpcShopEditor;
using SqlSugar;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Utools;
using WinCopies.Collections;
using WinCopies.Linq;
using WinCopies.Util;
using static Microsoft.WindowsAPICodePack.Sensors.PropertySystem.DataType;

namespace PvfCode.ViewModels.NpcShopEditor
{
    public class NpcShopEditorViewModel : ViewModelBase
    {
        public PvfFile File { get; set; }

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        public int NpcId
        {
            get
            {
                return GetProperty(() => NpcId);
            }
            set
            {
                SetProperty(() => NpcId, value);
                this.RaisePropertyChanged(nameof(NpcName));
            }
        }

        public string NpcName
        {
            get
            {
                if (this.CurrentNpcShop == null) return "请先选择商店";

                if (this.NpcId == -1) return "未设定NPC";
                var npcFile = Pvf.ListFileTable.ItemCodeConvertPvfFile(this.Pvf, this.NpcId, new string[] { "npc" });
                if (npcFile == null) return $"未知NPC：{this.NpcId}";

                return Pvf.GetItemName(npcFile);
            }
        }

        public bool ShopIsOpen
        {
            get
            {
                return CurrentNpcShop != null;
            }
        }

        public string NpcShopSearchKeyword
        {
            get { return GetProperty(() => NpcShopSearchKeyword); }
            set { SetProperty(() => NpcShopSearchKeyword, value); }
        }

        [Command]
        public void OnClearNpcShopSearchKeyword()
        {
            NpcShopSearchKeyword = string.Empty;
        }

        public FindNpcShopSource? CurrentNpcShop
        {
            get
            {
                return GetProperty(() => CurrentNpcShop);
            }
            set
            {
                SetProperty(() => CurrentNpcShop, value);
                this.RaisePropertyChanged(nameof(ShopIsOpen));
                LoadNpcShop();
            }
        }

        private List<FindNpcShopSource> _NpcShopList;

        public List<FindNpcShopSource> NpcShopList
        {
            get
            {
                if (_NpcShopList == null)
                {
                    _NpcShopList = FindNpcShopSource.Create();
                }
                return _NpcShopList;
            }
        }

        public ConcurrentObservableCollection<NpcShopItemSource> EquItems { get; set; }

        public ConcurrentObservableCollection<NpcShopItemSource> StkItems { get; set; }

        /// <summary>
        /// 商店页集合
        /// </summary>
        public ConcurrentObservableCollection<NpcShopPageViewModel> Pages { get; set; }

        public NpcShopPageViewModel CurrentPage
        {
            get { return GetProperty(() => CurrentPage); }
            set { SetProperty(() => CurrentPage, value); }
        }

        public NpcShopEditorViewModel()
        {
            EquItems = new();
            StkItems = new();
            Pages = new();

            //InitItemsSource();
        }

        public string Title
        {
            get
            {
                if (this.File == null) return "NPC商店设计器";
                return $"NPC商店设计器-{NpcName}";
            }
        }

        public bool IsLoaded
        {
            get { return GetProperty(() => IsLoaded); }
            set { SetProperty(() => IsLoaded, true); }
        }

        [Command]
        public void OnLoaded()
        {
            IsLoaded = true;
            //InitItemsSource();
            Task.Run(InitItemsSource);
            //InitItemsSource();
            IsLoaded = false;
            //LoadNpcShop("itemshop/equipmentshop7.shp");
        }

        /// <summary>
        /// 初始化 物品源
        /// </summary>
        private void InitItemsSource()
        {
            foreach (var item in Pvf.FileList.Where(it => it.Value.FilePathHeader == "equipment" && it.Value.ItemCode != null))
            {
                EquItems.Add(new NpcShopItemSource(item.Value));
            }

            foreach (var item in Pvf.FileList.Where(it => it.Value.FilePathHeader == "stackable" && it.Value.ItemCode != null))
            {
                StkItems.Add(new NpcShopItemSource(item.Value));
            }
        }

        private void Clear()
        {
            this.Pages.Clear();
            this.RaisePropertyChanged(nameof(NpcName));
        }

        /// <summary>
        /// 加载NPC商店
        /// </summary>
        private void LoadNpcShop()
        {
            Clear();

            if (CurrentNpcShop == null || CurrentNpcShop.File == null) return;

            this.File = CurrentNpcShop.File;

            var logger = AppSetting.Instance.GetIlogger();
            if (this.File == null)
            {
                logger.Error("NPC商店预览创建失败 文件不能为NULL");
                return;
            }

            var sectionId = this.Pvf.Strtable.GetStringTableId("[sell item]");
            if (sectionId == -1 || !File.FindSectionIndex(sectionId, out int index))
            {
                //this.Pages = new();
                return;
            }

            var data = File.Data;
            var itemCodes = new List<int>();
            StringBuilder err = new StringBuilder();
            for (int i = index + 5; i < File.DataLen; i += 5)
            {
                var type = data[i];
                if (data[i] == 5)
                {
                    break;
                }
                else if (type == 2 && i < File.DataLen)
                {
                    itemCodes.Add(BitConverter.ToInt32(File.Data, i + 1));
                }
                else
                {
                    err.AppendLine($"商店物品数据类型只能是int 已忽略该值类型：{type} file://{File.FileName}");
                    //不是INT
                    //return false;
                }
            }
            if (err.Length > 0)
            {
                logger.Error(err.ToString());
            }
            //获取NPCID
            if (File.GetNpcId(this.Pvf, out var npcId))
            {
                this.NpcId = npcId;
                this.RaisePropertyChanged(nameof(NpcName));
            }

            //获取tabNames

            if (!File.GetSectionTypeIsStrArray(this.Pvf, "[tab name]", out var tabNames))
            {
                tabNames = new List<string>();
            }

            int tabIndex = 0;

            ConcurrentObservableCollection<NpcShopItem> items = new();
            List<NpcShopPageViewModel> shopData = new();

            shopData.Add(new NpcShopPageViewModel(CreateTabName(tabNames, tabIndex), items) { IsSelected = true });

            itemCodes.ForEach(code =>
            {
                if (code == -2)//翻页
                {
                    //判断 items是否能除尽7 如果不能则补齐
                    int count = items.Count;
                    if (count % 7 != 0)
                    {
                        for (int i = 0; i < 7 - count % 7; i++)
                        {
                            items.Add(new NpcShopItem());
                        }
                    }

                    items = new();
                    tabIndex += 1;

                    shopData.Add(new NpcShopPageViewModel(CreateTabName(tabNames, tabIndex), items));
                }
                else
                {
                    items.Add(new NpcShopItem(code));
                }
            });
            if (shopData.Count > 0)
            {
                var last = shopData.Last();
                var count = last.Items.Count;
                if (count % 7 != 0)
                {
                    for (int i = 0; i < 7 - count % 7; i++)
                    {
                        items.Add(new NpcShopItem());
                    }
                }
            }
            this.Pages.AddRange(shopData);
        }

        private static string CreateTabName(List<string> tabNames, int index)
        {
            string name = $"商店{index}";
            if (tabNames?.Any() == true && index < tabNames.Count)
            {
                name = tabNames[index];
                if (string.IsNullOrEmpty(name))
                {
                    name = "商店";
                }
            }
            return name;
        }

        #region Commands

        [Command]
        public void Test()
        {
            AppCore.Logger.Error(this.CurrentPage.SelectedItems.Count.ToString());
            this.CurrentPage.SelectedItems.AddRange(CurrentPage.Items);
            //this.CurrentPage.CurrentItem = null;
        }

        [Command]
        public void OnCloseShop()
        {
            if (AppCore.Logger.ShowDialog($"确定要关闭商店：[{this.NpcName}] 吗？未保存的数据将会丢失") != MessageResult.Yes) return;

            this.CurrentNpcShop = null;
        }

        [Command]
        public void OnSaveShop()
        {
            StringBuilder sellitem = new StringBuilder("[sell item]\r\n");
            StringBuilder tabNames = new StringBuilder("[tab name]\r\n");
            int num = 1;
            //编译
            foreach (var item in this.Pages)
            {
                if (item.Items?.Any() == true)
                {
                    sellitem.AppendLine(item.ToString());
                    tabNames.AppendLine($"`{item.Title}`");
                }
                if (num != Pages.Count)
                {
                    sellitem.AppendLine("-2\t");
                }
                num++;
            }
            sellitem.AppendLine("[/sell item]");
            tabNames.AppendLine("[/tab name]");

            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(this.File, this.Pvf);
            scriptFileParserNew.PraseStructureMain();
            scriptFileParserNew.RemoveSection("[sell item]");
            scriptFileParserNew.RemoveSection("[tab name]");
            StringBuilder bui = new StringBuilder(scriptFileParserNew.GetText());
            bui.AppendLine(sellitem.ToString());
            bui.AppendLine(tabNames.ToString());
            this.Pvf.SaveFileText(this.File, bui.ToString());
            AppCore.ShowMsg("编译成功");
        }

        //添加页
        [Command]
        public void OnAddPage()
        {
            ConcurrentObservableCollection<NpcShopItem> items = new();
            for (int i = 0; i < 49; i++)
            {
                items.Add(new NpcShopItem());
            }
            var newPage = new NpcShopPageViewModel("NpcShop", items);
            this.Pages.Add(newPage);
            this.CurrentPage = newPage;
        }

        //删除页
        [Command]
        public void OnDeletePage(NpcShopPageViewModel page)
        {
            if (page != null)
            {
                if (AppCore.Logger.ShowDialog($"确定要删除当前页：{page.Title}？") == MessageResult.Yes)
                {
                    this.Pages.Remove(page);
                    if (this.Pages.Count > 0)
                    {
                        this.CurrentPage = this.Pages.FirstOrDefault();
                    }
                }
            }
        }

        //向左移动页
        [Command]
        public void OnMoveLeftPage()
        {
            if (this.CurrentPage != null)
            {
                var index = this.Pages.IndexOf(this.CurrentPage);
                if (index > 0)
                {
                    this.Pages.SwapItem(this.CurrentPage, this.Pages[index - 1]);
                }
            }
        }

        //向右移动页
        [Command]
        public void OnMoveRightPage()
        {
            if (this.CurrentPage != null)
            {
                var index = this.Pages.IndexOf(this.CurrentPage);
                if (index < this.Pages.Count - 1)
                {
                    this.Pages.SwapItem(this.CurrentPage, this.Pages[index + 1]);
                }
            }
        }

        [Command]
        public void FindNpsShopQuerySubmitted(Tuple<object, object> tuple)
        {
            var e = (AutoSuggestEditQuerySubmittedEventArgs)tuple.Item2;
            var control = (AutoSuggestEdit)tuple.Item1;
            if (e.Text != null && e.Text.Length > 0)
            {
                //foreach (var item in NpcShopList)
                //{
                //    if (item.Find(e.Text))
                //    {
                //    }
                //}
                var re = this.NpcShopList.Where(it => it.Find(e.Text));
            
                if (re?.Any() == true)
                {
                    control.ItemsSource = re;
                }

            }
            else
            {
                control.ItemsSource = this.NpcShopList;
            }
            //AutoSuggestEditQuerySubmittedEventArgs
        }

        [Command]
        public void FindNpcShopSuggestionChosen(AutoSuggestEditSuggestionChosenEventArgs e)
        {
            this.CurrentNpcShop = (FindNpcShopSource)e.SelectedItem;
        }

        #endregion Commands

        #region 拖拽

        [Command]
        public void DragRecordOver(DragRecordOverEventArgs args)
        {
            if (args.IsFromOutside && typeof(NpcShopItem).IsAssignableFrom(args.GetRecordType()))
            {
                args.Effects = DragDropEffects.Move;
                args.Handled = true;
            }
        }

        [Command]
        public void ShopPageDropRecord(DropRecordEventArgs args)
        {
            args.Effects = DragDropEffects.None;
            args.Handled = true;
            //return;
            var data = (RecordDragDropData)args.Data.GetData(typeof(RecordDragDropData));
            var targetData = (NpcShopItem)args.TargetRecord;
            var source = data.Records.OfType<NpcShopItemSource>().Select(it => new NpcShopItem(it.ItemCode)).ToList();
            if (targetData == null && CurrentPage.Items.Count > 0)
            {
                targetData = this.CurrentPage.Items.Last();
            }
            int insertIndex = 0;
            if (targetData != null)
            {
                insertIndex = this.CurrentPage.Items.IndexOf(targetData);
            }

            if (args.GetRecordType().ToString() == typeof(NpcShopItem).ToString())
            {
                //交换位置
                if (data == null)
                {
                    return;
                }
                if (data.Records.Length == 1)
                {
                    //手动交换位置
                    var sourceData = data.Records.FirstOrDefault() as NpcShopItem;
                    this.CurrentPage?.Items?.SwapItem(targetData, sourceData);

                    this.CurrentPage.SelectedItems.Clear();
                    this.CurrentPage.SelectedItems.Add(sourceData);

                    CurrentPage.CurrentItem = sourceData;
                    return;
                    //CurrentPage.SelectedItem = sourceData;
                }
                else
                {
                    //多物品拖拽暂不实现
                }
            }
            else
            {
                if (data == null)
                {
                    return;
                }
                if (targetData == null)
                {
                    this.CurrentPage.Items.AddRange(source);
                    CurrentPage.CheckItems();

                    return;
                }
                if (targetData.ItemCode == -1)//空物品
                {
                    //如果是空物品 并且从TargetData索引开始计算 长度为source.count 的物品都是空物品 则直接替换

                    var count = source.Count();
                    var isAllEmpty = true;

                    for (int i = 0; i < count; i++)
                    {
                        if (insertIndex + i < CurrentPage.Items.Count && this.CurrentPage.Items[insertIndex + i].ItemCode != -1)
                        {
                            isAllEmpty = false;
                            break;
                        }
                    }
                    if (isAllEmpty)
                    {
                        int itemsCount = this.CurrentPage.Items.Count;
                        int StartIndex2 = -1;
                        for (int i = 0; i < count; i++)
                        {
                            //如果index + i 超出了范围 则直接添加
                            if (insertIndex + i >= itemsCount)
                            {
                                StartIndex2 = i;
                                break;
                            }
                            else
                            {
                                this.CurrentPage.Items[insertIndex + i] = source.ElementAt(i);
                            }
                        }
                        if (StartIndex2 != -1)
                        {
                            this.CurrentPage.Items.AddRange(source.Skip(StartIndex2));
                        }
                    }
                    else
                    {
                        this.CurrentPage.Items.InsertRange(insertIndex, source);
                    }
                }
                else
                {
                    this.CurrentPage.Items.InsertRange(insertIndex + 1, source);
                }
                CurrentPage.CheckItems();
                //.Cast<Test>(
            }
            CurrentPage.CurrentItem = source.FirstOrDefault();

            //App.Current.Dispatcher.BeginInvoke(() =>
            //{
            //    this.CurrentPage.CurrentItem = source.FirstOrDefault();
            //    this.CurrentPage.SelectedItem = source.FirstOrDefault();
            //});
            //var target = e.TargetRecord;
        }

        #endregion 拖拽
    }

    public class FindNpcShopSource
    {
        public PvfFile File
        {
            get; set;
        }

        public string? NpcName
        {
            get
            {
                //return string.Empty;
                var file = this.File;
                var pvf = AppCore.ViewModelBase.PVF;
                if (file.GetNpcId(pvf, out var npcId))
                {
                    var npcFile = pvf.ListFileTable.ItemCodeConvertPvfFile(pvf, npcId, new string[] { "npc" });
                    if (npcFile == null) return string.Empty;

                    return npcFile?.GetNameText(AppCore.ViewModelBase.PVF, "[name]", out var name) == true ? name : null;
                }
                return string.Empty;
            }
        }

        public string? NpcId
        {
            get
            {
                //return string.Empty;
                var file = this.File;
                return file?.GetNpcId(AppCore.ViewModelBase.PVF, out var npcId) == true ? npcId.ToString() : null;
            }
        }

        public FindNpcShopSource(string filePath)
        {
            this.File = AppCore.ViewModelBase.PVF.GetFile(filePath);
        }

        public bool Find(string key)
        {
            if (File != null && File.FileName.Contains(key)) return true;
            if (NpcName != null && NpcName.Contains(key)) return true;
            //if (NpcId != null && NpcId.Contains(key)) return true;
            if (File != null && File.ItemCode != null && File.ItemCode.Value.ToString().Contains(key)) return true;

            return false;
        }

        public override string ToString()
        {
            return $"[{NpcName},<{File?.ItemCode}>,{File?.ShortName}]";
        }

        public static List<FindNpcShopSource> Create()
        {
            var source = AppCore.ViewModelBase.PVF.GetFiles("itemshop", PvfFileType.shp);
            if (source?.Any() != true) return new List<FindNpcShopSource>();
            List<FindNpcShopSource> list = new List<FindNpcShopSource>();
            foreach (var item in source)
            {
                list.Add(new FindNpcShopSource(item));
            }
            return list;
        }
    }

    //实现一个 高效率的 ObservableCollection
}