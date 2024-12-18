using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pvfUtility.WebApi.Dto
{
    /// <summary>
    /// 物品代码转换物品信息返回结果
    /// </summary>
    public class ItemCodeToFileInfoDto
    {
        public string FilePath { get; set; }

        public string ItemName { get; set; }

        /// <summary>
        /// 原始lst路径字符串
        /// </summary>
        public string Path { get; set; }
    }

    /// <summary>
    /// 批量物品代码转换物品信息返回结果
    /// </summary>
    public class ItemCodesToFileInfosDto
    {
        /// <summary>
        /// 返回 一个字典集合 Kye=物品代码,value=文件信息(文件名和物品名称)
        /// </summary>
        public Dictionary<int, ItemCodeToFileInfoDto> Infos { get; set; }
    }
}