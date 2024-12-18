using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;

namespace PvfCode.ViewModels.DocumentFolder.VisualLineElementGenerators
{
    //引用自：https://www.toutiao.com/article/7070493429733655047/?app=news_article&timestamp=1655591180&use_new_style=1&req_id=20220619062620010133044155046C2A24&group_id=7070493429733655047&share_token=F8B895D1-0FAB-4D36-B34A-687A2A493A18&tt_from=mobile_qq&utm_source=mobile_qq&utm_medium=toutiao_ios&utm_campaign=client_share&source=m_redirect&wid=1655591223539
    /// <summary>
    /// 省略超长文本
    /// </summary>
    public class TruncateLongLines : VisualLineElementGenerator
    {
        //private int maxLength = 2000;
        private readonly string ellipsis;

        private int charactersAfterEllipsis = 100;

        public TruncateLongLines()
        {
            this.ellipsis = AppSetting.Instance.GetIlogger().GetStr("TruncateLongLines_ellipsis");
        }

        public override int GetFirstInterestedOffset(int startOffset)
        {
            DocumentLine line = CurrentContext.VisualLine.LastDocumentLine;
            if (CurrentContext.TextView.GetLineIsCollapsed(line.LineNumber)) return -1;//如果该行已经折叠 则不要绘制

            if (line.Length > AppSetting.Instance.EditConfig.TruncateLongLineLength)
            {
                int ellipsisOffset = line.Offset + AppSetting.Instance.EditConfig.TruncateLongLineLength - charactersAfterEllipsis - ellipsis.Length;
                if (startOffset <= ellipsisOffset)
                    return ellipsisOffset;
            }
            return -1;
        }

        public override VisualLineElement ConstructElement(int offset)
        {
            if (CurrentContext.TextView.GetLineIsCollapsed(CurrentContext.VisualLine.LastDocumentLine.LineNumber)) return null;//如果该行已经折叠 则不要绘制

            return new FormattedTextElement(ellipsis, CurrentContext.VisualLine.LastDocumentLine.EndOffset - offset - charactersAfterEllipsis);
        }
    }
}