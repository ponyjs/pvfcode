using DevExpress.Xpf.Bars;
using System.Collections.Generic;
using System.Windows.Input;

namespace PvfCode.ViewModels.Bars
{
    public class BarCommandViewModel : ViewModel
    {
        public BarCommandViewModel()
        { }

        public BarCommandViewModel(string displayName, List<BarCommandViewModel> subCommands) : this(displayName, null, subCommands)
        {
        }

        public BarCommandViewModel(string displayName, ICommand? command = null) : this(displayName, command, null)
        {
        }

        private BarCommandViewModel(string displayName, ICommand? command = null, List<BarCommandViewModel>? subCommands = null)
        {
            IsEnabled = true;

            DisplayName = displayName;
            Command = command;
            Commands = subCommands;
        }

        public ICommand Command { get; private set; }
        public List<BarCommandViewModel> Commands { get; set; }
        public BarItemDisplayMode DisplayMode { get; set; }

        private bool _IsEnabled;

        public bool IsEnabled
        {
            get { return _IsEnabled; }
            set { _IsEnabled = value; this.DoNotify(nameof(IsEnabled)); }
        }

        /// <summary>
        /// 菜单类型
        /// </summary>
        public BarType BarItemType { get; set; }

        public KeyGesture KeyGesture { get; set; }
    }

    public enum BarType
    {
        Default,
        ComboBox,

        /// <summary>
        /// 分割线
        /// </summary>
        Separator,

        SubItem,
        CheckBox,

        /// <summary>
        /// 查看栏位
        /// </summary>
        Look
    }
}