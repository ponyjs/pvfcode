using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace PvfCode.Converts.TextEdit
{
    /// <summary>
    /// 编辑器菜单的注释按钮是否显示 目前仅NUT显示
    /// </summary>
    public class ConverterFileTypeShowCommentBarButton : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return false;
            }
            return (PvfFileType)value == PvfFileType.nut;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
