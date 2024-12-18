using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCodeApi.Models
{
    public class JWTUser
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public long Phone { get; set; }
        public int Uid { get; set; }
        public string NickName { get; set; }
        public int InfoId { get; set; }

        public string Token { get; set; }
    }
}