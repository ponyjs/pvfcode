using DevExpress.Mvvm;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace PvfCode.LoggerBase
{
    public class NotificationViewModel : NotificationViewModelBase
    {
        public NotificationViewModel(string title, string message, ImageSource icon, string? buttonTitle = null, Action? methods = null)
        {
            this.Title = title;
            this.Message = message;
            this.Icon = icon;
            if (methods != null)
            {
                MethodsCommand = new DelegateCommand(methods);

                if (buttonTitle != null)
                {
                    this.ButtonTitle = buttonTitle;
                    ButtonVisibility = Visibility.Visible;
                }
            }
        }
    }

    public class NotificationViewModel<T> : NotificationViewModelBase
    {
        public ICommand<T> Command2 { get; set; }

        public NotificationViewModel(string title, string message, ImageSource icon, string? buttonTitle = null, ICommand<T>? command = null)
        {
            this.Title = title;
            this.Message = message;
            this.Icon = icon;
            if (command != null)
            {
                this.Command2 = command;
                if (buttonTitle != null)
                {
                    this.ButtonTitle = buttonTitle;
                    ButtonVisibility2 = Visibility.Visible;
                }
            }
        }
    }

    public class NotificationViewModelBase : ModelBase
    {
        public NotificationViewModelBase()
        {
            ButtonVisibility = Visibility.Collapsed;
            ButtonVisibility2 = Visibility.Collapsed;
        }

        private string _ButtonTitle;

        /// <summary>
        /// Button1 按钮名称
        /// </summary>
        public string ButtonTitle
        {
            get { return _ButtonTitle; }
            set { _ButtonTitle = value; this.DoNotify(nameof(ButtonTitle)); }
        }

        public Visibility ButtonVisibility { get; set; }
        public Visibility ButtonVisibility2 { get; set; }
        private string _Title;

        public string Title
        {
            get { return _Title; }
            set
            {
                _Title = value;
            }
        }

        private string _Message;

        public string Message
        {
            get { return _Message; }
            set { _Message = value; }
        }

        private ImageSource _Icon;

        public ImageSource Icon
        {
            get
            {
                return _Icon;
            }
            set { _Icon = value; }
        }

        public ICommand MethodsCommand { get; set; }
    }
}