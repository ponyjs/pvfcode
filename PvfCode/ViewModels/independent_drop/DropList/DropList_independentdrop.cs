using PvfCode.Dot;
using PvfCode.Models.Pvf;
using PvfCode.ViewModels.independent_drop.DropList;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using WinCopies.Util;

namespace PvfCode.ViewModels.independent_drop.DropList
{
    /// <summary>
    /// 使用一个单独的lst文件来控制掉落
    /// </summary>
    public class DropList_independentdrop : DropListBase
    {
        private readonly Dictionary<int, KeyValuePair<List<ListItem>, LstItem>> DIC;

        /// <summary>
        /// 该掉落文件的路径
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// etc/independentdrop.lst的编号
        /// </summary>
        public int LstId
        {
            get { return GetProperty(() => LstId); }
            set { SetProperty(() => LstId, value, LstIdChanged); }
        }

        /// <summary>
        /// lst编号更改时重新读取 并且这里应该设定错误信息
        /// </summary>
        private void LstIdChanged()
        {
            if (this.DIC != null)
            {
                if (this.DIC.TryGetValue(LstId, out var val))
                {
                    this.Items = new ConcurrentObservableCollection<ListItem>();
                    this.Items.AddRange(val.Key);

                    this.FilePath = val.Value.FullPath;
                }
                else
                {
                    this.Items = null;
                }
                this.RaisePropertyChanged(nameof(this.Items));
            }
        }

        public DropList_independentdrop(int lstId, IList<ListItem> listItems, string filePath, Dictionary<int, KeyValuePair<List<ListItem>, LstItem>> dic)
        {
            this.Items = new ConcurrentObservableCollection<ListItem>();
            this.Items.AddRange(listItems);
            this.FilePath = filePath;
            this.LstId = lstId;
            this.DIC = dic;
        }

        public override ResultData<string> ToText()
        {
            ResultData<string> re = new ResultData<string>();
            var status = SaveLstFile();
            if (status.IsError)
            {
                re.Msg = status.Msg;
            }
            re.Data = this.LstId.ToString();
            if (!this.DIC.ContainsKey(this.LstId))
            {
                re.Msg += $"|{string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LstIdNotExist"), LstId)}"; ;
            }
            return re;
        }

        private ResultData SaveLstFile()
        {
            ResultData re = new ResultData();
            StringBuilder bui = new StringBuilder("#PVF_File\r\n[list]\r\n");
            foreach (var item in this.Items)
            {
                bui.AppendLine($"{item.ItemCode}\t{item.DropWeight}");
            }
            bui.AppendLine("[/list]");
            if (AppCore.ViewModelBase.PVF.FileAny(this.FilePath))
            {
                AppCore.ViewModelBase.PVF.SaveFileText(this.FilePath, bui.ToString());
            }
            else
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_DropFileNotExist"), FilePath);
            }
            return re;
        }
    }
}