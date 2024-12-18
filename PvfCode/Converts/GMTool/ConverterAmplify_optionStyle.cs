using GMTool.SqlModel.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.GMTool
{
    public class ConverterAmplify_optionStyle : IValueConverter
    {
        private string 无红字 = AppSetting.Instance.GetIlogger()?.GetStr("Amplify_option_Type_Normal");

        // 体力
        private string 体力 = AppSetting.Instance.GetIlogger()?.GetStr("Amplify_option_Type_Fatigue");

        // 精神
        private string 精神 = AppSetting.Instance.GetIlogger()?.GetStr("Amplify_option_Type_Spirit");

        // 力量
        private string 力量 = AppSetting.Instance.GetIlogger()?.GetStr("Amplify_option_Type_Strength");

        // 智力
        private string 智力 = AppSetting.Instance.GetIlogger()?.GetStr("Amplify_option_Type_Intelligence");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            switch ((Amplify_optionStyle)value)
            {
                case Amplify_optionStyle.无红字:
                    return 无红字;

                case Amplify_optionStyle.体力:
                    return 体力;

                case Amplify_optionStyle.精神:
                    return 精神;

                case Amplify_optionStyle.力量:
                    return 力量;

                case Amplify_optionStyle.智力:
                    return 智力;
            };

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch (value.ToString())
            {
                case "无红字":
                    return Amplify_optionStyle.无红字;

                case "体力":
                    return Amplify_optionStyle.体力;

                case "精神":
                    return Amplify_optionStyle.精神;

                case "力量":
                    return Amplify_optionStyle.力量;

                case "智力":
                    return Amplify_optionStyle.智力;

                default:
                    return null;
            }
            return null;
        }
    }
}