using System;
using System.Globalization;
using System.Windows.Data;

namespace PvfCode.Converts.TextEdit
{
    /// <summary>
    /// 编辑器保存按钮图像转换器
    /// </summary>
    public class ConvertEditorSaveButtonIcon : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !System.Convert.ToBoolean(value))
            {
                return Res.Instance.Editor.SaveFileDialogControl_16x;
            }

            return Res.Instance.Editor.SaveFileDialogControl_16x_2;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}