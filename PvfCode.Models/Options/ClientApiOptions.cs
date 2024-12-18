using Newtonsoft.Json;

namespace PvfCode
{
    /// <summary>
    /// 客户端API选项
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class ClientApiOptions : ModelBase
    {
        private int? _Port;

        /// <summary>
        /// API端口
        /// </summary>
        [JsonIgnore]
        public int Port
        {
            get
            {
                if (_Port == null)
                {
                    _Port = 27000;
                }
                return _Port.Value;
            }
            set
            {
                _Port = value; this.DoNotify(nameof(Port));
            }
        }

        private bool _StartLoading;

        /// <summary>
        /// HTTP服务启动中
        /// </summary>
        [JsonIgnore]
        public bool StartLoading
        {
            get { return _StartLoading; }
            set { _StartLoading = value; this.DoNotify(nameof(StartLoading)); }
        }

        private bool _UseCompatibleDecompiler;

        /// <summary>
        /// WebApi是否使用兼容性反编译器
        /// </summary>
        public bool UseCompatibleDecompiler
        {
            get { return _UseCompatibleDecompiler; }
            set { _UseCompatibleDecompiler = value; this.DoNotify(nameof(UseCompatibleDecompiler)); }
        }
    }
}