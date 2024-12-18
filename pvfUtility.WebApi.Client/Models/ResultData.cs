using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Client.Models
{
    public class ResultData
    {
        public bool IsError
        {
            get; set;
        }

        public string Msg { get; set; }
    }

    public class ResultData<T> : ResultData
    {
        public T Data { get; set; }
    }

    public class ResultData<T, T2> : ResultData
    {
        public T Data { get; set; }
        public T2 Data2 { get; set; }
    }

    public class ResultData<T, T2, T3> : ResultData
    {
        public T Data { get; set; }
        public T2 Data2 { get; set; }
        public T3 Data3 { get; set; }
    }
}