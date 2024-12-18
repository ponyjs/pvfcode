using GMTool.Dot.taiwan_billing;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PvfCode.Converts.GMTool
{
    public class ConverterTopUpType:IValueConverter
    {
        private string cash_cera = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_cash_cera");
        private string cash_cera_point = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_cash_cera_point");
        private string SP = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_SP");
        private string TP = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_tp");
        private string QP = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_qp");
        private string 决斗胜点 = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_duel");
        private string 疲劳值 = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_fatigue");
        private string 胜利场次 = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_Type_win");
        private string 失败场次 = AppSetting.Instance.GetIlogger()?.GetStr("RechargeOption_Type_lose");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            switch ((TopUpType)value)
            {
                case TopUpType.点券:
                    return cash_cera;
                case TopUpType.代币券:
                    return cash_cera_point;
                case TopUpType.SP:
                    return SP;
                case TopUpType.TP:
                    return TP;
                case TopUpType.QP技能点:
                    return QP;
                case TopUpType.胜点:
                    return 决斗胜点;
                case TopUpType.疲劳值:
                    return 疲劳值;
                case TopUpType.胜利场次:
                    return 胜利场次;
                case TopUpType.失败场次:
                    return 失败场次;
            }
            return "语言包内未找到";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
          
            if (value.ToString() == cash_cera)
            {
                return TopUpType.点券;
            }
            else if (value.ToString() == cash_cera_point)
            {
                return TopUpType.代币券;
            }
            else if (value.ToString() ==  SP)
            {
                return TopUpType.SP;
               
            }
            else if (value.ToString() == SP)
            {
                return TopUpType.SP;

            }
            else if (value.ToString() == TP)
            {
                return TopUpType.TP;
            }
            else if (value.ToString() == QP)
            {
                return TopUpType.QP技能点;
            }
            else if (value.ToString() == 决斗胜点)
            {
                return TopUpType.胜点;
            }
            else if (value.ToString() == 疲劳值)
            {
                return TopUpType.疲劳值;
            }
            else if (value.ToString() == 胜利场次)
            {
                return TopUpType.胜利场次;
            }
            else if (value.ToString() == 失败场次)
            {
                return TopUpType.失败场次;
            }

            return null;
        }
    }
}
