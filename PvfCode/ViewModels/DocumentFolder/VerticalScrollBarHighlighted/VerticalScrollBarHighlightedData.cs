using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.DocumentFolder.VerticalScrollBarHighlighted
{
    /// <summary>
    /// 垂直滚动条高亮数据
    /// </summary>
    public class VerticalScrollBarHighlightedData : ModelBase
    {
        public VerticalScrollBarHighlightedData(double position, int height, VerticalScrollBarHighlightedType type)
        {
            Position = position;
            Height = height;
            Type = type;
        }

        private double _Position;

        /// 滚动条位置
        /// </summary>
        public double Position
        {
            get { return _Position; }
            set { _Position = value; this.DoNotify(nameof(Position)); }
        }

        /// <summary>
        /// 高度
        /// </summary>
        public int Height { get; set; }

        public VerticalScrollBarHighlightedType Type { get; set; }
    }
}