using DevExpress.Mvvm.UI.Interactivity;
using ICSharpCode.AvalonEdit;
using System;
using System.Windows;

namespace PvfCode.Controls.TextEditorFolder
{
    public sealed class AvalonEditBehaviour : Behavior<TextEditor>
    {
        public static readonly DependencyProperty GiveMeTheTextProperty =
       DependencyProperty.Register("GiveMeTheText", typeof(string), typeof(AvalonEditBehaviour),
       new FrameworkPropertyMetadata(default(string), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, PropertyChangedCallback));

        public AvalonEditBehaviour()
        {
        }

        public string GiveMeTheText
        {
            get { return (string)GetValue(GiveMeTheTextProperty); }
            set { SetValue(GiveMeTheTextProperty, value); }
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            if (AssociatedObject != null)
            {
                if (string.IsNullOrEmpty(GiveMeTheText))
                {
                    AssociatedObject.Document.Text = "";
                }
                else
                {
                    AssociatedObject.Document.Text = this.GiveMeTheText;
                }
                AssociatedObject.TextChanged += AssociatedObjectOnTextChanged;
            }
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            if (AssociatedObject != null)
                AssociatedObject.TextChanged -= AssociatedObjectOnTextChanged;
        }

        private void AssociatedObjectOnTextChanged(object? sender, EventArgs eventArgs)
        {
            var textEditor = sender as TextEditor;
            if (textEditor != null)
            {
                if (textEditor.Document != null)
                    GiveMeTheText = textEditor.Document.Text;
            }
        }

        private static void PropertyChangedCallback(
            DependencyObject dependencyObject,
            DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            try
            {
                var behavior = dependencyObject as AvalonEditBehaviour;
                if (behavior.AssociatedObject != null)
                {
                    var editor = behavior.AssociatedObject as TextEditor;
                    if (editor.Document != null)
                    {
                        var caretOffset = editor.CaretOffset;
                        if (dependencyPropertyChangedEventArgs.NewValue == null || string.IsNullOrEmpty(dependencyPropertyChangedEventArgs.NewValue.ToString()))
                        {
                            editor.Document.Text = string.Empty;
                            editor.CaretOffset = 0;
                        }
                        else
                        {
                            editor.Document.Text = dependencyPropertyChangedEventArgs.NewValue.ToString();
                            editor.CaretOffset = caretOffset;
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}