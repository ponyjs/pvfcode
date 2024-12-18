using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using PvfCode.ViewModels.independent_drop.DropList;
using PvfCode.ViewModels.SearchPvf.SearchName;
using PvfCode.Views.independent_drop;
using PvfCode.Views.SearchPvf.SearchName;
using PvfCodeViewModels.SearchPvf.SearchName;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WinCopies.Util;

namespace PvfCode.ViewModels.independent_drop
{
    /// <summary>
    /// 独立掉落 批量代码选择器
    /// </summary>
    public class ViewDropSelectItemCodesViewModel : SearchNameViewModel<ListItemSelect>
    {
        /// <summary>
        /// 掉落权重
        /// </summary>
        public int DropWeight
        {
            get { return GetProperty(() => DropWeight); }
            set { SetProperty(() => DropWeight, value); }
        }

        public ViewDropSelectItemCodesViewModel()
        {
            this.DropWeight = 1000;
            ShowGroupPanel = true;
            Type = SearchNameViewModelType.ItemCodeSelectTool;
            this.InitLstName(new List<string>() { "equipment", "stackable" }, true);
        }

        [Command]
        public override void OnAddRightGroup()
        {
            if (this.SelectedItems.Count > 0)
            {
                if (this.AddGroupCheckRepeat)
                {
                    List<ListItemSelect> items = new();
                    var has = GroupItems.Select(it => it.FilePath).ToHashSet();
                    foreach (var item in SelectedItems.ToArray())
                    {
                        if (!has.Contains(item.FilePath))
                        {
                            item.DropWeight = DropWeight;
                            items.Add(item);
                        }
                    }
                    this.GroupItems.AddRange(items);
                }
                else
                {
                    foreach (var item in SelectedItems.ToArray())
                    {
                        item.DropWeight = DropWeight;
                    }
                    this.GroupItems.AddRange(this.SelectedItems);
                }
                UpdateGroupItemsCount();
            }
        }

        /// <summary>
        /// 去除重复
        /// </summary>
        [Command]
        public override void OnRemoveDuplicate()
        {
            if (GroupItems != null && GroupItems.Any())
            {
                HashSet<string> log = new HashSet<string>();
                List<ListItemSelect> items = new List<ListItemSelect>();
                foreach (var item in GroupItems)
                {
                    if (!log.Contains(item.FilePath))
                    {
                        log.Add(item.FilePath);
                        items.Add(item);
                    }
                }
                this.GroupItems.Clear();
                this.GroupItems.AddRange(items);
                UpdateGroupItemsCount();
            }
        }
    }
}