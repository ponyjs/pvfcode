using PvfCode.Dot.Desktop.Enums;
using SqlSugar;

namespace PvfCode.Dot.Desktop
{
    [SugarTable("pvf_comment")]
    public class PvfCommentDto : ModelBase, ICloneable
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id")]
        public int Id { get; set; }

        [SugarColumn(IsNullable = true)]
        public PvfCommentType PvfCommentType { get; set; }

        private PvfFileType? _FileType;

        [SugarColumn(IsNullable = true)]
        public PvfFileType? FileType
        {
            get
            {
                return _FileType;
            }
            set
            {
                _FileType = value;
                this.DoNotify(nameof(FileType));
                this.OnFileTypeChanged?.Invoke(value);
            }
        }

        private string _Section;

        /// <summary>
        /// 注释源 节或 字符串内 不包含 ``不包含 [] 不包含 [/]
        /// </summary>
        public string Section
        {
            get { return _Section; }
            set
            {
                _Section = value;
                this.DoNotify(nameof(Section));
            }
        }

        private string _Comment;

        [SugarColumn(ColumnDataType = "text",IsNullable =true)]
        public string Comment
        {
            get
            {
                return _Comment;
            }
            set
            {
                _Comment = value;
                this.DoNotify(nameof(Comment));
            }
        }

        [SugarColumn(IsIgnore = true)]
        public int UserId { get; set; }

        /// <summary>
        /// 作者列表
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Authors { get; set; }

        public DateTime Create { get; set; }

        private DateTime? _UpdateTime;

        public DateTime? UpdateTime
        {
            get
            {
                if (_UpdateTime == null)
                {
                    _UpdateTime = Create;
                }
                return _UpdateTime;
            }
            set { _UpdateTime = value; }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public PvfCommentDto CloneData()
        {
            return (PvfCommentDto)this.Clone();
        }

        public delegate void FileTypeChangedDelegate(PvfFileType? fileType);

        /// <summary>
        /// 文件类型被改变
        /// </summary>

        public event FileTypeChangedDelegate OnFileTypeChanged;
    }
}