using DevExpress.Mvvm.POCO;
using PvfCode.Models.Pvf;
using PvfCode.Models.Pvf.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Services.GMTool.Models
{
    public class ItemCodePostalData
    {
        public readonly PvfFile File;
        private readonly PvfGroup Pvf;

        public ItemCodePostalData(PvfFile file, PvfGroup pack)
        {
            File = file;
            Pvf = pack;
        }

        public string ItemCodeStr
        {
            get { return $"<{File.ItemCode}>"; }
        }

        public int ItemCode
        {
            get { return this.File?.ItemCode == null ? -1 : this.File.ItemCode.Value; }
        }

        public string ItemName
        {
            get
            {
                var itemName = Pvf.GetItemName(File);
                if (string.IsNullOrEmpty(itemName))
                {
                    itemName = "未设定[name]";
                }
                return itemName;
            }
        }

        public int Rarity
        {
            get
            {
                File.GetRarity(Pvf, out int rarity);
                return rarity;
            }
        }

        public bool IsEqu
        {
            get
            {
                return this.File.FileType == PvfFileType.equ;
            }
        }

        public EquTypeDefault EquType
        {
            get
            {
                return this.File.GetEquType(this.Pvf);
            }
        }

        public ImageSource Icon
        {
            get
            {
                if (ImagePack2Service.Instance.TreeGetIcon(this.Pvf, this.File, out var icon))
                {
                    return icon;
                }
                return null;
            }
        }
    }
}