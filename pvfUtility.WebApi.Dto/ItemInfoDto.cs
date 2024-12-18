namespace pvfUtility.WebApi.Dto
{
    /// <summary>
    /// 获取物品信息返回结果
    /// </summary>
    public class ItemInfoDto
    {
        /// <summary>
        /// 物品名称
        /// </summary>
        public string? ItemName { get; set; }

        /// <summary>
        /// 物品代码
        /// </summary>
        public int? ItemCode { get; set; }
    }
}