using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfUtility.Extension.Base.Models
{
    public class ResultDataExtension
    {
        public bool IsError
        {
            get
            {
                return !string.IsNullOrEmpty(Msg);
            }
        }

        public string Msg { get; set; }
        public int ErrorId { get; set; }
        public int Status { get; set; }
    }

    public class ResultDataExtension<T> : ResultDataExtension
    {
        public T Data { get; set; }
    }

    public class ResultDataExtension<T, T2> : ResultDataExtension
    {
        public T Data { get; set; }
        public T2 Data2 { get; set; }
    }

    public class ResultDataExtension<T, T2, T3> : ResultDataExtension
    {
        public T Data { get; set; }
        public T2 Data2 { get; set; }
        public T3 Data3 { get; set; }
    }
}