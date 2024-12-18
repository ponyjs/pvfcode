using FluentValidation;
using PvfCode.Dot.Desktop;

namespace PvfCodeApi.Services.FluentValidations
{
    public class LoginAccountResValidator : AbstractValidator<LoginAccountRes>
    {
        public LoginAccountResValidator()
        {
            RuleFor(it => it.UserName).NotNull().NotEmpty().WithMessage("请输入账号！");
            RuleFor(it => it.Password).NotNull().NotEmpty().WithMessage("请输入密码！");
        }
    }
}
