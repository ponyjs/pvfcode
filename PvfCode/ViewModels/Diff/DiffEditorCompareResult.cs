using Newtonsoft.Json;
using System.Collections.Generic;

namespace ViewModels.Diff
{
    /// <summary>
    /// 差异比较器 比较结果
    /// </summary>
    public class DiffEditorCompareResult
    {
        [JsonProperty("originalStartLineNumber")]
        public int OriginalStartLineNumber { get; set; }

        [JsonProperty("originalEndLineNumber")]
        public int OriginalEndLineNumber { get; set; }

        [JsonProperty("modifiedStartLineNumber")]
        public int ModifiedStartLineNumber { get; set; }

        [JsonProperty("modifiedEndLineNumber")]
        public int ModifiedEndLineNumber { get; set; }

        [JsonProperty("charChanges")]
        public IList<CharChanx> CharChanges { get; set; }
        public class CharChanx
        {

            [JsonProperty("modifiedEndColumn")]
            public int ModifiedEndColumn { get; set; }

            [JsonProperty("modifiedEndLineNumber")]
            public int ModifiedEndLineNumber { get; set; }

            [JsonProperty("modifiedStartColumn")]
            public int ModifiedStartColumn { get; set; }

            [JsonProperty("modifiedStartLineNumber")]
            public int ModifiedStartLineNumber { get; set; }

            [JsonProperty("originalEndColumn")]
            public int OriginalEndColumn { get; set; }

            [JsonProperty("originalEndLineNumber")]
            public int OriginalEndLineNumber { get; set; }

            [JsonProperty("originalStartColumn")]
            public int OriginalStartColumn { get; set; }

            [JsonProperty("originalStartLineNumber")]
            public int OriginalStartLineNumber { get; set; }
        }

    }
}
