using PvfCode.Dot.Desktop.Enums;
using Utools;

namespace PvfCode.Models.Macro
{
    /// <summary>
    /// 宏容器
    /// </summary>
    public class MacroGroup : ModelBase
    {
        /// <summary>
        /// 初始化宏容器
        /// </summary>
        public void Init()
        {
            foreach (var item in Enum.GetValues(typeof(MacroType)))
            {
                var type = (MacroType)Enum.Parse(typeof(MacroType), item.ToString());
                if (!Trees.ContainsKey(type.ToString()))
                {
                    switch (type)
                    {
                        case MacroType.全局搜索:
                            Trees.Add(item.ToString(), new() { IsRoot = true });
                            break;

                        case MacroType.批量处理:
                            Trees.Add(item.ToString(), new() { IsRoot = true });
                            break;
                    }
                }
            }
        }

        private ObservableConcurrentDictionaryEx<string, MacroData> _Trees;

        /// <summary>
        /// 宏 根目录
        /// </summary>
        public ObservableConcurrentDictionaryEx<string, MacroData> Trees
        {
            get
            {
                if (_Trees == null)
                {
                    _Trees = new ObservableConcurrentDictionaryEx<string, MacroData>();
                }

                return _Trees;
            }
            set
            {
                _Trees = value; this.DoNotify(nameof(Trees));
                foreach (var item in Enum.GetValues(typeof(MacroType)))
                {
                    this.DoNotify(item.ToString());
                }
            }
        }

        public void DoNotifyTrees()
        {
            this.DoNotify(nameof(Trees));
            foreach (var item in Enum.GetValues(typeof(MacroType)))
            {
                this.DoNotify(item.ToString());
            }
        }

        public ObservableConcurrentDictionaryEx<string, MacroData> 全局搜索
        {
            get
            {
                return Trees.TryGetValue(MacroType.全局搜索.ToString(), out var val)
                    ? val.Children
                    : null;
            }
        }

        public ObservableConcurrentDictionaryEx<string, MacroData> 批量处理
        {
            get
            {
                return Trees.TryGetValue(MacroType.批量处理.ToString(), out var val)
                ? val.Children
                : null;
            }
        }

        public string CheckTitle(IDictionary<string, MacroData> source, string title)
        {
            string temp = title;
            int num = 0;
            while (source.ContainsKey(temp))
            {
                temp = $"{title}({num})";
                num++;
            }
            return temp;
        }

        public KeyValuePair<string, MacroData> AddNode(string title, MacroData bookMarkData, ObservableConcurrentDictionaryEx<string, MacroData>? source)
        {
            title = this.CheckTitle(source, title);
            source.AddTry(title, bookMarkData);
            //this.UpdateTime = DateTime.Now;
            return source.First(it => it.Key == title);
        }

        public ObservableConcurrentDictionaryEx<string, MacroData> GetMacros(MacroType type)
        {
            return this.Trees[type.ToString()].Children;
        }

        public string Test { get; set; } = "15165";
    }
}