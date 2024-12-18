using PvfCode.Services.PreviewPvfFileFolder.Stackable;
using PvfCode.Services.PreviewPvfFileFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.Preview
{
    /// <summary>
    /// 道具预览 子类型选择器
    /// </summary>
    public class PvfFilePreviewStackableContentTemplateSelector : DataTemplateSelector
    {
        public DataTemplate 礼包 { get; set; }
        public DataTemplate Stackable_附魔宝珠 { get; set; }
        public DataTemplate Stackable_时装礼包可选 { get; set; }
        public DataTemplate NullControl { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item == null) return NullControl;

            if (item is StackablePreviewBase stackableBase)
            {
                switch (stackableBase.StackableType)
                {
                    case Models.Pvf.Enums.Stackable.StackableType.消耗品_礼包_0:
                    case Models.Pvf.Enums.Stackable.StackableType.消耗品_礼包_1:
                    case PvfCode.Models.Pvf.Enums.Stackable.StackableType.消耗品_点券盒子_0:
                    case Models.Pvf.Enums.Stackable.StackableType.消耗品_点券盒子_1:
                        return 礼包;

                    case Models.Pvf.Enums.Stackable.StackableType.消耗品_附魔宝珠_0:
                        return Stackable_附魔宝珠;

                    case Models.Pvf.Enums.Stackable.StackableType.消耗品_可选属性的时装礼包_0:
                    case Models.Pvf.Enums.Stackable.StackableType.消耗品_点卷礼包_0:
                        return Stackable_时装礼包可选;
                }
                return NullControl;
            }

            //return null;
            return base.SelectTemplate(item, container);
        }
    }
}