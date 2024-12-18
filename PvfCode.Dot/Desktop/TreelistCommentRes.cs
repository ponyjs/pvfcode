namespace PvfCode.Dot
{
    /// <summary>
    /// 树列表注释 返回数据
    /// </summary>
    public class TreelistCommentRes : ModelBase, ICloneable
    {
        public int Id { get; set; }

        public string FilePath { get; set; }

        private string _Comment;

        /// <summary>
        /// 注释
        /// </summary>

        public string Comment
        {
            get { return _Comment; }
            set { _Comment = value; this.DoNotify(nameof(Comment)); }
        }

        private string _DetailedComment;

        public string DetailedComment
        {
            get { return _DetailedComment; }
            set { this._DetailedComment = value; this.DoNotify(nameof(DetailedComment)); }
        }

        private string _NickName;

        public string NickName
        {
            get
            {
                return _NickName;
            }
            set { _NickName = value; this.DoNotify(nameof(NickName)); }
        }

        public string NickNames { get; set; }

        public bool MasterIsShare { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Create { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
        public TreelistCommentRes CloneData()
        {
            return (TreelistCommentRes)Clone();
        }
    }
}