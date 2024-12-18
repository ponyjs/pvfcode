using FluentValidation;
using PvfCode.Dot.Desktop;
using System.Text.RegularExpressions;

namespace PvfCodeApi.Services.FluentValidations
{
    public class RegIsteredAccountValidator : AbstractValidator<RegIsteredAccountRes>
    {
        public RegIsteredAccountValidator()
        {
            RuleFor(it => it.UserName).NotEmpty().WithMessage("请输入账号！");
            RuleFor(it => it.Password).NotEmpty().WithMessage("请输入密码！");
            RuleFor(it => it.NickName).NotEmpty().WithMessage("请输入昵称！").MaximumLength(10).WithMessage("昵称长度不能超过10！");

            RuleFor(it => it.Password2).NotEmpty().WithMessage("请输入确认密码！").Must(ComparePassword).WithMessage("确认密码必须跟密码一样");
            RuleFor(it => it.Phone).Must(IsMobile).WithMessage("手机号格式不正确");
        }

        private bool EncryptionPassword(string password)
        {
            //正则
            var regex = new Regex(@"
                            (?=.*[0-9])
                            (?=.*[a-zA-Z])
                            (?=([\x21-\x7e]+)[^a-zA-Z0-9])
                            .{6,16}", RegexOptions.Multiline | RegexOptions.IgnorePatternWhitespace);
            return regex.IsMatch(password);
        }

        /// 比较两次密码是否一样
        /// 这里传的是：ConfirmPassword
        private bool ComparePassword(RegIsteredAccountRes model, string confirmpwd)
        {
            return string.Equals(model.Password, confirmpwd, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsMobile(long arg)
        {
            //验证国际号码
            return Regex.IsMatch(arg.ToString(), "/^([+]?0?\\d{2,3}-?|\\([+]?0?\\d{2,3}\\)|\\([+]?0?\\d{2,3}\\))?\\d+$|^([+]?0?\\d{2,3}-?|\\([+]?0?\\d{2,3}\\)|\\([+]?0?\\d{2,3}\\))?[1-9]\\d{4,10}(-\\d{1,10})?");
            if (arg.ToString().Length != 11) { return false; }
            return Regex.IsMatch(arg.ToString(), @"^(13[0-9]|14[01456879]|15[0-35-9]|16[2567]|17[0-8]|18[0-9]|19[0-35-9])\d{8}$");
        }
    }
}