namespace PvfCode.Dot.Desktop.Enums
{
    /// <summary>
    /// 代码高亮类型
    /// </summary>
    public enum HighlightingType
    {
        /// <summary>
        /// #pvf_
        /// </summary>
        Header,

        /// <summary>
        /// ``
        /// </summary>
        String,

        /// <summary>
        /// xxx/xxx.equ`
        /// </summary>
        FilePath,

        /// <summary>
        /// [name]
        /// </summary>
        Section,

        /// <summary>
        /// [/name]
        /// </summary>
        SectionEnd,

        /// <summary>
        /// 123456
        /// </summary>
        Digits,

        /// <summary>
        ///  //
        /// </summary>
        Comment,

        /// <summary>
        /// {}
        /// </summary>
        Curlybraces,
        /// <summary>
        /// 符号
        /// </summary>
        Punctuation,
        /// <summary>
        /// 方法
        /// </summary>
        MethodCall,
        /// <summary>
        /// 对象
        /// </summary>
        GGenObject,

        Keywords,
        Keywords2,
        /// <summary>
        /// 注释设置代办
        /// </summary>
        CommentMarkerSetTodo,
        CommentMarkerSetHackUndone,
        /// <summary>
        /// 语处理线
        /// </summary>
        PreprocessorLine

    }
}