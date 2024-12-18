using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Services.DrivePan.FlowUs
{
    internal class SurlData
    {
        public int Code { get; set; }
        public Data1 data { get; set; }

        public class Data1
        {
            public Dictionary<string, Block> blocks { get; set; }

            public class Block
            {
                public string title { get; set; }

                public Data2 data { get; set; }

                public class Data2
                {
                    public long size { get; set; }
                    public string extName { get; set; }
                    public string ossName { get; set; }
                }
            }
        }
    }
}