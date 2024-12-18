using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.independent_drop
{
    /// <summary>
    /// [dungeon drop rate balance] 标签内的数据
    /// </summary>
    public class Dungeon_drop_rate_balance
    {
        private readonly List<int> items;

        public Dungeon_drop_rate_balance(List<int> items)
        {
            this.items = items;
        }
        public string ToText()
        {
            return string.Join("\t", items);
        }
    }
}