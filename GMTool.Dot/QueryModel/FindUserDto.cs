using DevExpress.Mvvm;
using GMTool.Dot.QueryModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.Dot.QueryModel
{
    public class FindUserDto : ViewModelBase, ICloneable
    {
        private string _Keyword;

        public string Keyword
        {
            get
            {
                if (_Keyword == null)
                {
                    _Keyword = string.Empty;
                }
                return Utools.CodingHelper.GbkToLatin1New(_Keyword);
            }
            set
            {
                this._Keyword = value;
                this.RaisePropertyChanged(nameof(Keyword));
            }
        }

        /// <summary>
        /// 查找类型
        /// </summary>
        public FindUserType FindUserType
        {
            get { return GetProperty(() => FindUserType); }
            set { SetProperty(() => FindUserType, value); }
        }

        /// <summary>
        /// 开头匹配
        /// </summary>
        public bool IsStartMatch
        {
            get { return GetProperty(() => IsStartMatch); }
            set { SetProperty(() => IsStartMatch, value); }
        }

        /// <summary>
        /// 全词匹配
        /// </summary>
        public bool WholeWordMatch
        {
            get { return GetProperty(() => WholeWordMatch); }
            set { SetProperty(() => WholeWordMatch, value); }
        }

        /// <summary>
        /// 过滤假人
        /// </summary>
        public bool FilterDummies
        {
            get { return GetProperty(() => FilterDummies); }
            set { SetProperty(() => FilterDummies, value); }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public FindUserDto CloneData()
        {
            return (FindUserDto)this.Clone();
        }
    }
}