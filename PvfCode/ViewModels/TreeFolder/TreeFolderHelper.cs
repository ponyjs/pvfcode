using System.Collections.Generic;

using System.Collections.Specialized;
using System.Linq;

using Utools;

namespace PvfCode.ViewModels.TreeFolder
{
    internal class TreeFolderHelper
    {
        /// <summary>
        /// 给文件资源管理器数据排序 放弃前端排序
        /// </summary>
        /// <param name="trees"></param>
        public static void SortTrees(ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> trees)
        {
            return;
            if (trees != null && trees.Any())
            {
                OrderedDictionary myOrderedDictionary = new OrderedDictionary();
                var sortedDict = from entry in trees orderby entry.Value ascending select entry;
                ObservableConcurrentDictionaryEx<string, PvfTreeFileBase> source2 = new ObservableConcurrentDictionaryEx<string, PvfTreeFileBase>();
                foreach (var item in trees.ToArray().OrderBy(it => it.Key).OrderBy(it => it.Value.IsFile))
                {
                    source2.Add(item);
                }
                SortedDictionary<string, string> sortedCustomerData = new SortedDictionary<string, string>();

                trees.Clear();
                trees.AddRange(source2);
            }
        }
    }
}