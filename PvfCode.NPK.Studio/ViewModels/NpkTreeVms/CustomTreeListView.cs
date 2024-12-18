using DevExpress.Xpf.Grid.Native;
using DevExpress.Xpf.Grid.TreeList;
using DevExpress.Xpf.Grid;
using System;

using System.Windows.Input;

namespace PvfCode.NPK.Studio.ViewModels.NpkTreeVms
{
    /// <summary>
    /// 自定义树列表 视图
    /// </summary>
    public class CustomTreeListView : TreeListView
    {
        //OnCustomTreeListView

        protected override SelectionStrategyBase CreateSelectionStrategy()
        {
            return new CustomTreeListSelectionStrategyRow(this);
        }

        internal void SetEditorSetInactiveAfterClick(bool value)
        {
            EditorSetInactiveAfterClick = value;
        }
    }

    /// <summary>
    /// 文件资源管理器 自定义选择策略
    /// </summary>
    public class CustomTreeListSelectionStrategyRow : TreeListSelectionStrategyRow
    {
        public CustomTreeListSelectionStrategyRow(CustomTreeListView view) : base(view)
        {
        }

        private CustomTreeListView View
        { get { return view as CustomTreeListView; } }

        private Action postponedSelectionActionEx;

        public override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            var hitInfo = this.View.CalcHitInfo(e.GetPosition(this.View));
            if (!IsShiftPressed && IsControlPressed && Mouse.RightButton != MouseButtonState.Pressed)
            {
                SetSelectionAnchorRowHandle(hitInfo.RowHandle);
                View.SetEditorSetInactiveAfterClick(true);
                if (IsRowSelected(hitInfo.RowHandle) && !IsControlPressed && !IsShiftPressed)
                {
                    postponedSelectionActionEx = () => InvertRowSelection(hitInfo.RowHandle);
                }
                else InvertRowSelection(hitInfo.RowHandle);
                return;
            }
        }

        protected override void OnAfterMouseLeftButtonDownCore(IDataViewHitInfo hitInfo)
        {
            if (!IsShiftPressed && IsControlPressed && Mouse.RightButton != MouseButtonState.Pressed)
            {
                View.SetEditorSetInactiveAfterClick(true);
                return;
            }
            base.OnAfterMouseLeftButtonDownCore(hitInfo);
        }
    }
}