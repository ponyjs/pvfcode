using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Services.DrivePan.FlowUs
{
    public class SurlDownInfo
    {
        public int code { get; set; }

        public Data data { get; set; }

        public class Data
        {
            public string url { get; set; }
            public int ttl { get; set; }
        }
    }
}
