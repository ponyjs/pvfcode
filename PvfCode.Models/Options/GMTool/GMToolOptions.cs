using DevExpress.Mvvm;
using GMTool.Dot;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options.GMTool
{
    [JsonObject(MemberSerialization.OptOut)]
    public class GMToolOptions : ViewModelBase
    {
        private string _PostalSendTitle;

        public string PostalSendTitle
        {
            get
            {
                if (string.IsNullOrEmpty(_PostalSendTitle))
                {
                    _PostalSendTitle = "pvfUtility";
                }
                return _PostalSendTitle;
            }
            set
            {
                _PostalSendTitle = value;
                this.RaisePropertyChanged(nameof(PostalSendTitle));
            }
        }

        private string _PostalSendText;

        public string PostalSendText
        {
            get
            {
                if (string.IsNullOrEmpty(_PostalSendText))
                {
                    _PostalSendText = "TestPostal";
                }
                return _PostalSendText;
            }
            set
            {
                _PostalSendText = value;
                this.RaisePropertyChanged(nameof(PostalSendText));
            }
        }

        private TopUpOptions _TopUpOptions;

        /// <summary>
        /// 充值选项
        /// </summary>
        public TopUpOptions TopUpOptions
        {
            get
            {
                if (_TopUpOptions == null)
                {
                    _TopUpOptions = new TopUpOptions();
                }
                return _TopUpOptions;
            }
            set
            {
                _TopUpOptions = value;
            }
        }

        private List<int> _UpgradeValueList;

        /// <summary>
        /// 强化数值列表
        /// </summary>
        [JsonIgnore]
        public List<int> UpgradeValueList
        {
            get
            {
                if (_UpgradeValueList == null)
                {
                    _UpgradeValueList = new List<int>();
                    for (int i = 0; i < 32; i++)
                    {
                        _UpgradeValueList.Add(i);
                    }
                }
                return _UpgradeValueList;
            }
        }
    }
}