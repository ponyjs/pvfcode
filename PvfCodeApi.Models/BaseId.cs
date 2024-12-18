using SqlSugar;

namespace PvfCodeApi.Models
{
    public class BaseId
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }
    }
}