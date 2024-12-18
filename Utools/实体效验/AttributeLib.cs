using System.ComponentModel.DataAnnotations;

namespace Utools
{
    /// <summary>
    /// 是否为电子邮箱
    /// </summary>
    public class IsEmialAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            //if (value == null || !value.ToString().MatchEmail().isMatch)
            //{
            //    ErrorMessage = "请输入正确的电子邮箱";
            //    return false;
            //}
            return true;
        }
    }

    /// <summary>
    /// 是否为手机号码 特性验证
    /// </summary>
    public class IsPhoneAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            //if (value == null || !value.ToString().MatchPhoneNumber())
            //{
            //    ErrorMessage = "请输入正确的手机号码";
            //    return false;
            //}
            return true;
        }
    }

    /// <summary>
    /// 是否为中国大陆身份证号码 特性验证
    /// </summary>
    public class IsIdCardAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            //if (value == null || !value.ToString().MatchIdentifyCard())
            //{
            //    ErrorMessage = "请输入正确的中国大陆身份证号码";
            //    return false;
            //}
            return true;
        }
    }

    /// <summary>
    /// 是否为QQ 特性验证
    /// </summary>
    public class IsQQAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null)
            {
                ErrorMessage = "请输入正确的QQ号码";
                return false;
            }
            var length = value.ToString().Length;
            if (!(length >= 5 && length < 15))
            {
                ErrorMessage = "请输入正确的QQ号码";
                return false;
            }
            return true;
        }
    }
}