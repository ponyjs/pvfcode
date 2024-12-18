using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.Dot.Desktop.interfaces
{
    public interface IBookMarkGroup
    {
        int Id { get; set; }

        //[JsonProperty(ItemTypeNameHandling = TypeNameHandling.Auto)]
        ObservableConcurrentDictionaryEx<string, BookMarkDto> Trees { get; set; }

        /// <summary>
        /// 是否共享
        /// </summary>
        bool IsShare { get; set; }

        DateTime UpdateTime { get; set; }

        DateTime Create { get; set; }
        string Title { get; set; }

        /// <summary>
        /// 简要说明
        /// </summary>
        string Instructions { get; set; }

        /// <summary>
        /// 详细说明
        /// </summary>
        string DetailedInstructions { get; set; }

        /// <summary>
        /// 售价
        /// </summary>
        decimal Money { get; set; }

        int DownLoadNumber { get; set; }

        string CheckTitle(IDictionary<string, BookMarkDto> source, string title);

        KeyValuePair<string, BookMarkDto> AddNode(string title, BookMarkDto bookMarkData, IDictionary<string, BookMarkDto>? source);
    }
}