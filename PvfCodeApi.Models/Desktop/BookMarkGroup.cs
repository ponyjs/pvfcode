using PvfCode.Dot.Desktop.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
using PvfCode.Dot.Desktop;
using Utools;

namespace PvfCodeApi.Models.Desktop
{
    /// <summary>
    /// 书签容器
    /// </summary>
    [SugarTable("book_mark_group", "用户书签")]
    public class BookMarkGroup : IBookMarkGroup
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        public int UserId { get; set; }

        [SugarColumn(IsJson = true, ColumnDataType = "LongText")]
        public ObservableConcurrentDictionaryEx<string, BookMarkDto> Trees { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool IsShare { get; set; }

        public string Title { get; set; }
        public string Instructions { get; set; }

        [SugarColumn(ColumnDataType = "varchar(500)")]
        public string DetailedInstructions { get; set; }

        public decimal Money { get; set; }

        public DateTime UpdateTime { get; set; }

        public DateTime Create { get; set; }
        public int DownLoadNumber { get; set; }

        public KeyValuePair<string, BookMarkDto> AddNode(string title, BookMarkDto bookMarkData, IDictionary<string, BookMarkDto>? source)
        {
            throw new NotImplementedException();
        }

        public string CheckTitle(IDictionary<string, BookMarkDto> source, string title)
        {
            throw new NotImplementedException();
        }
    }
}