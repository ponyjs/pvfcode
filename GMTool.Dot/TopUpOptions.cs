using DevExpress.Mvvm;
using GMTool.Dot.taiwan_billing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.Dot
{
    /// <summary>
    /// 充值选项
    /// </summary>
    public class TopUpOptions : ViewModelBase
    {
        private int _RechargeOption_Ratio;

        /// <summary>
        /// 充值比例
        /// </summary>
        public int RechargeOption_Ratio
        {
            get
            {
                if (_RechargeOption_Ratio <= 0)
                {
                    _RechargeOption_Ratio = 1000;
                }
                return _RechargeOption_Ratio;
            }
            set
            {
                _RechargeOption_Ratio = value;
                this.RaisePropertyChanged(nameof(RechargeOption_Ratio));
            }
        }

        private int _Value;

        /// <summary>
        /// 充值数量
        /// </summary>
        public int Value
        {
            get
            {
                if (_Value <= 0)
                {
                    _Value = 100;
                }
                return _Value;
            }
            set
            {
                _Value = value;
                this.RaisePropertyChanged(nameof(Value));
            }
        }

        /// <summary>
        /// 充值 Value类型
        /// </summary>
        public TopUpValueType TopUpValueType
        {
            get { return GetProperty(() => TopUpValueType); }
            set { SetProperty(() => TopUpValueType, value); }
        }

        /// <summary>
        /// 充值类型
        /// </summary>
        public TopUpType TopUpType
        {
            get { return GetProperty(() => TopUpType); }
            set { SetProperty(() => TopUpType, value); }
        }

        public TopUpType ClearTopUpType
        {
            get { return GetProperty(() => ClearTopUpType); }
            set { SetProperty(() => ClearTopUpType, value); }
        }
    }
}