using FluentValidation;
using PvfCode.Dot.Desktop;
using System.Text.RegularExpressions;

namespace PvfCodeApi.Services.FluentValidations
{
    public class EditUserInfoResValidator : AbstractValidator<EditUserInfoRes>
    {
        public EditUserInfoResValidator()
        {
            RuleFor(it => it.NickName).NotNull().NotEmpty().WithMessage("请输入昵称！").MaximumLength(20).WithMessage("昵称长度不能超过20！");
            RuleFor(it => it.Phone).Must(IsMobile).WithMessage("手机号格式不正确");
        }

        private bool IsMobile(long arg)
        {

            if (arg.ToString().Length != 11) { return false; }
            return Regex.IsMatch(arg.ToString(), "/^([+]?0?\\d{2,3}-?|\\([+]?0?\\d{2,3}\\)|\\([+]?0?\\d{2,3}\\))?\\d+$|^([+]?0?\\d{2,3}-?|\\([+]?0?\\d{2,3}\\)|\\([+]?0?\\d{2,3}\\))?[1-9]\\d{4,10}(-\\d{1,10})?");
            return Regex.IsMatch(arg.ToString(), @"^[1][3-8]\d{9}$");
        }
    }
}