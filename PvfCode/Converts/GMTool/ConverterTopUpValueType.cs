using GMTool.Dot.taiwan_billing;
using PvfCode.Services.PvfParsingNew.EditorPrivew;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.GMTool
{
    public class ConverterTopUpValueType : IValueConverter
    {
        private string StrCny = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_ValueType1");
        private string StrNumber = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_ValueType2");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((TopUpValueType)value)
            {
                case TopUpValueType.元:
                    return StrCny;

                case TopUpValueType.点:
                    return StrNumber;
            }
            return "语言包内未找到";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var va = value.ToString();
            if (value.ToString() == StrCny)
            {
                return TopUpValueType.元;
            }
            else if (value.ToString() == StrNumber)
            {
                return TopUpValueType.点;
            }
            return null;
        }
    }
}