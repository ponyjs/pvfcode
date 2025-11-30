using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Swordfish.NET.Collections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using WinCopies.Util;

namespace PvfCode.Models.Pvf
{
    public class EquipmentPartSetTable
    {
        public EquipmentPartSetTable()
        {
            Clear();
        }

        public Dictionary<int, Dictionary<string, EquipmentPartSet>> Items { get; set; }

        public Dictionary<string, Dictionary<string, EquipmentPartSet>> PathItems { get; set; }

        public void Clear()
        {
            Items = new();
            PathItems = new();
        }

        public Task Init(PvfPack pack, Dictionary<int, Dictionary<string, EquipmentPartSet>> dic)
        {
            const string equHeader = "equipment";
            Clear();
            int partSetId = pack.Strtable.GetStringTableId("[part set index]");
            int equipmenttypeSectionId = pack.Strtable.GetStringTableId("[equipment type]");
            if (partSetId == -1)
            {
                AppSetting.Instance.GetIlogger()?.Error("套装文件加载失败 字符串表中不存在标签：[part set index] ");
                return Task.CompletedTask;
            }

            Parallel.ForEach(pack.FileList.Where(it => it.Value.FilePathHeader == equHeader && it.Value.IsScriptFile && it.Value.FileType == PvfFileType.equ).Select(it => it.Value), (file) =>
            {
                if (FindPartSetIndex(pack, file, partSetId, equipmenttypeSectionId, out var parId, out var equType))
                {
                    if (dic.TryGetValue(parId.Value, out var list))
                    {
                        if (list.TryGetValue(equType, out var info))
                        {
                            lock (this)
                            {
                                info.ReferencesFiles.Add(new EquipmentPartSet.ReferencesRowViewModel(file));
                                if (info.ReferencesNumber == 0)
                                {
                                    string name = pack.GetItemName(file);
                                    if (!string.IsNullOrEmpty(name))
                                    {
                                        info.SetItemName(name);
                                    }
                                }
                                info.ReferencesNumber++;
                            }
                        }
                    }
                }
            });
            Items = dic;
            AppSetting.Instance.GetIlogger().Success("套装数量：" + dic.Count);
            foreach (var item in Items)
            {
                var partFilePath = item.Value.Values.FirstOrDefault()?.ParFile?.FileName;
                if (partFilePath != null && !PathItems.ContainsKey(partFilePath))
                {
                    this.PathItems.Add(partFilePath, item.Value);
                }
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 查找EQU文件中的套装ID
        /// </summary>
        /// <returns></returns>
        private bool FindPartSetIndex(PvfPack pvf, PvfFile file, int partSetId, int equipmenttypeSectionId, out int? Id, out string? equType)
        {
            Id = null;
            equType = null;
            if (file == null) return false;
            var data = file.Data;
            var datalen = file.DataLen;
            if (data == null || datalen < 7) return false;
            int success = 0;
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < datalen - 4; index += 5)
            {
                var type = data[index];
                switch (type)
                {
                    case 5:
                        int sectionId = BitConverter.ToInt32(data, index + 1);
                        if (sectionId == partSetId && index + 5 < datalen && data[index + 5] == 2)
                        {
                            Id = BitConverter.ToInt32(data, index + 6);
                            success++;
                            if (equType != null && Id != null) return true;
                        }
                        else if (sectionId == equipmenttypeSectionId && index + 5 < datalen && data[index + 5] == 7)
                        {
                            equType = pvf.Strtable.GetStringItem(BitConverter.ToInt32(data, index + 6));
                            success++;
                            if (equType != null && Id != null) return true;
                        }
                        break;
                }
            }
            return false;
        }
    }

    /// <summary>
    /// 套装属性文件信息
    /// </summary>
    public class EquipmentPartSet : ViewModelBase
    {
        private string _Name;

        public string Name
        {
            get
            {
                if (ReferencesNumber == 0 || ReferencesNumber > 1)
                {
                    return _Name;
                }

                return string.IsNullOrEmpty(ItemName) ? _Name : ItemName;
            }
            set
            {
                _Name = value;
            }
        }

        private string ItemName { get; set; }

        public void SetItemName(string name)
        {
            if (this.ReferencesNumber == 0)
            {
                this.ItemName = name;
            }
        }

        /// <summary>
        /// 套装属性文件 只有一个时则表示没有被多个引用
        /// </summary>
        public ObservableCollection<ReferencesRowViewModel> ReferencesFiles { get; set; }

       

        public PvfFile ParFile { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string EquType { get; set; }

        /// <summary>
        /// 该部件引用次数
        /// </summary>
        public int ReferencesNumber { get; set; }

        public string ReferencesNumberText
        {
            get
            {
                return $"被：{ReferencesNumber}个装备引用";
            }
        }

        public EquipmentPartSet()
        {
            this.ReferencesFiles = new();
        }

        public PvfFile? GetFile()
        {
            if (ReferencesFiles == null || this.ReferencesFiles.Count == 0) return null;
            return this.ReferencesFiles.FirstOrDefault()?.File;
        }

        public IEnumerable<string> GetFilePaths()
        {
            return this.ReferencesFiles.Where(it => it.File != null).Select(it => it.File.FileName);
        }

        public void SetReferencesFilePack(PvfPack pvf)
        {
            if (this.ReferencesFiles != null)
            {
                foreach (var item in ReferencesFiles)
                {
                    item.SetPack(pvf);
                }
            }
        }

        public class ReferencesRowViewModel
        {
            public ReferencesRowViewModel(PvfFile file)
            {
                this.File = file;
            }

            private PvfPack Pvf;
            public readonly PvfFile File;

            public string ItemName
            {
                get
                {
                    var name = this.Pvf.GetItemName(this.File);
                    if (string.IsNullOrEmpty(name))
                    {
                        name = File.FileName;
                    }
                    return name;
                }
            }

            public int? Rarity
            {
                get
                {
                    if (this.File.GetRarity(this.Pvf, out int r))
                    {
                        return r;
                    }
                    return null;
                }
            }

            public void SetPack(PvfPack pvf)
            {
                if (this.Pvf != pvf)
                {
                    this.Pvf = pvf;
                }
            }
        }
    }
}