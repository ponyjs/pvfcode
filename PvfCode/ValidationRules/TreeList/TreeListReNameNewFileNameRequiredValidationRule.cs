using DevExpress.Xpf.Core.Native;
using PvfCode.ViewModels.TreeFolder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;

namespace PvfCode.ValidationRules.TreeList
{
    /// <summary>
    /// 文件资源管理器 重命名文件重复校验
    /// </summary>
    [ContentProperty(nameof(ComparisonNode))]
    public class TreeListReNameNewFileNameRequiredValidationRule : ValidationRule
    {
        public ComparisonNode ComparisonNode { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string error = "";

            if (value == null || value.ToString().Length == 0)
            {
                error = AppCore.Logger.GetStr("FileExplorer_RenameFile_NewFileNameIsNull");
                return new ValidationResult(false, error);
            }
            string? newValue = value.ToString().ToLower();
            //首先校验PVF文件名重复
            var pvf = AppCore.ViewModelBase.PVF;
            var node = ComparisonNode.Value;
            string? newFullPath = node.GetNewFullPath(newValue);
            if (pvf.FileAny(newFullPath) && node.CheckChanged(newValue))
            {
                error = string.Format(AppCore.Logger.GetStr("FileExplorer_RenameFile_FileNameIsRepeatInPvfPack"), newFullPath);
                return new ValidationResult(false, error);
            }
            if (SourceAny(newFullPath, newValue, node) && node.CheckChanged(newValue))
            {
                error = string.Format(AppCore.Logger.GetStr("FileExplorer_RenameFile_FileNameIsRepeat"), newValue);
                return new ValidationResult(false, error);
            }

            return ValidationResult.ValidResult;
        }

        private bool SourceAny(string newPath, string newFileName, PvfTreeFileRename currentNode)
        {
            char[] SplitStr = new[] { '\\', '/' };
            var strArrays = newPath.Split(SplitStr);
            var list0 = ComparisonNode.Source;
            for (int i = 0; i < strArrays.Length - 1; i++)
            {
                if (list0.TryGetValue(strArrays[i], out var val))
                {
                    list0 = val.Children;
                }
                else
                {
                    return false;
                }
            }
            foreach (var item in list0.Values)
            {
                var it = (PvfTreeFileRename)item;
                if (currentNode != it && it.NewFileName.ToLower() == newFileName)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public class ComparisonNode : DependencyObject
    {
        public PvfTreeFileRename Value
        {
            get { return (PvfTreeFileRename)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value),
            typeof(PvfTreeFileRename),
            typeof(ComparisonNode),
            new PropertyMetadata(default(PvfTreeFileRename), OnValueChanged));

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ComparisonNode comparisonValue = (ComparisonNode)d;
            BindingExpressionBase bindingExpressionBase = BindingOperations.GetBindingExpressionBase(comparisonValue, BindingToTriggerProperty);
            bindingExpressionBase?.UpdateSource();
        }

        public object BindingToTrigger
        {
            get { return GetValue(BindingToTriggerProperty); }
            set { SetValue(BindingToTriggerProperty, value); }
        }

        public static readonly DependencyProperty BindingToTriggerProperty = DependencyProperty.Register(
            nameof(BindingToTrigger),
            typeof(object),
            typeof(ComparisonNode),
            new FrameworkPropertyMetadata(default(object), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public IDictionary<string, PvfTreeFileBase> Source
        {
            get { return (IDictionary<string, PvfTreeFileBase>)GetValue(SourceProperty); }
            set { SetValue(SourceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Source.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register("Source", typeof(IDictionary<string, PvfTreeFileBase>), typeof(ComparisonNode), new PropertyMetadata(null));
    }

    public class BindingProxy : Freezable
    {
        protected override Freezable CreateInstanceCore()
        {
            return new BindingProxy();
        }

        public object Data
        {
            get { return GetValue(DataProperty); }
            set { SetValue(DataProperty, value); }
        }

        public static readonly DependencyProperty DataProperty = DependencyProperty.Register(nameof(Data), typeof(object), typeof(BindingProxy), new UIPropertyMetadata(null));
    }
}