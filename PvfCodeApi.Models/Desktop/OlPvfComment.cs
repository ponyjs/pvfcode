using SqlSugar;

namespace PvfCodeApi.Models.Desktop
{
    [SugarTable("pvfedit.tab_translate")]
    public class OlPvfComment
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public string EN { get; set; }

        [SugarColumn(ColumnDataType = "text(0)")]
        public string CH { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime DataTime { get; set; }

        [SugarColumn(IsNullable = true)]
        public string User { get; set; }

        [SugarColumn(IsNullable = true)]
        public string By { get; set; }

        [SugarColumn(IsNullable = true)]
        public string FullPath { get; set; }

        [SugarColumn(IsNullable = true)]
        public string Extension { get; set; }

        public bool IsShare { get; set; }

        public bool ToBeReviewed { get; set; }
    }
}