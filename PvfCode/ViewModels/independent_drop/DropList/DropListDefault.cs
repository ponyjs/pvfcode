using DevExpress.Mvvm;
using DevExpress.Mvvm.Native;
using PvfCode;
using PvfCode.Dot;
using PvfCode.ViewModels.independent_drop.DropList;
using PvfCode.ViewModels.independent_drop.Enums;
using PvfCode.ViewModels.SearchPvf.SearchName;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PvfCode.ViewModels.independent_drop.DropList
{
    /// <summary>
    /// 掉落类型 List
    /// </summary>
    public class DropListList : DropListBase
    {
        public DropListList(ConcurrentObservableCollection<ListItem> items)
        {
            Items = items;
        }

        public override ResultData<string> ToText()
        {
            StringBuilder bui = new StringBuilder();
            foreach (var item in this.Items)
            {
                bui.AppendLine($"{item.ItemCode}\t{item.DropWeight}");
            }
            return new ResultData<string>()
            {
                Data = bui.ToString()
            };
        }
    }

    public class ListItem : ItemNameSearchResultBase
    {
        private int _ItemCode;

        public override int? ItemCode
        {
            get
            {
                return _ItemCode;
            }
            set
            {
                if (value == null)
                {
                    value = -1;
                }
                _ItemCode = value.Value;
                this.RaisePropertyChanged(nameof(ItemCode));
                this.RaisePropertyChanged(nameof(ItemName));
            }
        }

        public override string ItemName
        {
            get
            {
                string? filePath = AppCore.ViewModelBase.PVF.ListFileTable.ItemCodeConvertFilePath(new List<string> { "stackable", "equipment" }, this.ItemCode.Value);
                if (filePath == null)
                {
                    return string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotFindCode"), ItemCode);
                }
                string name = AppCore.ViewModelBase.PVF.GetItemName(filePath);
                return string.IsNullOrEmpty(name) ? AppSetting.Instance.GetIlogger()?.GetStr("CannotFindItemName") :
                    name.Replace("\r\n", string.Empty);
            }
        }

        private int _DropWeight;

        /// <summary>
        /// 掉落权重
        /// </summary>
        public int DropWeight
        {
            get { return _DropWeight; }
            set { _DropWeight = value; this.RaisePropertiesChanged(nameof(DropWeight)); }
        }
        private int _mapping_table;
        /// <summary>
        /// 0_job_mapping_table.etc
        /// </summary>
        public int mapping_table
        {
            get { return _mapping_table; }
            set { _mapping_table = value; }
        }
    }

    public class ListItemSelect : ListItem
    {
        public override int? ItemCode
        {
            get
            {
                return GetItemCode();
            }
        }

        public override string ItemName
        {
            get

            {
                return this.GetItemName();
            }
        }
    }
}