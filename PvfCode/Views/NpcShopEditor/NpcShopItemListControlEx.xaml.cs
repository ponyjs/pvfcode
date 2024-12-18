using DevExpress.Xpf.Grid;
using System.Windows;

namespace PvfCode.Views.NpcShopEditor
{
    /// <summary>
    /// NpcShopItemListControlEx.xaml 的交互逻辑
    /// </summary>
    public partial class NpcShopItemListControlEx : GridControl
    {
        public NpcShopItemListControlEx()
        {
            InitializeComponent();
        }

        public NpcShopItemListControlType Type
        {
            get { return (NpcShopItemListControlType)GetValue(TypeProperty); }
            set { SetValue(TypeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Type.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TypeProperty =
            DependencyProperty.Register("Type", typeof(NpcShopItemListControlType), typeof(NpcShopItemListControlEx), new PropertyMetadata(null));

        public ShowSearchPanelMode ShowSearchPanelMode
        {
            get { return (ShowSearchPanelMode)GetValue(ShowSearchPanelModeProperty); }
            set { SetValue(ShowSearchPanelModeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ShowSearchPanelMode.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ShowSearchPanelModeProperty =
            DependencyProperty.Register("ShowSearchPanelMode", typeof(ShowSearchPanelMode), typeof(NpcShopItemListControlEx), new PropertyMetadata(ShowSearchPanelMode.Always));

        //拖放完成后不删除源数据
    }

    public enum NpcShopItemListControlType
    {
        Equ,
        Stk,
        Shop
    }
}