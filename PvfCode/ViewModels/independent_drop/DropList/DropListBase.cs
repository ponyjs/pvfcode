using DevExpress.Mvvm;
using DevExpress.Xpf.Reports.UserDesigner.Editors;
using PvfCode.Dot;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using WinCopies.Collections;

namespace PvfCode.ViewModels.independent_drop.DropList
{
    /// <summary>
    /// 不论是哪种掉落类型 掉落信息都在这里
    /// </summary>
    public abstract class DropListBase : ViewModelBase
    {
        public string SearchKeyWord
        {
            get { return GetProperty(() => SearchKeyWord); }
            set { SetProperty(() => SearchKeyWord, value); }
        }

        public int Count
        {
            get
            {
                return Items is null ? 0 : Items.Count;
            }
        }

        public ConcurrentObservableCollection<ListItem> Items
        {
            get { return GetProperty(() => Items); }
            set { SetProperty(() => Items, value); }
        }

        /// <summary>
        /// 转换为文本
        /// </summary>
        /// <returns></returns>
        public abstract ResultData<string> ToText();

        public void UpdateCount()
        {
            this.RaisePropertyChanged(nameof(Count));
        }

        public ListItem Add()
        {
            ListItem listItem = new ListItem()
            {
                DropWeight = 1000,
                ItemCode = -1
            };
            if (AppSetting.Instance.InsertIndependent_drop_ListOrder == Models.Options.Enums.InsertListOrder.首行插入)
                this.Items.Insert(0, listItem);
            else
                this.Items.Add(listItem);
            return listItem;
        }

        public void AddRange(IList<ListItem> items)
        {
            if (AppSetting.Instance.InsertIndependent_drop_ListOrder == Models.Options.Enums.InsertListOrder.首行插入)
            {
                this.Items.InsertRange(0, items);
            }
            else
            {
                this.Items.AddRange(items);
            }
        }

        public bool SearchItemCode(SearchConfig config)
        {
            if (Items == null) return false;
            foreach (var item in this.Items)
            {
                if (config.KeywordCodes.Count > 1)
                {
                    if (config.KeywordCodes.Contains(item.ItemCode.Value))
                    {
                        return true;
                    }
                }
                else
                {
                    if (config.WholeWordMatch)
                    {
                        if (item.ItemCode.ToString() == config.SearchKeyword)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (item.ItemCode.ToString().Contains(config.SearchKeyword))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool SearchItemName(bool WholeWordMatch, string keyword)
        {
            if (this.Items == null) return false;
            foreach (var item in this.Items)
            {
                if (WholeWordMatch)
                {
                    if (item.ItemName == keyword)
                    {
                        return true;
                    }
                }
                else
                {
                    if (item.ItemName.Contains(keyword))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}