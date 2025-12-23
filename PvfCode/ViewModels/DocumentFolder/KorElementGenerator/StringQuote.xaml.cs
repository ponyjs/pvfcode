using Collections.Pooled;
using DevExpress.CodeParser;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using SqlSugar.Extensions;
using Swordfish.NET.Collections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Utools;

namespace PvfCode.ViewModels.DocumentFolder.KorElementGenerator
{
    /// <summary>
    /// StringQuote.xaml 的交互逻辑
    /// </summary>
    public partial class StringQuote : UserControl
    {
        public StringQuote(string key, int index, SourceType sourceType)
        {
            this.DataContext = new StringQuoteViewModel(index, key, sourceType);
            InitializeComponent();
            //Key = key;
            //Init(index);
        }
    }

    public class StringQuoteViewModel : ViewModelBase
    {
        ~StringQuoteViewModel()
        {
            this.Root = null;
        }

        private readonly int Index;
        public string Key { get; set; }

        public string Text
        {
            get { return GetProperty(() => Text); }
            set { SetProperty(() => Text, value); }
        }

        public int Count
        {
            get { return GetProperty(() => Count); }
            set { SetProperty(() => Count, value); }
        }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        public ConcurrentObservableCollection<StringQuoteRoot> Root
        {
            get { return GetProperty(() => Root); }
            set { SetProperty(() => Root, value); }
        }

        private readonly SourceType SourceType;
        private bool _isInitialized = false;

        public StringQuoteViewModel(int index, string key, SourceType sourceType)
        {
            this.SourceType = sourceType;
            Index = index;
            Key = key;

            // 设置默认显示文本
            this.Text = "...";
            this.Count = 0;
            Root = new();
        }

        /// <summary>
        /// 延迟初始化，在控件加载后调用
        /// </summary>
        [Command]
        public async void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            try
            {
                // 在后台线程执行耗时操作
                var count = await Task.Run(() =>
                {
                    if (SourceType == SourceType.StringView)
                    {
                        return AppCore.ViewModelBase.PVF.Strview.GetQuoteCount(Index, Key);
                    }
                    else
                    {
                        return AppCore.ViewModelBase.PVF.Strtable.GetQuoteCount(Index);
                    }
                });

                this.Count = count;
                this.Text = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("StringQuote_ButtonTitle"), Count);
            }
            catch (Exception)
            {
                this.Text = "?";
            }
        }

        //提示框显示 加载被引用数据
        [Command]
        public async void Opened()
        {
            IsLoading = true;
            if (this.SourceType == SourceType.StringView)
            {
                await Task.Run(FindStringViewAllQuote);
            }
            else
            {
                await Task.Run(FindStringTableQuote);
            }
            IsLoading = false;
        }

        /// <summary>
        /// 查找字符串表引用
        /// </summary>
        private Task FindStringTableQuote()
        {
            lock (this)
            {
                Root = null;
                Root = new();

                if (this.Count == 0)
                {
                    return Task.CompletedTask;
                }
                var pvf = AppCore.ViewModelBase.PVF;

                var files = pvf.FileList.Where(it => it.Value.IsScriptFile).Where(it => it.Value.IsScriptFile);
                if (files == null) return Task.CompletedTask;

                List<StringQuoteRoot> items = new List<StringQuoteRoot>();
                //return;
                foreach (var item in files)
                {
                    var list = item.Value.GetStringDatas();
                    if (list == null || list.Count == 0)
                    {
                        list?.Dispose();
                        continue;
                    }
                    int count = list.Count(it => it == Index);

                    if (count > 0)
                    {
                        items.Add(new StringQuoteRoot(item.Key, count));
                    }

                    list.Dispose();
                }
                this.Root.AddRange(items);
                return Task.CompletedTask;
            }
        }

        /// <summary>
        /// 查找所有引用
        /// </summary>
        private void FindStringViewAllQuote()
        {
            //return;
            Root = null;
            Root = new();

            if (this.Count == 0)
            {
                return;
            }

            var pvf = AppCore.ViewModelBase.PVF;
            var strTable = pvf.Strview.Get_pvfstrlist()[Index];
            var fileName = strTable.StrFileName;
            var korFile = AppCore.ViewModelBase.PVF.GetFile(fileName);
            if (korFile == null)
            {
                return;
            }
            var files = pvf.FileList.Where(it => it.Value.IsScriptFile);
            if (files == null || !files.Any())
            {
                return;
            }
            ConcurrentBag<StringQuoteRoot> items = new();
            //return;
            var strTabId = pvf.Strtable.GetStringTableId(this.Key);
            Parallel.ForEach(files, item =>
            {
                int num = item.Value.FindStringViewQuote(pvf.Strtable, this.Index, strTabId);
                if (num > 0)
                {
                    items.Add(new StringQuoteRoot(item.Key, num));
                }
            });

            this.Root.AddRange(items);
        }

        [Command]
        public void NodeDoubleClick(RowClickArgs nodeClickArgs)
        {
            if (nodeClickArgs.Item == null) return;

            var rootData = nodeClickArgs.Item;
            if (rootData is StringQuoteRoot)
            {
                var rootRow = (StringQuoteRoot)rootData;
                AppCore.ViewModelBase.RootDocument.AddDocument(rootRow.FileName, true);
            }
        }

        [Command]
        public void Unloaded()
        {
            this.Root = null;
            Text = null;
        }
    }

    public class StringQuoteRoot
    {
        public StringQuoteRoot(string fileName, int count)
        {
            FileName = fileName;
            Count = count;
        }

        public string FileName { get; private set; }
        public int Count { get; set; }
    }
}