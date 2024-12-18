using SqlSugar;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// PC客户端错误日志
    /// </summary>
    [SugarTable("desktop_error_message")]
    public class DesktopErrorMessage : BaseId
    {
        public int UserId { get; set; }

        [SugarColumn(ColumnDataType = "text")]
        public string Message { get; set; }

        [SugarColumn(IsNullable = true)]
        public string? Version { get; set; }

        public DateTime Create { get; set; }
    }
}