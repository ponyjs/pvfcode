using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Services.PreviewPvfFileFolder.NpcShop;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinCopies.Collections;

namespace PvfCode.ViewModels.NpcShopEditor
{
    /// <summary>
    /// NPC商店页
    /// </summary>
    public class NpcShopPageViewModel : ViewModelBase
    {
        public string Title
        {
            get { return GetProperty(() => Title); }
            set { SetProperty(() => Title, value); }
        }

        public ConcurrentObservableCollection<NpcShopItem> Items { get; set; }

        public NpcShopItem CurrentItem
        {
            get { return GetProperty(() => CurrentItem); }
            set { SetProperty(() => CurrentItem, value); }
        }

        public NpcShopItem SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set { SetProperty(() => SelectedItem, value); }
        }

        public ObservableCollection<NpcShopItem> SelectedItems { get; set; } = new();

        public bool IsSelected
        {
            get { return GetProperty(() => IsSelected); }
            set { SetProperty(() => IsSelected, value); }
        }

        public NpcShopPageViewModel(string title, ConcurrentObservableCollection<NpcShopItem> items)
        {
            //SelectedItems = new();
            //this.RaisePropertyChanged(nameof(SelectedItems));
            Title = title;
            Items = items;

            if (Items == null)
            {
                Items = new();
            }
            else
            {
                //SelectedItems.Add(items.FirstOrDefault());
            }
        }

        //移除物品集合
        [Command]
        public void OnRemoveItems()
        {
            if (SelectedItems.Count > 0)
            {
                foreach (var item in SelectedItems)
                {
                    item.ItemCode = -1;
                }
                SelectedItems.Clear();
            }
        }

        //删除物品集合
        [Command]
        public void OnDeleteItems()
        {
            if (SelectedItems.Count > 0)
            {
                Items.RemoveRange(SelectedItems);
                SelectedItems.Clear();
                CheckItems();
            }
        }

        //添加一行物品 一行为7个 如果已有物品不能除尽7则补足7 再添加一行
        [Command]
        public void OnAddPageLine()
        {
            int count = Items.Count;
            if (count % 7 != 0)
            {
                for (int i = 0; i < 7 - count % 7; i++)
                {
                    Items.Add(new NpcShopItem());
                }
            }
            for (int i = 0; i < 7; i++)
            {
                Items.Add(new NpcShopItem());
            }
            this.SelectedItems.Clear();
            SelectedItems.Add(this.Items.Last());
            this.CurrentItem = this.Items.Last();
            this.SelectedItem = this.Items.Last();
        }

        public override string ToString()
        {
            if (Items?.Any() == false)
            {
                //页中至少7个数据
                for (int i = 0; i < 7; i++)
                {
                    this.Items.Add(new NpcShopItem());
                }
            }

            //检查数据长度 不能除尽7则补足7
            int count = Items.Count;
            if (count % 7 != 0)
            {
                for (int i = 0; i < 7 - count % 7; i++)
                {
                    Items.Add(new NpcShopItem());
                }
            }

            return string.Join("\t", this.Items.Select(it => it.ItemCode));
        }

        //验证 Items是否可以除尽7 如果不能则补足7
        public void CheckItems()
        {
            int count = Items.Count;
            if (count % 7 != 0)
            {
                for (int i = 0; i < 7 - count % 7; i++)
                {
                    Items.Add(new NpcShopItem());
                }
            }
        }
    }
}