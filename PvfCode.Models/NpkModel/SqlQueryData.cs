using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.NpkModel
{
    /// <summary>
    /// IMG查询
    /// </summary>
    public class SqlQueryData : ViewModelBase
    {
        private string npkName;
        public string NpkName
        {
            get {


                return npkName?.ToLower();
            }
            set { npkName = value; this.RaisePropertyChanged(nameof(NpkName)); }
        }

        public string ImgName
        {
            get { return GetProperty(() => ImgName); }
            set { SetProperty(() => ImgName, value); }
        }

        /// <summary>
        /// 是否模糊查询
        /// </summary>
        public bool IsLike
        {
            get { return GetProperty(() => IsLike); }
            set { SetProperty(() => IsLike, value); }
        }
    }
}