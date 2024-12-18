using System.Windows.Input;

namespace PvfCode
{
    /// <summary>
    /// PvfCode 快捷键 静态值
    /// </summary>
    public class KeyGestureStaticValue
    {
        private static KeyGestureStaticValue _Instance;

        public static KeyGestureStaticValue Instance
        {
            get
            {
                if (_Instance == null) _Instance = new KeyGestureStaticValue();
                return _Instance;
            }
        }

        public KeyGesture AltAndLeft
        {
            get
            {
                return new KeyGesture(Key.Left, ModifierKeys.Alt, AppSetting.Instance.GetIlogger()?.GetStr("mess_AltLeftArrow"));
            }
        }

        public KeyGesture AltAndRight
        {
            get
            {
                return new KeyGesture(Key.Right, ModifierKeys.Alt, AppSetting.Instance.GetIlogger()?.GetStr("mess_AltRightArrow"));
            }
        }

        public KeyGesture AltAndUp
        {
            get
            {
                return new KeyGesture(Key.Up, ModifierKeys.Alt, "Alt+↑");
            }
        }

        public KeyGesture AltAndDown
        {
            get
            {
                return new KeyGesture(Key.Down, ModifierKeys.Alt, "Alt+↓");
            }
        }

        public KeyGesture CtrlAndBackslash
        {
            get
            {
                return new KeyGesture(Key.OemQuestion, ModifierKeys.Control, "Ctrl+/");
            }
        }

        public KeyGesture CtrlAndDown
        {
            get
            {
                return new KeyGesture(Key.Down, ModifierKeys.Control, "Ctrl+↓");
            }
        }

        public KeyGesture CtrlAndUp
        {
            get
            {
                return new KeyGesture(Key.Up, ModifierKeys.Control, "Ctrl+↑");
            }
        }
        public KeyGesture CtrlAndEnter
        {
            get
            {
                return new KeyGesture(Key.Enter, ModifierKeys.Control, "Ctrl+回车");
            }
        }
    }
}