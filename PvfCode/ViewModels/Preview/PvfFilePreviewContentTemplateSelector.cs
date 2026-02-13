using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.Services.PreviewPvfFileFolder.NpcShop;
using PvfCode.Services.PreviewPvfFileFolder.Stackable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PvfCode.ViewModels.Preview
{
    public class PvfFilePreviewContentTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Equipment { get; set; }
        public DataTemplate StackableDefaultTemplate { get; set; }
        public DataTemplate Stkable_设计图 { get; set; }
        public DataTemplate Stackable_附魔卡片 { get; set; }
        public DataTemplate NpcShop { get; set; }
        public DataTemplate AniPreview { get; set; }
        public DataTemplate ObjPreview { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item == null) return null;

            if (item is FilePreviewData_Ani)
            {
                return AniPreview;
            }
            else if (item is FilePreviewData_Obj)
            {
                return ObjPreview;
            }
            else if (item is FilePreviewData_Equ)
            {
                return Equipment;
            }
            else if (item is StackablePreviewBase stackableBase)
            {
                switch (stackableBase.StackableType)
                {
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_杂七杂八_0:

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_装备类_1:

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_药剂类_2:

                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.设计图_装备类_5:
                        return Stkable_设计图;

                    case Models.Pvf.Enums.Stackable.StackableType.材料_附魔卡片_1:

                        return Stackable_附魔卡片;
                }

                return StackableDefaultTemplate;
            }
            else if (item is NpcShopPreviewViewModel)
            {
                return this.NpcShop;
            }

            //return null;
            return base.SelectTemplate(item, container);
        }
    }
}
