using PvfCode.Models.BatchOperation.Enums;
using PvfCode.Models.Pvf.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.PvfRelease
{
    public class ConverterPvfRelease_TargetType : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((PvfReleaseType)value)
            {
                case PvfReleaseType.客户端:
                    return AppCore.Logger.GetStr("ViewPvfRelease_TargetType_Client");

                case PvfReleaseType.服务端:
                    return AppCore.Logger.GetStr("ViewPvfRelease_TargetType_Server");

                default:
                    return AppCore.Logger.GetStr("ViewPvfRelease_TargetType_Server");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            if (value.ToString() == (AppCore.Logger.GetStr("ViewPvfRelease_TargetType_Client")))
            {
                return PvfReleaseType.客户端;
            }
            return PvfReleaseType.服务端;
        }
    }
}