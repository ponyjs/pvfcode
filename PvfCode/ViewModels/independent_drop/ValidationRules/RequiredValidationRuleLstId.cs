using PvfCode.Models.Pvf;
using PvfCode.ViewModels.independent_drop.DropList;

using System.Collections.Generic;
using System.Globalization;

using System.Windows.Controls;

namespace PvfCode.ViewModels.independent_drop.ValidationRules
{
    /// <summary>
    /// 验证lstId
    /// </summary>
    public class RequiredValidationRule : ValidationRule
    {
        public static Dictionary<int, KeyValuePair<List<ListItem>, LstItem>> DIC;

        public static string GetErrorMessage(string fieldName, object fieldValue, object nullValue = null)
        {
            string errorMessage = string.Empty;
            if (nullValue != null && nullValue.Equals(fieldValue))
                errorMessage = string.Format("You cannot leave the {0} field empty.", fieldName);
            if (fieldValue == null || string.IsNullOrEmpty(fieldValue.ToString()))
                errorMessage = string.Format("You cannot leave the {0} field empty.", fieldName);
            return errorMessage;
        }

        public string FieldName { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string error = "";
            if (value == null)
            {
                error = AppSetting.Instance.GetIlogger().GetStr("mess_LstIdCannotBeEmpty");
            }
            else
            {
                if (!int.TryParse(value.ToString(), out int val))
                {
                    error = AppSetting.Instance.GetIlogger().GetStr("mess_LstIdMustBeInt");
                }
                else
                {
                    if (!DIC.ContainsKey(val))
                    {
                        error = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_LstIdNotExistPleaseCheck"), val);
                    }
                }
            }

            if (!string.IsNullOrEmpty(error))
                return new ValidationResult(false, error);
            return ValidationResult.ValidResult;
        }
    }
}