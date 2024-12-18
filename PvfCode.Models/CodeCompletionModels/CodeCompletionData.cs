using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using Newtonsoft.Json;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Dot.Desktop.interfaces;

namespace PvfCode.Models.CodeCompletionModels
{
    /// <summary>
    /// pvfCode代码智能提示数据
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class CodeCompletionData : ModelBase, ICodeCompletionData
    {
        [JsonIgnore]
        public System.Windows.Media.ImageSource Image
        {
            get
            {
                System.Windows.Media.ImageSource? re;
                switch (HighlightingType)
                {
                    case HighlightingType.String:
                        re = AppSetting.Instance.GetRes()?.MethodSealed;

                        break;

                    default:
                        re = AppSetting.Instance.GetRes()?.HigSectionIcon;
                        break;
                }
                return re;
            }
            set { }
        }

        private string _Text;

        public string Text
        {
            get { return _Text; }
            set { _Text = value; this.DoNotify(nameof(Text)); }
        }

        /// <summary>
        /// 描述 说明
        /// </summary>
        public string Description
        {
            get; set;
        }

        /// <summary>
        /// 优先级
        /// </summary>
        public double Priority { get; set; }

        public bool HaveEndSection { get; set; }

        /// <summary>
        /// 高亮类型
        /// </summary>
        public HighlightingType HighlightingType { get; set; }

        public string _CompleteText;

        /// <summary>
        /// 自动完成文本
        /// </summary>
        public string CompleteText
        {
            get
            {
                if (string.IsNullOrEmpty(_CompleteText))
                {
                    if (this.HaveEndSection)
                    {
                        return $"{Text}\r\n\r\n{GetEndText()}";
                    }
                    return this.Text + "\r\n";
                }
                else
                {
                    return _CompleteText;
                }
            }
            set
            {
                _CompleteText = value;
                this.DoNotify(nameof(CompleteText));
            }
        }

        private string GetEndText()
        {
            var end = this.Text;
            if (!string.IsNullOrEmpty(this.Text) && Text.Length > 1)
            {
                end = end.Insert(1, "/");
            }
            return end;
        }

        private CodeCompletScriptType _CodeCompletScriptType;

        /// <summary>
        /// 脚本文件类型
        /// </summary>
        public CodeCompletScriptType CodeCompletScriptType
        {
            get
            {
                return _CodeCompletScriptType;
            }
            set { _CodeCompletScriptType = value; this.DoNotify(nameof(CodeCompletScriptType)); }
        }

        private bool _isShare;

        public bool IsShare
        {
            get { return _isShare; }
            set { _isShare = value; this.DoNotify(nameof(IsShare)); }
        }

        public PvfFileType PvfFileType { get; set; }

        private string _NickNames;
        /// <summary>
        /// 编辑此自动完成的作者们
        /// </summary>

        public string NickNames
        {
            get
            {
                if (_NickNames == null)
                {
                    _NickNames = string.Empty;
                }
                return _NickNames;
            }
            set { _NickNames = value; this.DoNotify(nameof(NickNames)); }
        }

        public void Complete(TextEditor editor, TextArea textArea, ISegment completionSegment,
            EventArgs insertionRequestEventArgs)
        {
            textArea.Document.Replace(completionSegment, this.CompleteText);
            var newText = textArea.Document.GetText(completionSegment);
            if (CompleteText.Contains("$光标"))
            {
                var replaceText = Utools.StrHelper.Between(this.CompleteText, "$光标(", ")");
                if (!string.IsNullOrEmpty(replaceText))
                {
                    var index = newText.IndexOf("$光标(");
                    if (index != -1)
                    {
                        textArea.Document.Replace(completionSegment.Offset + index, $"$光标({replaceText})".Length, replaceText);
                        textArea.Caret.Offset = completionSegment.Offset + index + replaceText.Length;

                        editor.Select(completionSegment.Offset + index, replaceText.Length);
                    }
                }
                else
                {
                    var index = newText.IndexOf("$光标");
                    if (index != -1)
                    {
                        textArea.Document.Replace(completionSegment.Offset + index, $"$光标".Length, replaceText);
                        textArea.Caret.Offset = completionSegment.Offset + index;
                    }
                }
            }
        }

        public static CodeCompletionData Create(PvfFileType pvfFileType)
        {
            return new CodeCompletionData
            {
                PvfFileType = pvfFileType,
                CodeCompletScriptType = pvfFileType == PvfFileType.nut ? CodeCompletScriptType.Nut : CodeCompletScriptType.Script,
                IsShare = true,
                CompleteText = AppSetting.Instance.GetIlogger().GetStr("mess_InsertContentWhenPressTabOrEnter")
            };
        }
    }
}