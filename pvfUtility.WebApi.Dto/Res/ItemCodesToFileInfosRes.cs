using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Dto.Res
{
    /// <summary>
    /// 使用代码批量获取物品信息 Post参数
    /// </summary>
    public class ItemCodesToFileInfosRes
    {
        public List<string> lstNames { get; set; }

        public List<int> ItemCodes { get; set; }
    }
}