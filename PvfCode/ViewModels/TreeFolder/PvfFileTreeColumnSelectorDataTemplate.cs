using System.Windows;
using System.Windows.Controls;

namespace PvfCode.ViewModels.TreeFolder
{
    internal class PvfFileTreeColumnSelectorDataTemplate : DataTemplateSelector
    {
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            // Determine the resource key to use
            var key = "PvfFileTreeColumnTemplate";
            // Find the resource starting from the container
            return ((FrameworkElement)container).FindResource(key) as DataTemplate;
        }
    }
}