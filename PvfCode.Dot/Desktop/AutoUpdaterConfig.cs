using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop
{
    public class AutoUpdaterConfig
    {
        public string DownloadUrl { get; set; }
        public string Version { get; set; }
        public string Changelog { get; set; }

        public Mandatory Mandatory { get; set; }
    }

    public class Mandatory
    {
        public bool value { get; set; }
        public int mode { get; set; }
        public string minVersion { get; set; }
    }
}