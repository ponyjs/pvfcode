using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Dto
{
    public class LstFileInfo : ItemInfoDto
    {
        public string PathHeader { get; set; }

        public string ItemPath { get; set; }

        public string FullPath { get; set; }
    }
}