using Collections.Pooled;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.ViewModels.DocumentFolder;

using System.Text;

namespace PvfCode.ViewModels.TreeFolder.Drop
{
    /// <summary>
    /// 投放到文本编辑器 抽象类
    /// </summary>
    public abstract class DropDocumentModelBase
    {
        public abstract void Drop(PooledSet<string> fileList, TextEditorBase editor, PvfFileDocument vm);

        public virtual void DocumentAppend(StringBuilder bui, TextEditorBase editor)
        {
            var caretLine = editor.Document.GetLineByOffset(editor.CaretOffset);
            if (caretLine.Length > 0)
            {
                bui.Insert(0, "\r\n");
            }
            bui.Append("\r\n");
            editor.Document.Insert(editor.CaretOffset, bui.ToString());
        }
    }
}