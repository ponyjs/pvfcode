using SqlSugar;

namespace PvfCodeApi.Models
{
    /// <summary>
    /// 头像库
    /// </summary>
    public class Avatar : BaseId
    {
        public int UserId { get; set; }
        [SugarColumn(IsNullable =true)]
        public byte[] AvatarBytes { get; set; }
    }
}