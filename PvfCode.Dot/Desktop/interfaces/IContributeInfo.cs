using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Dot.Desktop.interfaces
{
    public interface IContributeInfo
    {
        string NickName { get; set; }

        string QQ { get; set; }

        string Photo { get; set; }

        string Tooltip { get; set; }
    }
}