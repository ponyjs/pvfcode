using PvfCode.Dot.Desktop.Enums;

namespace PvfCode.Dot.Desktop.interfaces
{
    public interface ICodeCompletionData
    {
        string Text { get; set; }

        // 如果您想在列表中显示一个华丽的UIElement，请使用此属性。

        /// <summary>
        /// 描述 说明
        /// </summary>

        string Description
        {
            get; set;
        }

        /// <summary>
        /// 优先级
        /// </summary>
        double Priority { get; set; }

        /// <summary>
        /// Section 有结束部分
        /// </summary>

        bool HaveEndSection { get; set; }

        /// <summary>
        /// 高亮类型
        /// </summary>

        HighlightingType HighlightingType { get; set; }

        /// <summary>
        /// 自动完成文本
        /// </summary>

        string CompleteText
        {
            get; set;
        }

        /// <summary>
        /// 脚本文件类型
        /// </summary>
        CodeCompletScriptType CodeCompletScriptType { get; set; }

        PvfFileType PvfFileType { get; set; }

        /// <summary>
        /// 编辑此自动完成的作者们
        /// </summary>
        public string NickNames { get; set; }
    }
}