using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.BatchOperation;
using Utools;

namespace PvfCode.Models.Macro
{
    /// <summary>
    /// 宏数据
    /// </summary>
    public class MacroData
    {
        public MacroData()
        {
        }

        private ObservableConcurrentDictionaryEx<string, MacroData> _Children;

        /// <summary>
        /// 宏子目录
        /// </summary>
        public ObservableConcurrentDictionaryEx<string, MacroData> Children
        {
            get
            {
                if (_Children == null)
                {
                    _Children = new ObservableConcurrentDictionaryEx<string, MacroData>();
                }
                return _Children;
            }
            set { _Children = value; }
        }

        public bool IsFile { get; set; }

        public int Sort { get; set; }

        /// <summary>
        /// 宏数据
        /// </summary>
        public object Data { get; set; }

        public void SetData(object obj)
        {
            this.Data = Utools.ObjectConversion.ToJson(obj);
        }

        public List<T> GetData<T>()
        {
            return Utools.ObjectConversion.JsonToObject<List<T>>(this.Data.ToString());
        }

        public bool HaveChildren()
        {
            return _Children != null && _Children.Any();
        }

        /// <summary>
        /// 是根节点 不可删除
        /// </summary>
        public bool IsRoot { get; set; }

        /// <summary>
        /// 宏类型
        /// </summary>
        public MacroType MacroType { get; set; }

        /// <summary>
        /// 获取批处理宏
        /// </summary>
        /// <returns></returns>
        public List<BatchOperationConfig> GetBatchOperationMacro()
        {
            return GetData<BatchOperationConfig>();
        }
    }
}