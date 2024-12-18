namespace PvfCode
{
    public class ResPathBase
    {
        public const string ClosePvf = folderSvg + nameof(ClosePvf) + ".svg";
        public const string Save_16x = folderSvg + nameof(Save_16x) + ".svg";

        public const string OpenFolder_16x = folderSvg + nameof(OpenFolder_16x) + ".svg";

        public const string ResetLayoutOptions = folderSvg + nameof(ResetLayoutOptions) + ".svg";

        /// <summary>
        /// ICON
        /// </summary>
        public const string VisualStudioBlendLogo2015Pre_16x = folderSvg + nameof(VisualStudioBlendLogo2015Pre_16x) + ".svg";

        public const string ErrorIcon = folderSvg + nameof(ErrorIcon) + ".svg";
        private const string folderSvg = "pack://application:,,,/pvfUtility;component/Images/Svgs/";

        public class ResPathTreeFileTypes
        {
            private const string BasePath = folderSvg + "TreeFileTypes/";
            public const string FolderOpened = BasePath + nameof(FolderOpened) + ".svg";
            public const string FolderClosed = BasePath + nameof(FolderClosed) + ".svg";
            public const string Script_16x = BasePath + nameof(Script_16x) + ".svg";
            public const string Ani = BasePath + nameof(Ani) + ".svg";
            public const string Ui = BasePath + nameof(Ui) + ".svg";
            public const string Str = BasePath + nameof(Str) + ".svg";
            public const string Lst = BasePath + nameof(Lst) + ".svg";
        }

        public class ResEditorPathBase
        {
            private const string BasePath = folderSvg + "Edit/";
            public const string SaveAll_16x = BasePath + nameof(SaveAll_16x) + ".svg";
            public const string SaveAll_16x_2 = BasePath + nameof(SaveAll_16x_2) + ".svg";
            public const string SaveFileDialogControl_16x = BasePath + nameof(SaveFileDialogControl_16x) + ".svg";
            public const string SaveFileDialogControl_16x_2 = BasePath + nameof(SaveFileDialogControl_16x_2) + ".svg";

            public const string HighImportance = BasePath + nameof(HighImportance) + ".svg";
        }

        public class ResSearchPathBase
        {
            private const string BasePath = folderSvg + "Search/";

            /// <summary>
            /// 正则表达式
            /// </summary>
            public const string RegularExpression = BasePath + nameof(RegularExpression) + ".svg";
        }
    }
}