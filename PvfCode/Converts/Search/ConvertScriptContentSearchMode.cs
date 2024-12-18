using PvfCode;
using PvfCode.Services.SearchModel.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace Converts.Search
{
    internal class ConvertScriptContentSearchMode : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((ScriptContentSearchMode)value)
            {
                case ScriptContentSearchMode.二进制:
                    return AppCore.Logger.GetStr("GlobalSearchWindow_ScriptFileSearchTypeComboBoxItem1");

                case ScriptContentSearchMode.基于文本:
                    return AppCore.Logger.GetStr("GlobalSearchWindow_ScriptFileSearchTypeComboBoxItem2");

                default:
                    return AppCore.Logger.GetStr("GlobalSearchWindow_ScriptFileSearchTypeComboBoxItem2");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            if (value.ToString().Contains(AppCore.Logger.GetStr("GlobalSearchWindow_ScriptFileSearchTypeComboBoxItem1")))
            {
                return ScriptContentSearchMode.二进制;
            }
            return ScriptContentSearchMode.基于文本;
        }
    }
}