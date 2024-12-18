using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace PvfCode.Converts.Search
{
    public class ConvertFileTypeHasSet : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            return (List<string>)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (value == null || value?.ToString()?.Length == 0) return null;
            List<string> re = new();
            if (value is string)
            {
                var arr = value.ToString()?.Split(';');
                if (arr == null) return null;

                foreach (var str in arr)
                {
                    re.Add(str);
                }

            }
            else
            {
                var s = (List<object>)value;

                re = s.ConvertAll(it => (string)it);
            }
            if (re.Count == 0) return null;

            return re.ToHashSet().ToList();
            //return (List<PvfFileType>)s;
            //return (List<PvfFileType>)value;
        }
    }
}