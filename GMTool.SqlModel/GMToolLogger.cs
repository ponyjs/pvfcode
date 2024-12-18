using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.SqlModel
{
    public interface GMToolLogger
    {
        void Debug(string msg);

        void Debug(object obj);

        void Warning(string msg);

        void Success(string msg);

        void Error(string msg);
    }
}