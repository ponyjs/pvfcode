using DevExpress.Xpf.Grid;
using System;
using System.Collections;

namespace PvfCode.ViewModels.TreeFolder
{
    /// <summary>
    /// PVF文件管理器 子节点选择器
    /// </summary>
    public class PVfTreeChildrenSelector : IChildNodesSelector
    {
        private Func<object, IEnumerable> Selector;

        public PVfTreeChildrenSelector(Func<object, IEnumerable> selector)
        {
            Selector = selector;
        }

        //public async Task<IEnumerable> SelectChildren(object item)
        //{
        //    return await Selector.Invoke(item);
        //}

        IEnumerable IChildNodesSelector.SelectChildren(object item)
        {
            return Selector.Invoke(item);
        }
    }
}