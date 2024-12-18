using PvfCode.Dot.Desktop;

namespace PvfCode.Dot
{
    /// <summary>
    /// PvfCode启动后的公开资料获取
    /// </summary>
    public class PvfCodePublicCloudDataRes
    {
        public PvfCodePublicCloudDataRes()
        {
            TreeListComment = new Dictionary<string, TreelistCommentRes>();
            CodeCompletionDataDtos = new List<CodeCompletionDataDto>();
            PvfCommentDtoList = new List<PvfCommentDto>();
        }

        /// <summary>
        /// 树列表注释 弃用
        /// </summary>
        public Dictionary<string, TreelistCommentRes> TreeListComment { get; set; }

        public void InitTreeListComment(Dictionary<string, TreelistCommentRes> dic)
        {
            if (TreeListComment == null)
            {
                TreeListComment = new Dictionary<string, TreelistCommentRes>();
            }
            foreach (var item in dic)
            {
                if (!TreeListComment.ContainsKey(item.Key))
                {
                    TreeListComment.Add(item.Key, item.Value);
                }
            }
        }

        /// <summary>
        /// 代码补全数据
        /// </summary>
        public List<CodeCompletionDataDto> CodeCompletionDataDtos { get; set; }

        /// <summary>
        /// 翻译数据
        /// </summary>
        public IEnumerable<PvfCommentDto> PvfCommentDtoList { get; set; }
    }
}