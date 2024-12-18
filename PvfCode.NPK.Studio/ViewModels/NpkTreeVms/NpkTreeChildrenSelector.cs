using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Studio.ViewModels.NpkTreeVms
{
    public class NpkTreeChildrenSelector : IChildNodesSelector
    {
        private Func<object, IEnumerable> Selector;

        public NpkTreeChildrenSelector(Func<object, IEnumerable> selector)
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