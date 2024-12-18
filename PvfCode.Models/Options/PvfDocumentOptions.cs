using DevExpress.Mvvm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options
{
    [JsonObject(MemberSerialization.OptOut)]
    public class PvfDocumentOptions : ViewModelBase
    {
        private int? _IconHeight;

        public int IconHeight
        {
            get
            {
                if (_IconHeight == null)
                {
                    _IconHeight = 28;
                }
                return _IconHeight.Value;
            }
            set
            {
                _IconHeight = value;
                this.RaisePropertyChanged(nameof(IconHeight));
            }
        }

        private int? _IconWidth;

        public int IconWidth
        {
            get
            {
                if (_IconWidth == null)
                {
                    _IconWidth = 28;
                }
                return _IconWidth.Value;
            }
            set
            {
                _IconWidth = value;
                this.RaisePropertyChanged(nameof(IconWidth));
            }
        }

        /// <summary>
        /// 选项卡处 右键菜单 显示 浮动按钮
        /// </summary>
        public bool CaptionNotAllowMenuItemNameIsFloat
        {
            get { return GetProperty(() => CaptionNotAllowMenuItemNameIsFloat); }
            set { SetProperty(() => CaptionNotAllowMenuItemNameIsFloat, value); }
        }

        /// <summary>
        /// 选项卡处 右键菜单 显示 新建水平文档组
        /// </summary>
        public bool CaptionShowNotAllowItemNewHorizontalTabGroup
        {
            get { return GetProperty(() => CaptionShowNotAllowItemNewHorizontalTabGroup); }
            set { SetProperty(() => CaptionShowNotAllowItemNewHorizontalTabGroup, value); }
        }

        /// <summary>
        /// 选项卡处 右键菜单 显示 新建垂直浮动按钮
        /// </summary>
        public bool CaptionNotAllowMenuItemNewVerticalTabGroup
        {
            get { return GetProperty(() => CaptionNotAllowMenuItemNewVerticalTabGroup); }
            set { SetProperty(() => CaptionNotAllowMenuItemNewVerticalTabGroup, value); }
        }
    }
}