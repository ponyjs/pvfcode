using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.Bars
{
    public class BarItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate BarCheckItemTemplate { get; set; }
        public DataTemplate BarItemTemplate { get; set; }
        public DataTemplate BarSubItemTemplate { get; set; }
        public DataTemplate BarItemSeparatorTemplate { get; set; }
        public DataTemplate BarComboBoxTemplate { get; set; }

        public DataTemplate BarLook { get; set; }
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            BarCommandViewModel commandViewModel = item as BarCommandViewModel;
            if (commandViewModel != null)
            {
                DataTemplate template = null;
                switch (commandViewModel.BarItemType)
                {
                    case BarType.Default:
                        template = BarItemTemplate;
                        break;

                    case BarType.ComboBox:
                        template = BarComboBoxTemplate;
                        break;

                    case BarType.Separator:
                        template = BarItemSeparatorTemplate;
                        break;

                    case BarType.SubItem:
                        template = BarSubItemTemplate;
                        break;

                    case BarType.CheckBox:
                        template = this.BarCheckItemTemplate;
                        break;
                    case BarType.Look:
                        template = this.BarLook;
                        break;
                }

                return template;
            }
            return base.SelectTemplate(item, container);
        }
    }

    public class BarTemplateSelector : DataTemplateSelector
    {
        public DataTemplate MainMenuTemplate { get; set; }
        public DataTemplate ToolbarTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            BarModel barModel = item as BarModel;
            if (barModel != null)
            {
                return barModel.IsMainMenu ? MainMenuTemplate : ToolbarTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }
}