using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinCopies.Util;

namespace PvfCode.Services.PreviewPvfFileFolder.Stackable.Models
{
    /// <summary>
    /// 宝珠属性
    /// </summary>
    public class EnchantWasteInfo
    {
        public string? EquTypes { get; set; }
        public string? Text { get; set; }
        public EnchantWasteInfo(PvfFile file,PvfGroup group)
        {
            if (file.GetSectionIntValue("[monster card id]",group,out var cardId))
            {
                string? cardFilePath = group.ListFileTable.ItemCodeConvertFilePath( "stackable", cardId);
                if (string.IsNullOrEmpty(cardFilePath))
                {
                    return;
                }
                if (group.FileList.TryGetValue(cardFilePath,out var cardFile) && cardFile!= null)
                {
                    ServiceStackable serviceStackable = new ServiceStackable(group, cardFile);
                    if (serviceStackable.GetEnchantCardInfo(out var info))
                    {
                        EquTypes = info.EquipPartsText;
                        Text = info.EquBlueAttributes;
                    }
                }
            }
        }
    }
}
