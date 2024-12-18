using DevExpress.Mvvm.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Converts
{
    public class EventArgsConverterSenderAndArgs : IEventArgsConverter
    {
        public object Convert(object sender, object args)
        {
            //((RoutedEventArgs)args).Handled = true;
            return new Tuple<object, object>(sender, args);
        }
    }
}