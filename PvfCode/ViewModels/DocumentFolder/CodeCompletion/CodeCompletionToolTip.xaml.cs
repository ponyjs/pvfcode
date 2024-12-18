using System.Windows.Controls.Primitives;

namespace PvfCode.ViewModels.DocumentFolder.CodeCompletion
{
    /// <summary>
    /// CodeCompletionToolTip.xaml 的交互逻辑
    /// </summary>
    public partial class CodeCompletionToolTip : PopupEx
    {
        public CodeCompletionToolTip()
        {
            InitializeComponent();
        }
    }

    public class PopupEx : Popup
    {
        //public static DependencyProperty TopmostProperty = Window.TopmostProperty.AddOwner(typeof(PopupEx), new FrameworkPropertyMetadata(false, OnTopmostChanged));

        //public bool Topmost
        //{
        //    get { return (bool)GetValue(TopmostProperty); }
        //    set { SetValue(TopmostProperty, value); }
        //}

        //private static void OnTopmostChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        //{
        //    (obj as PopupEx).UpdateWindow();
        //}

        //protected override void OnOpened(EventArgs e)
        //{
        //    UpdateWindow();
        //}

        //private void UpdateWindow()
        //{
        //    IntPtr hwnd = ((HwndSource)PresentationSource.FromVisual(this)).Handle;
        //    //var hwnd = ((HwndSource)PresentationSource.FromVisual(this)).Handle;
        //    RECT rect;
        //    if (GetWindowRect(hwnd, out rect))
        //    {
        //        SetWindowPos(hwnd, Topmost ? -1 : -2, rect.Left, rect.Top, (int)this.Width, (int)this.Height, 0);
        //    }
        //}

        //#region imports definitions

        //[StructLayout(LayoutKind.Sequential)]
        //public struct RECT
        //{
        //    public int Left;
        //    public int Top;
        //    public int Right;
        //    public int Bottom;
        //}

        //[DllImport("user32.dll")]
        //[return: MarshalAs(UnmanagedType.Bool)]
        //private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        //[DllImport("user32", EntryPoint = "SetWindowPos")]
        //private static extern int SetWindowPos(IntPtr hWnd, int hwndInsertAfter, int x, int y, int cx, int cy, int wFlags);

        //#endregion imports definitions
    }
}