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
    public class ConverterPostalType : IValueConverter
    {
        private string 普通邮件 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_Normal");
        private string 时装邮件 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_Fashion");
        private string 宠物 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_Pet");
        private string 宠物蛋 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_PetEgg");
        private string 点券 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_Cera");
        private string 代币券 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_CeraPoint");
        private string 金币 = AppSetting.Instance.GetIlogger()?.GetStr("PostalType_Gold");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;

            switch ((PostalType)value)
            {
                case PostalType.普通邮件:
                    return 普通邮件;

                case PostalType.时装邮件:
                    return 时装邮件;

                case PostalType.宠物:
                    return 宠物;

                case PostalType.宠物蛋:
                    return 宠物蛋;

                case PostalType.点券:
                    return 点券;

                case PostalType.代币券:
                    return 代币券;

                case PostalType.金币:
                    return 金币;
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch (value.ToString())
            {
                case "普通邮件":
                    return PostalType.普通邮件;

                case "时装邮件":
                    return PostalType.时装邮件;

                case "宠物":
                    return PostalType.宠物;

                case "宠物蛋":
                    return PostalType.宠物蛋;

                case "点券":
                    return PostalType.点券;

                case "代币券":
                    return PostalType.代币券;

                case "金币":
                    return PostalType.金币;
            }
            return null;

        }
    }
}