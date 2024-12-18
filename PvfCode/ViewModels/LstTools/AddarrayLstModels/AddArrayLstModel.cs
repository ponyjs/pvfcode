using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.LstTools.AddarrayLstModels
{
    public class AddArrayLstModel : ViewModelBase
    {
        public AddArrayLstModel()
        {
            CodeRepeatManageType = CodeRepeatManageType.跳过;
            PathRepeatManageType = PathRepeatManageType.跳过;
            PathNotAnyManageType = PathRepeatManageType.跳过;
            ArrarLstString = AppSetting.Instance.GetIlogger().GetStr("AddArrayLstDescription");
        }

        /// <summary>
        /// 批量添加lst的字符串
        /// </summary>
        public string ArrarLstString
        {
            get { return GetProperty(() => ArrarLstString); }
            set { SetProperty(() => ArrarLstString, value); }
        }

        /// <summary>
        /// 代码重复处理方式
        /// </summary>
        public CodeRepeatManageType CodeRepeatManageType
        {
            get { return GetProperty(() => CodeRepeatManageType); }
            set { SetProperty(() => CodeRepeatManageType, value); }
        }

        /// <summary>
        /// 路径重复处理方式
        /// </summary>
        public PathRepeatManageType PathRepeatManageType
        {
            get { return GetProperty(() => PathRepeatManageType); }
            set { SetProperty(() => PathRepeatManageType, value); }
        }

        /// <summary>
        /// 路径不存在处理方式
        /// </summary>
        public PathRepeatManageType PathNotAnyManageType
        {
            get { return GetProperty(() => PathNotAnyManageType); }
            set { SetProperty(() => PathNotAnyManageType, value); }
        }
    }

    /// <summary>
    /// 代码重复处理方式
    /// </summary>
    public enum CodeRepeatManageType
    {
        自动生成编号,
        跳过,
        忽略
    }

    /// <summary>
    /// 路径重复处理方式
    /// </summary>
    public enum PathRepeatManageType
    {
        跳过,
        忽略
    }
}