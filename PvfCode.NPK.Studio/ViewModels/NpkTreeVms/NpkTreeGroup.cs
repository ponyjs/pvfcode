using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.Xpf;
using PvfCode.NPK.Studio.Command;
using PvfCode.NPK.Studio.MvvmServices;
using PvfCode.NPK.Utils.Models;
using Swordfish.NET.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Utools;

namespace PvfCode.NPK.Studio.ViewModels.NpkTreeVms
{
    public class NpkTreeGroup : ViewModelBase
    {
        private ObservableConcurrentDictionaryEx<string, NpkFile> _Items;

        public ObservableConcurrentDictionaryEx<string, NpkFile> Items
        {
            get { return _Items; }
            set
            {
                _Items = value;
                this.RaisePropertyChanged(nameof(Items));
            }
        }

        public NpkTreeBase SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set { SetProperty(() => SelectedItem, value); }
        }
        /// <summary>
        /// 获取选中的imagePack
        /// </summary>
        /// <param name="packOut"></param>
        /// <returns></returns>
        public bool GetSelectedImagePack(out ImagePack packOut)
        {
            if (SelectedItem!= null && SelectedItem is ImagePack pack)
            {
                packOut = pack;
                return true;    
            }
            packOut = null;
            return false;
        }
        public NpkTreeGroup()
        {
            this.Items = new();
            ChldrenSelector = new NpkTreeChildrenSelector(GetChildItems);
        }

        /// <summary>
        /// NPK是否已经载入
        /// </summary>
        /// <returns></returns>
        public bool IsOpen(string npkFilePath)
        {
            if (_Items == null) return false;

            return this._Items.ContainsKey(npkFilePath);
        }

        public void Add(string npkFilePath, NpkFile file)
        {
            this.Items.AddTry(npkFilePath, file);
            this.Items.NotifyObserversOfChange();
        }

        public KeyValuePair<string, NpkFile>? GetNpkFileRow(string key)
        {
            if (this._Items.ContainsKey(key))
            {
                foreach (var item in _Items.ToArray())
                {
                    if (item.Key == key)
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        #region Selector

        /// <summary>
        /// 子节点选择器
        /// </summary>
        public NpkTreeChildrenSelector ChldrenSelector { get; set; }

        private IEnumerable GetChildItems(object obj)
        {
            if (obj == null) return null;

            if (obj is KeyValuePair<string, NpkFile> npkFile)
            {
                return npkFile.Value.Items;
            }
            else if (obj is ImagePack pack)
            {
            }
            return null;
            //KeyValuePair<string, NpkTreeBase>? item = (KeyValuePair<string, NpkTreeBase>)obj;
            //if (item == null) return null;
            ////if (item.Value.IsFile || !item.Value.HaveChildren()) return null;
            //if (item.Value.Value.IsFileMethon()) return null;
            ////.ToArray().OrderBy(it => it.Key).OrderBy(it => it.Value.IsFile)
            //return item.Value.Value.Children;
        }

        #endregion Selector

        /// <summary>
        /// 节点被鼠标双击
        /// </summary>
        /// <param name="nodeClickArgs"></param>
        [Command]
        public void NodeDoubleClick(NodeClickArgs nodeClickArgs)
        {
            if (nodeClickArgs.Item is KeyValuePair<string, NpkFile> npkFile)
            {
                var node = AppCore.MainVm.ServiceNpkTree.ContentToNode(nodeClickArgs.Item);
                if (node != null)
                {
                    node.IsExpanded = !node.IsExpanded;
                }
            }
            else if (nodeClickArgs.Item is ImagePack pack)
            {
            }
        }

        public void Remove(string npkFile)
        {
            if (this._Items.ContainsKey(npkFile))
            {
                this._Items.Remove(npkFile);
                this.Items.NotifyObserversOfChange();
            }
        }

        [Command]
        public void OnGoToNpkFile(KeyValuePair<string, NpkFile> row)
        {
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (!isCtrl) return;
            if (!System.IO.File.Exists(row.Key))
            {
                //
                AppCore.ShowMessage($"找不到该文件：{row.Key}");
            }
            else
            {
                Utools.FileHelper.OpenFolderAndSelectFile(row.Key);
            }
        }
    }
}