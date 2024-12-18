using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Dot.Desktop;
using System;
using System.Windows;

namespace PvfCode.ViewModels.Login
{
    public class LoginViewModel : ViewModelBase
    {
        public Action Close { get; set; }

        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }

        /// <summary>
        /// 登录表单类型 登录？注册？找回密码
        /// </summary>
        public LoginViewType ViewType
        {
            get { return GetProperty(() => ViewType); }
            set { SetProperty(() => ViewType, value, ViewTypeChanged); }
        }

        private Window Win { get; set; }

        public void Loaded(Window win)
        {
            this.Win = win;
        }

        private void ViewTypeChanged()
        {
            this.RaisePropertyChanged(nameof(Title));
            this.RaisePropertyChanged(nameof(PasswordCaption));
            this.RaisePropertyChanged(nameof(NickNameEditBoxVisibility));
        }

        public string Title
        {
            get
            {
                switch (ViewType)
                {
                    case LoginViewType.Login:
                        return AppSetting.Instance.GetIlogger()?.GetStr("LoginWindowTitle");

                    case LoginViewType.Register:
                        return AppSetting.Instance.GetIlogger()?.GetStr("RegisterWindowTitle");

                    case LoginViewType.ForgetPassword:
                        return AppSetting.Instance.GetIlogger()?.GetStr("FindPasswordWindowTitle");
                }
                return AppSetting.Instance.GetIlogger()?.GetStr("LoginWindowTitle");
            }
        }

        public bool NickNameEditBoxVisibility
        {
            get
            {
                return ViewType == LoginViewType.Register ? true : false;
            }
        }

        public LoginAccountRes LoginModel
        {
            get { return GetProperty(() => LoginModel); }
            set { SetProperty(() => LoginModel, value); }
        }

        public RegIsteredAccountRes RegIsteredModel { get; set; }

        public string PasswordCaption
        {
            get
            {
                return this.ViewType == LoginViewType.ForgetPassword ? AppSetting.Instance.GetIlogger()?.GetStr("NewPasswordCaption") : AppSetting.Instance.GetIlogger()?.GetStr("PasswordCaption");
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public LoginViewModel()
        {
            if (AppSetting.Instance.LoginUser != null)
            {
                this.LoginModel = AppSetting.Instance.LoginUser;
            }
            else
            {
                LoginModel = new LoginAccountRes();
            }

            RegIsteredModel = new RegIsteredAccountRes();
        }

        [Command]
        public void OnChangedViewType(LoginViewType type)
        {
            this.ViewType = type;
        }

        [Command]
        public void OnLogin()
        {
            IsLoading = true;
            string title = "";
            switch (this.ViewType)
            {
                case LoginViewType.Login:
                    title = AppSetting.Instance.GetIlogger().GetStr("LoginWindow_LoginLoading");
                    break;

                case LoginViewType.Register:
                    title = AppSetting.Instance.GetIlogger().GetStr("LoginWindow_RegisterLoading");

                    break;

                case LoginViewType.ForgetPassword:
                    title = AppSetting.Instance.GetIlogger().GetStr("LoginWindow_FindPasswordLoading");

                    break;

                default:
                    break;
            }
            var win = AppCore.CreateLoading(title, this.Win);
            win.Show();
            try
            {
                switch (ViewType)
                {
                    case LoginViewType.Login:
                        Login();
                        break;

                    case LoginViewType.Register:
                        Register();
                        break;

                    case LoginViewType.ForgetPassword:
                        ForgetPassword();
                        break;
                }
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(ex.Message);
                AppCore.Logger.Error(ex.Message);
            }

            win.Close();

            IsLoading = false;
        }

        private async void Login()
        {
            var re = await ServiceCloud.Instance.Login(this.LoginModel);
            if (re.IsError)
            {
                AppCore.Logger.ShowMsg(re.Msg, true);
            }
            else
            {
                AppSetting.Instance.LoginUser = this.LoginModel;
                await AppSetting.Instance.SaveSetting();
                if (Close != null)
                {
                    this.Close();
                }
            }
        }

        private async void Register()
        {
            var re = await ServiceCloud.Instance.Registered(this.RegIsteredModel);
            if (re.IsError)
            {
                AppCore.Logger.ShowMsg(re.Msg, true);
            }
            else
            {
                AppCore.Logger.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("LoginWindow_RegisterSuccess"));
                this.ViewType = LoginViewType.Login;
                this.LoginModel.UserName = this.RegIsteredModel.UserName;
                this.LoginModel.Password = this.RegIsteredModel.Password;
            }
        }

        private async void ForgetPassword()
        {
            RegIsteredModel.NickName = "Forget";
            var re = await ServiceCloud.Instance.ForgetPassword(this.RegIsteredModel);
            if (re.IsError)
            {
                AppCore.Logger.ShowMsg(re.Msg, true);
            }
            else
            {
                AppCore.Logger.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("LoginWindow_FindPasswordSuccess"));
                this.ViewType = LoginViewType.Login;
            }
        }

        //退出登录
        [Command]
        public async void Logout()
        {
            var re = await ServiceCloud.Instance.Logout();
        }
    }
}