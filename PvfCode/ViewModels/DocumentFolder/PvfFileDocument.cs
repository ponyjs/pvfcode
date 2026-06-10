using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfParsingNew;
using PvfCode.Services.PreviewPvfFileFolder;
using PvfCode.ViewModels.DocumentFolder.BackgroundRenderers;
using PvfCode.ViewModels.DocumentFolder.CodeCompletion;
using PvfCode.ViewModels.DocumentFolder.CommentCode;
using PvfCode.ViewModels.DocumentFolder.Enums;
using PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys;
using PvfCode.ViewModels.DocumentFolder.KorElementGenerator;
using PvfCode.ViewModels.DocumentFolder.PreviewControls;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels;
using PvfCode.ViewModels.DocumentFolder.TextMarker;
using PvfCode.ViewModels.DocumentFolder.VerticalScrollBarHighlighted;
using PvfCode.ViewModels.DocumentFolder.VisualLineElementGenerators;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using Utools;

namespace PvfCode.ViewModels.DocumentFolder
{
    //如何在指定的高亮内 再次高亮 https://stackoverflow.com/questions/26250375/avalonedit-how-do-i-color-variables-inside-of-a-string
    //http://avalonedit.net/documentation/html/4d4ceb51-154d-43f0-b876-ad9640c5d2d8.htm 高亮详细说明
    /// <summary>
    /// PVF文档
    /// </summary>
    public class PvfFileDocument : DocumentBase
    {
        /// <summary>
        /// 当前PVF编码
        /// </summary>
        public EncodingType NowEncoding
        {
            get
            {
                return GetProperty(() => NowEncoding);
            }
            set
            {
                SetProperty(() => NowEncoding, value, EncodingChanged);
                this.RaisePropertyChanged(nameof(EditorEdcoding));
            }
        }

        /// <summary>
        /// 编辑器文字编码
        /// </summary>
        public Encoding EditorEdcoding
        {
            get
            {
                return System.Text.Encoding.GetEncoding((int)NowEncoding);
            }
        }

        public SearchViewModel SearchPanel
        {
            get { return GetProperty(() => SearchPanel); }
            set { SetProperty(() => SearchPanel, value); }
        }

        public override string FileName
        {
            get
            {
                switch (this.DocumentType)
                {
                    case PvfFileDocumentType.PVF文档:
                        return this.File?.ShortName;

                    default:
                        return DocumentType.ToString();
                }
            }
        }

        /// <summary>
        /// 品级
        /// </summary>
        public override int? Rarity
        {
            get
            {
                if (this.File == null || !this.File.IsScriptFile) return null;
                return File.GetRarity(AppCore.ViewModelBase.PVF, out int val) ? val : null;
            }
        }

        /// <summary>
        /// 更新品级
        /// </summary>
        private void UpdateRarity()
        {
            this.RaisePropertyChanged(nameof(Rarity));
        }

        public PvfFile File { get; set; }

        public string FullPath
        {
            get
            {
                return this.File?.FileName;
            }
        }

        /// <summary>
        /// UI菜单上绑定的文件路径
        /// </summary>
        public string ToolBarFullPath
        {
            get { return GetProperty(() => ToolBarFullPath); }
            set { SetProperty(() => ToolBarFullPath, value); }
        }

        public TextDocument Document
        {
            get { return GetProperty(() => Document); }
            set { SetProperty(() => Document, value); }
        }

        public bool TextIsChanged
        {
            get
            {
                return GetProperty(() => TextIsChanged);
            }
            set
            {
                SetProperty(() => TextIsChanged, value);
                SetIcon();
            }
        }

        /// <summary>
        /// 编辑器高亮语法
        /// </summary>
        public IHighlightingDefinition Highlighting
        {
            get { return GetProperty(() => Highlighting); }
            set { SetProperty(() => Highlighting, value); }
        }

        /// <summary>
        /// 获取高亮管理器
        /// </summary>
        private IHighlighter GetDocumentHighlighter
        {
            get
            {
                return new DocumentHighlighter(this.Document, this.Highlighting);
            }
        }

        /// <summary>
        /// 高亮管理器
        /// </summary>
        public VerticalScrollBarHighlightedMagager VerticalScrollBarHighlightedMagager
        {
            get { return GetProperty(() => VerticalScrollBarHighlightedMagager); }
            set { SetProperty(() => VerticalScrollBarHighlightedMagager, value); }
        }

        public TextEditorPreviewViewModelBase TextEditorPreviewViewModelBase
        {
            get { return GetProperty(() => TextEditorPreviewViewModelBase); }
            set { SetProperty(() => TextEditorPreviewViewModelBase, value); }
        }

        /// <summary>
        /// 打开文档时固定脚本格式化配置，避免热重载影响已打开文件。
        /// </summary>
        private ScriptParserConfigSnapshot ScriptParserConfigSnapshot { get; }

        /// <summary>
        /// 预览UI是否可见
        /// </summary>
        public bool TextEditorPrivewViewVisibility
        {
            get { return GetProperty(() => TextEditorPrivewViewVisibility); }
            set { SetProperty(() => TextEditorPrivewViewVisibility, value); }
        }

        /// <summary>
        /// 当前鼠标所在行
        /// </summary>
        public int FocusCaretLine
        {
            get { return GetProperty(() => FocusCaretLine); }
            set { SetProperty(() => FocusCaretLine, value, SelectedLineChanged); }
        }

        public FilePreviewDataBase? ItemPreviewData
        {
            get
            {
                if (AppSetting.Instance.PvfFilePreviewOptions.ForbidShowToolTip)
                {
                    return null;
                }
                if (this.File != null && AppCore.ViewModelBase.PVF != null)
                {
                    return FilePreviewDataBase.Create(AppCore.ViewModelBase.PVF, this.File, this.Icon);
                }
                return null;
            }
        }

        public bool PreviewItemVisibility
        {
            get
            {
                if (this.File != null && AppCore.ViewModelBase.PVF != null)
                {
                    switch (this.File.FileType)
                    {
                        case PvfFileType.equ:

                            return this.File.IsScriptFile ? true : false;

                        case PvfFileType.stk:

                            return this.File.IsScriptFile ? true : false;

                        case PvfFileType.shp:
                            return this.File.IsScriptFile;

                        default:
                            break;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="file"></param>
        public PvfFileDocument(PvfFile file) : base(file.FileName)
        {
            DocumentType = PvfFileDocumentType.PVF文档;
            Document = new TextDocument();

            this.File = file;

            if (file != null)
            {
                if (file.FileType == PvfFileType.nut)
                {
                    this.NowEncoding = AppSetting.Instance.EditConfig.NutDefaultEncodingType;
                }
                else if (AppSetting.Instance.PvfConfig.DefaultVersionType != PvfVersionType.V70_85) {
                    //if (file.FileType == PvfFileType.xui || file.FileType == PvfFileType.lua || file.FileType == PvfFileType.str || file.FileType == PvfFileType.cos || file.FileType == PvfFileType.ctp)
                    if(file.FileEntity.Type != 1)
                    {
                        NowEncoding = EncodingType.Unicode;
                    }
                    else
                    {
                        NowEncoding = AppSetting.Instance.PvfConfig.DefaultEncoding;
                    }
                }
                else
                {
                    NowEncoding = AppSetting.Instance.PvfConfig.DefaultEncoding;
                }
                ToolBarFullPath = file.FileName;
            }
            else
            {
                NowEncoding = AppSetting.Instance.PvfConfig.DefaultEncoding;
            }

            SetIHighlighting();
            ScriptParserConfigSnapshot = PraserInfoProviderConfiger.CreateSnapshot();

            this.TextIsChanged = false;
        }

        /// <summary>
        /// 鼠标所在行发生改变
        /// </summary>
        private void SelectedLineChanged()
        {
            if (this.Document == null || this.Editor == null || VerticalScrollBarHighlightedMagager == null) return;

            var a = this.Editor.MaxNumEx / this.Document.LineCount;
            var offset = (FocusCaretLine - 1) * a;
            this.VerticalScrollBarHighlightedMagager.RefreshSelectedRow(offset);
        }

        /// <summary>
        /// 刷新文档文本
        /// </summary>
        [Command]
        public async void RefDocumentText()
        {
            try
            {
                this.IsLoading = true;
                //在刷新前清空折叠
                if (this.Editor != null && this.Editor.FoldingStrategyBaseHelper != null)
                {
                    this.Editor.FoldingStrategyBaseHelper?.Clear();
                }
                if (Document == null)
                {
                    AppCore.Logger.ErrorUploadDialog(new Exception("DocumentIsNull"), "PvfFileDocument.RefDocumentText");
                    return;
                }
                await Task.Run(async () =>
                {
                    var pvf = AppCore.ViewModelBase.PVF;
                    if (this.FullPath == null)
                    {
                        AppCore.Logger.ErrorUploadDialog(new Exception("Document文件路径不能为Null"), "PvfFileDocument.RefDocumentText");
                        return;
                    }
                    if (pvf == null)
                    {
                        AppCore.Logger.ErrorUploadDialog(new Exception("pvf已关闭"), "PvfFileDocument.RefDocumentText");
                        return;
                    }
                    var text = this.FullPath == "stringtable.bin" ? await AppCore.ViewModelBase.PVF.Strtable.GetDocumentText() : pvf.GetFileText(this.File, this.NowEncoding, configSnapshot: ScriptParserConfigSnapshot);

                    if (FullPath == "stringtable.bin")
                    {
                        await pvf.Strtable?.LoadQuote(pvf);
                    }
                    else if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85)
                    {
                        if (this.FullPath.Contains("kor.str"))
                        {
                            await pvf.Strview?.InitStringViewQuote(pvf, this.FullPath);
                        }
                    }
                    await App.Current.Dispatcher.BeginInvoke(() =>
                    {
                        Document.Text = text;
                    });
                });
                this.TextIsChanged = false;//刷新文本后应设定为未修改
                this.IsLoading = false;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.RefDocumentText");
            }
        }

        /// <summary>
        /// 刷新LST错误标记
        /// </summary>
        private void RefLstErrorTexts()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            if (this.Editor == null || this.Editor.TextArea.TextView.BackgroundRenderers == null)
            {
                return;
            }
            if (this.File.FileType != PvfFileType.lst)
            {
                return;
            }

            var hig = this.Editor.SyntaxHighlighting;

            var text = Document.Text;
            if (hig == null || string.IsNullOrEmpty(text)) return;
            //创建错误标记

            TextMarkerService textMarkerService = new TextMarkerService(this.Document);
            var textView = this.Editor.TextArea.TextView;
            foreach (var item in textView.BackgroundRenderers.ToArray())
            {
                if (item is TextMarkerService)
                {
                    textView.BackgroundRenderers.Remove(item);
                }
            }
            foreach (var item in textView.LineTransformers.ToArray())
            {
                if (item is TextMarkerService)
                {
                    textView.LineTransformers.Remove(item);
                }
            }
            textView.Services.RemoveService(typeof(TextMarkerService));
            textView.Services.RemoveService(typeof(EnhancedScrollBar));

            TextDocument document = new TextDocument();
            document.Text = text;

            var highlighter = new ICSharpCode.AvalonEdit.Highlighting.DocumentHighlighter(document, hig);
            if (highlighter == null) return;
            HashSet<int> itemCodes = new HashSet<int>();
            HashSet<string> paths = new HashSet<string>();
            foreach (var line in document.Lines)
            {
                if (line.Length == 0) continue;

                var higLine = highlighter.HighlightLine(line.LineNumber);
                if (higLine == null || higLine.Sections == null) continue;

                var sections = higLine.Sections;
                if (sections.Count != 2)
                {
                    //格式错误
                    textMarkerService.Create(line.Offset, line.Length);
                    continue;
                }

                if (sections[0].Color.Name != "Digits" || sections[1].Color.Name != "String")
                {
                    //格式错误
                    textMarkerService.Create(line.Offset, line.Length);

                    continue;
                }

                //检查ID错误
                if (int.TryParse(document.GetText(sections[0]), out int val))
                {
                    if (itemCodes.Contains(val))
                    {
                        //重复
                        var m = textMarkerService.Create(sections[0].Offset, sections[0].Length);
                        m.MarkerTypes = TextMarkerTypes.SquigglyUnderline;
                        m.ForegroundColor = System.Windows.Media.Colors.Red;
                    }
                    else
                    {
                        itemCodes.Add(val);
                    }
                }
                else
                {
                    textMarkerService.Create(sections[0].Offset, sections[0].Length);

                    //不是数字
                    //textMarkers.Add(new TextMarker(sections[0].Offset, sections[0].Length));
                }

                //检查路径重复
                var pathSection = sections[1];
                string path = document.GetText(pathSection);
                if (paths.Contains(path))
                {
                    textMarkerService.Create(pathSection.Offset, pathSection.Length);
                }
                else
                {
                    paths.Add(path);
                }
            }
            sw.Stop();
            TimeSpan timespan = sw.Elapsed;

            textView.BackgroundRenderers.Add(textMarkerService);
            textView.LineTransformers.Add(textMarkerService);
            textView.Services.AddService(typeof(TextMarkerService), textMarkerService);
            //EnhancedScrollBar enhancedScrollBar = new EnhancedScrollBar(this.Editor, textMarkerService);
            //textView.Services.AddService(typeof(EnhancedScrollBar), enhancedScrollBar);
            AppCore.Logger.Error($"程序耗时:'{timespan}'秒");
            //this.Editor.TextArea.TextView.BackgroundRenderers.Add(new LstErrorMarker
            //{
            //    Items = textMarkers
            //});
        }

        [Command]
        public void OnClose()
        {
            AppCore.ViewModelBase.RootDocument.RemoveDocument(this.FullPath, true);
        }

        /// <summary>
        /// 添加自动完成数据
        /// </summary>
        [Command]
        public void OpenWindowAddCodeCompletionData()
        {
            if (this.File == null)
            {
                return;
            }
            var newData = Models.CodeCompletionModels.CodeCompletionData.Create(this.File.FileType);
            WindowAddCodeCompletionData window = new WindowAddCodeCompletionData(newData)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            window.ShowDialog();
        }

        /// <summary>
        /// 设置编辑器语法
        /// </summary>
        public void SetIHighlighting()
        {
            if (this.File != null)
            {
                if (AppSetting.Instance.PvfConfig.LstFileUseScriptFile.Contains(this.FullPath))
                {
                    //这些文件使用脚本文件高亮
                    this.Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(PvfFileType.equ);
                }
                else
                {
                    this.Highlighting = ThemeSwitcher.Instance.GetHighlightingDefinition(this.File.FileType);
                }
            }
        }

        /// <summary>
        /// 当前编码改变
        /// </summary>
        private void EncodingChanged()
        {
            RefDocumentText();
        }

        #region Events

        public TextEditorBase Editor
        { get { return GetProperty(() => Editor); } set { SetProperty(() => Editor, value); } }

        private bool IsLoaded;

        [Command]
        public void TextEditLoad(object sender)
        {
            //return;
            if (!IsLoaded)
            {
                //return;
                var fileType = this.File.FileType;
                VerticalScrollBarHighlightedMagager = new VerticalScrollBarHighlightedMagager();

                IsLoaded = true;

                Editor = (TextEditorBase)sender;

                SearchPanel = new SearchViewModel(Editor, this.FullPath);

                SearchPanel.EventSearchPanelVisibilityChanged += SearchPanel_EventSearchPanelVisibilityChanged;

                Editor.TextArea.SelectionChanged += TextArea_SelectionChanged;
                Editor.TextArea.Caret.PositionChanged += Caret_PositionChanged;
                Editor.TextArea.TextView.Drop += TextView_Drop;
                Editor.TextArea.MouseDoubleClick += TextArea_MouseDoubleClick;

                SetIcon();
                switch (fileType)
                {
                    case PvfFileType.ani:
                        //if (AppSetting.Instance.EditConfig.ShowAniPreviewPanel)
                        TextEditorPreviewViewModelBase = new TextEditorPreviewViewModelAni(this.Editor, this.File);

                        this.Editor.TextArea.TextView.ElementGenerators.Add(new AniNpkLineElement.AniNpkElementGenerator(this.GetDocumentHighlighter));
                        break;

                    case PvfFileType.str:
                        if (AppSetting.Instance.PvfConfig.DefaultVersionType == PvfVersionType.V70_85) {
                            //Kor引用
                            this.Editor.TextArea.TextView.ElementGenerators.Add(new KorFileElementGenerator(this.Editor.GetDocumentHighlighter, this.File));
                        }
                        break;
                }
                //绘制stringTable引用
                if (this.FullPath == "stringtable.bin")
                {
                    this.Editor.TextArea.TextView.ElementGenerators.Add(new StringTableElementGenerator(this.Editor.GetDocumentHighlighter));
                }
                //文件路径链接构造器
                //if (fileType != PvfFileType.str && fileType != PvfFileType.txt)
                //{
                //    FilePathHyperLinkLineElementGenerator newHyperLinkVisualLineElemtGenerator = new FilePathHyperLinkLineElementGenerator(this.Editor, this.Editor.GetDocumentHighlighter, this.File);
                //    this.Editor.TextArea.TextView.ElementGenerators.Insert(0, newHyperLinkVisualLineElemtGenerator);
                //}
                if (fileType != PvfFileType.str && fileType != PvfFileType.txt && fileType != PvfFileType.bin)
                {
                    ScriptCommentLineGenerator scriptCommentLineGenerator = new ScriptCommentLineGenerator(this.Editor, this.Editor.GetDocumentHighlighter, this.File);
                    this.Editor.TextArea.TextView.ElementGenerators.Add(scriptCommentLineGenerator);
                }

                TextEditorPrivewViewVisibility = TextEditorPreviewViewModelBase != null;

                //var textMarkerService = new TextMarkerService(Editor);
                TextView textView = Editor.TextArea.TextView;
                //textView.BackgroundRenderers.Add(textMarkerService);
                //textView.LineTransformers.Add(textMarkerService);
                //textView.Services.AddService(typeof(TextMarkerService), textMarkerService);

                //var line = this.Document.GetLineByNumber(1);
                //textMarkerService.Create(line.Offset, line.Length, "asdfasdf");

                //ErrorMarkerService errorMarkerService = new ErrorMarkerService(this.Editor);
                //textView.BackgroundRenderers.Add(errorMarkerService);
            }
            if (DocumentType == PvfFileDocumentType.PVF文档)
            {
                DocumentNavigationService.Instance.Add(new NavigationData
                {
                    FilePath = this.FullPath,
                    Text = Editor.Line < 1 ? "" : Document.GetText(Document.GetLineByNumber(this.Editor.Line)),
                    Line = this.Editor.Line,
                    Column = this.Editor.Column,
                });

                this.Editor.Focus();
            }
        }

        [Command]
        public void OnPrivewAni()
        {
            if (AppSetting.Instance.EditConfig.ShowAniPreviewPanel)
            {
                switch (this.File.FileType)
                {
                    case PvfFileType.ani:
                        TextEditorPreviewViewModelBase = new TextEditorPreviewViewModelAni(this.Editor, this.File);
                        if (this.IsActive)
                        {
                            TextEditorPreviewViewModelBase.LoadData(this.Document.Text);
                        }
                        break;
                }
            }
            else
            {
                TextEditorPreviewViewModelBase.Dispose();
            }
        }

        /// <summary>
        /// 交易类型 仅装备拥有 仅前端设定封装效果有效！
        /// </summary>
        public AttachType? AttachType
        {
            get
            {
                if (this.Icon == null || this.Icon == Res.Instance.Editor.HighImportance) return null;
                var file = this.File; ;
                if (file == null || file.FileType != PvfFileType.equ) return null;

                if (this.File?.GetAttachType(AppCore.ViewModelBase.PVF, out var attachType) == true)
                {
                    return attachType;
                }
                return null;
            }
        }

        /// <summary>
        /// 设置图标
        /// </summary>
        private async void SetIcon()
        {
            try
            {
                if (this.TextIsChanged)
                {
                    this.Icon = Res.Instance.Editor.HighImportance;
                }
                else
                {
                    //这里可以将图标缓存起来 在更改后时就无须去磁盘读取了避免性能浪费
                    var result = await Task.Run(() => AppCore.ViewModelBase.PVF.GetScriptIconSource(this.File));
                    if (result.IsError)
                    {
                        AppCore.Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_GetIconError"), result.Msg));
                    }
                    else
                    {
                        if (result.Data != null)
                        {
                            this.Icon = result.Data;

                            //this.Icon.Freeze();
                        }
                        else
                        {
                            this.Icon = null;
                        }
                    }
                    this.RaisePropertyChanged(nameof(AttachType));
                }
            }
            catch (Exception ex)
            {
                //AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.SetIcon");
            }
        }

        /// <summary>
        /// 搜索面板可见状态改变事件
        /// </summary>
        /// <param name="visibility"></param>
        private void SearchPanel_EventSearchPanelVisibilityChanged(bool visibility)
        {
            #region 在搜索面板打开后禁用同音词标记

            //if (visibility)
            //{
            //    foreach (var markSameWord in Editor.TextArea.TextView.LineTransformers.OfType<MarkSameWord>().ToList())
            //    {
            //        Editor.TextArea.TextView.LineTransformers.Remove(markSameWord);
            //    }
            //    Editor.MarkSameWordHelper = null;
            //}
            //else
            //{
            //    Editor.MarkSameWordHelper = new MarkSameWord();
            //    Editor.TextArea.TextView.LineTransformers.Add(Editor.MarkSameWordHelper);
            //}

            #endregion 在搜索面板打开后禁用同音词标记
        }

        /// <summary>
        /// 光标位置已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Caret_PositionChanged(object? sender, EventArgs e)
        {
            try
            {
                DocumentNavigationService.Instance.Add(new NavigationData()
                {
                    FilePath = this.FullPath,
                    DocumentOffset = this.Editor.TextArea.Caret.Offset,
                    Line = this.Editor.Line,
                    Column = this.Editor.Column,
                    Text = Editor.Line < 1 ? "" : this.Document.GetText(Document.GetLineByNumber(Editor.Line))
                });
            }
            catch (Exception ex)
            {
                //这里的错误可以忽略
                //AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.Caret_PositionChanged");
            }
        }

        public TextEditLib.TextEdit GetEditor()
        {
            //return null;
            return this.Editor;
        }

        /// <summary>
        /// 文本选择已更改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private async void TextArea_SelectionChanged(object? sender, EventArgs e)
        {
            this.VerticalScrollBarHighlightedMagager.Remove(VerticalScrollBarHighlightedType.同音词);
            var selectedText = this.Editor.SelectedText;
            if (!string.IsNullOrEmpty(selectedText) && selectedText.Length < 1000)
            {
                if (this.Document.LineCount > 5000)
                {
                    return;
                }
                var documentText = this.Document.Text;
                List<VerticalScrollBarHighlightedData> list = new List<VerticalScrollBarHighlightedData>();
                HashSet<int> lines = new HashSet<int>();
                var a = this.Editor.MaxNumEx / this.Document.LineCount;
                lock (this)
                {
                }
                await Task.Run(() =>
                {
                    TextDocument document = new TextDocument
                    {
                        Text = documentText
                    };
                    foreach (var line in document.Lines)
                    {
                        if (line.Length > 0)
                        {
                            if (document.GetText(line).IndexOf(selectedText, 0, StringComparison.Ordinal) != -1)
                            {
                                lines.Add(line.LineNumber);
                            }
                        }
                    }
                    foreach (var line in lines)
                    {
                        list.Add(new VerticalScrollBarHighlightedData((line - 1) * a, 3, VerticalScrollBarHighlightedType.同音词));
                    }
                });

                if (list.Count <= 1000)
                {
                    this.VerticalScrollBarHighlightedMagager.Items.AddRange(list);
                }
            }

            //这里可以高亮选中重复文本
        }

        public void BarStaticItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(this.File.FileName);
            }
        }

        /// <summary>
        /// 编辑器双击
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextArea_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            SelectLineEndSection(e);
        }

        /// <summary>
        /// 选中当前行最后一个节
        /// </summary>
        private void SelectLineEndSection(MouseButtonEventArgs e)
        {
            var off = this.Editor.GetMouseOffset();
            if (off != null)
            {
                return;
            }
            var offset = this.Editor.CaretOffset;

            var line = Document.GetLineByOffset(offset);
            var higLine = this.GetDocumentHighlighter.HighlightLine(line.LineNumber);

            if (higLine != null && higLine.Sections != null && higLine.Sections.Count > 0)
            {
                var section = higLine.Sections[higLine.Sections.Count - 1];

                if (Document.GetCharAt(section.Offset) == '`' && Document.GetCharAt(section.EndOffset) == '`')
                {
                    //字符串内 仅选择字符串内的内容
                    if (section.Length == 2)
                    {
                        return;
                    }
                    section = new HighlightedSection()
                    {
                        Offset = section.Offset + 1,
                        Length = section.Length - 1
                    };
                }
                this.Editor.Dispatcher.BeginInvoke(() =>
                {
                    this.Editor.Select(section.Offset, section.Length);
                });
                e.Handled = true;
            }
        }

        #endregion Events

        #region Commands

        /// <summary>
        /// 路径输入框回车跳转文件
        /// </summary>
        [Command]
        public void OnOpenNewDocument()
        {
            try
            {
                if (string.IsNullOrEmpty(this.ToolBarFullPath))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_FilePathCannotBeEmpty"));
                    this.ToolBarFullPath = this.FullPath;
                    return;
                }
                if (!AppCore.ViewModelBase.PVF.FileAny(this.ToolBarFullPath))
                {
                    AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FilePathNotExist"), ToolBarFullPath));
                    this.ToolBarFullPath = this.FullPath;
                    return;
                }
                AppCore.ViewModelBase.RootDocument.AddDocument(this.ToolBarFullPath, true);
                ToolBarFullPath = this.FullPath;
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnOpenNewDocument");
            }
        }

        [Command]
        public void GoToNodeNowFile()
        {
            AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(this.File.FileName);
        }

        [Command]
        public void OnSave()
        {
            try
            {
                if (this.File == null)
                {
                    AppCore.ShowMsg("PvfFileDcoument.OnSave PvfFileIsNull", true);
                    return;
                }
                if (this.FullPath == "stringtable.bin")
                {
                    //await SaveStringTable();
                    SaveSuccessChangeData();

                    return;
                }
                if (this.File.FileType == PvfFileType.nut)
                {
                    if (AppSetting.Instance.EditConfig.SaveBeautifyNutCode)
                    {
                        BeautifyCode(false);//格式化代码放在最前面 可以即使保存失败也可以格式化
                    }
                }
                //处理保存后的逻辑 当文件并没有发生更改时则不修改File.IsUpdate 这里逻辑还可以优化 时间关系暂不处理后续有空来弄
                string olText = AppCore.ViewModelBase.PVF.GetFileText(this.File, NowEncoding);
                bool olIsChanged = File.IsUpdated;
                var status = AppCore.ViewModelBase.PVF.SaveFileText(this.File, this.Document.Text, this.NowEncoding);
                if (status)
                {
                    SaveSuccessChangeData();
                }

                var textIsEqu = olText == AppCore.ViewModelBase.PVF.GetFileText(this.File, NowEncoding);

                if (textIsEqu && !olIsChanged)
                {
                    File.IsUpdated = false;
                }
                UpdateRarity();
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnSave");
            }
        }

        /// <summary>
        /// 保存字符串表
        /// </summary>
        private async Task SaveStringTable()
        {
            this.IsLoading = true;
            Dictionary<int, string> table = new();
            if (!string.IsNullOrEmpty(this.Document.Text))
            {
                //var hig = this.GetDocumentHighlighter;
                //var highlighter = new ICSharpCode.AvalonEdit.Highlighting.DocumentHighlighter(Document, this.Highlighting);
                var text = this.Document.Text;
                await Task.Run(() =>
                {
                    TextDocument document = new TextDocument();
                    document.Text = text;

                    var highlighter = new ICSharpCode.AvalonEdit.Highlighting.DocumentHighlighter(document, this.Highlighting);

                    foreach (var line in document.Lines)
                    {
                        if (line.Length > 0)
                        {
                            var higLine = highlighter.HighlightLine(line.LineNumber);
                            if (higLine != null && higLine.Sections != null && higLine.Sections.Count == 2)
                            {
                                //这个功能暂时没有启用 无须制作语言包
                                var sections = higLine.Sections;
                                if (sections[0].Color.Name != "Section")
                                {
                                    AppCore.ShowMsg($"第：{line.LineNumber}行 起始类型不是字符串索引 请检查！", true);
                                    return;
                                }
                                if (sections[1].Color.Name != "String")
                                {
                                    AppCore.ShowMsg($"第：{line.LineNumber}行 第二个类型不是字符串 请检查！", true);
                                    return;
                                }
                                if (sections[0].Length == 2)
                                {
                                    AppCore.ShowMsg($"第：{line.LineNumber}行 索引中没有编号 请检查", true);
                                    return;
                                }
                                var indexStr = document.GetText(sections[0]);

                                if (!int.TryParse(indexStr.Substring(1, indexStr.Length - 2), out var index))
                                {
                                    AppCore.ShowMsg($"第：{line.LineNumber}行 索引中不是int型 请检查", true);
                                    return;
                                }
                                if (index < 0)
                                {
                                    AppCore.ShowMsg($"第：{line.LineNumber}行 索引值不能小于0 请检查", true);
                                    return;
                                }
                                if (table.ContainsKey(index))
                                {
                                    AppCore.ShowMsg($"第：{line.LineNumber}行 与索引：[{index}] 重复请检查！ ", true);
                                    return;
                                }
                                table.Add(index, document.GetText(sections[1]).Replace("`", string.Empty).Replace("\\n", "\r\n"));
                            }
                        }
                    }
                });
            }
            else
            {
                if (table.Count == 0)
                {
                    if (AppCore.Logger.ShowDialog("当前字符串表为空 确定要继续保存？") != MessageResult.Yes)
                    {
                        return;
                    }
                }
            }
            await Task.Run(() => AppCore.ViewModelBase.PVF.Strtable.DocumentSave(table, AppCore.ViewModelBase.PVF));
            this.IsLoading = false;
        }

        private void SaveSuccessChangeData()
        {
            try
            {
                this.TextIsChanged = false;
                var row = AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(this.File.FileName);
                if (row != null)
                {
                    row.Value.Value.FileNameDoNotify();//保存文件时 刷新代码和名称
                }
                //保存文档时  在查找面板看是否有同样的文件 如果有刷新代码和名称

                row = AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.FilePathGetTreeNode(this.File.FileName);
                if (row != null)
                {
                    row.Value.Value.FileNameDoNotify();//保存文件时 刷新代码和名称
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.SaveSuccessChangeData");
            }
        }

        //保存所有已打开并且已修改的文档
        [Command]
        public void OnSaveAllDocument()
        {
            AppCore.ViewModelBase.RootDocument.SaveAllDocument();
        }

        /// <summary>
        /// 切换大纲显示
        /// </summary>
        /// <param name="expand">是否展开</param>
        [Command]
        public void OnSwitchFolding(bool expand)
        {
            try
            {
                if (this.Editor.FoldingStrategyBaseHelper != null && this.Editor.FoldingStrategyBaseHelper.Manager.AllFoldings != null)
                {
                    foreach (var item in this.Editor.FoldingStrategyBaseHelper.Manager.AllFoldings)
                    {
                        item.IsFolded = !expand;
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnSwitchFolding");
            }
        }

        /// <summary>
        /// 记录鼠标右键点击后的offset
        /// </summary>
        [Command]
        public void OnMouseUp()
        {
            var offset = this.Editor?.GetMouseOffset();
            if (offset != null)
            {
                this.Editor.CaretOffset = offset.Value;
            }
        }

        /// <summary>
        /// 折叠当前区域
        /// </summary>
        [Command]
        public void OnSwitchFoldingCurrentRange()
        {
            if (this.Editor.FoldingStrategyBaseHelper != null && this.Editor.FoldingStrategyBaseHelper.Manager.AllFoldings != null)
            {
                var offset = this.Editor.CaretOffset;

                var line = this.Document.GetLineByOffset(offset);
                if (line == null) return;
                FoldingSection foldingSection = null;
                foreach (var item in this.Editor.FoldingStrategyBaseHelper.Manager.AllFoldings)
                {
                    if (!item.IsFolded)
                    {
                        if ((item.StartOffset >= line.Offset && item.StartOffset <= line.EndOffset ||

                   (item.EndOffset >= line.Offset && item.StartOffset <= line.EndOffset)))
                        {
                            foldingSection = item;
                            //item.IsFolded = true;
                        }
                    }
                }
                if (foldingSection != null)
                {
                    foldingSection.IsFolded = true;
                }
            }
        }

        /// <summary>
        /// 注释选中行代码
        /// </summary>
        [Command]
        public void OnCommentCode()
        {
            try
            {
                if (this.File.FileType == PvfFileType.nut)
                {
                    new NutCommentCode(this.GetDocumentHighlighter, this.Editor).CommentCode();
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error("代码注释错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 取消注释选中行代码
        /// </summary>
        [Command]
        public void OnUncommentCode()
        {
            try
            {
                if (this.File.FileType == PvfFileType.nut)
                {
                    new NutCommentCode(this.GetDocumentHighlighter, this.Editor).ClearCommentCode();
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error("代码取消注释错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 转到PVF文件资源管理器
        /// </summary>
        [Command]
        public void OnGoToTreeFileView()
        {
            AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(this.File.FileName);
        }

        [Command]
        public void OnCopy()
        {
            try
            {
                var text = this.Editor.SelectedText;
                if (!string.IsNullOrEmpty(text))
                {
                    AppCore.CopyString(text);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnCopy");
            }
        }

        /// <summary>
        /// 复制当前文档完整文件路径
        /// </summary>
        [Command]
        public void OnCopyFilePath()
        {
            try
            {
                AppCore.CopyString(this.File.FileName);
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(ex.Message);
            }
        }

        /// <summary>
        /// 文档另存为...
        /// </summary>
        [Command]
        public async void DocumentTextSaveAs()
        {
            try
            {
                var ex = this.File.Extension;
                var filter = $"{AppSetting.Instance.GetIlogger()?.GetStr("PvfFileScriptName")} (*{ex})|*{ex}";

                Microsoft.Win32.SaveFileDialog openFileDialog = new Microsoft.Win32.SaveFileDialog()
                {
                    Filter = filter,
                    FileName = this.FileName
                };
                var openResult = openFileDialog.ShowDialog();
                if (openResult.HasValue && openResult.Value)
                {
                    await System.IO.File.WriteAllTextAsync(openFileDialog.FileName, this.Document.Text);
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.Error(ex.Message);
                AppCore.ShowMsg(ex.Message);
            }
        }

        /// <summary>
        /// 保存为ANI文件
        /// </summary>
        [Command]
        public void OnSaveToAniFile()
        {
            if (AppCore.ViewModelBase.PVF.SaveFileAsBinaryAni(this.File, this.Document.Text))
            {
                SaveSuccessChangeData();
            }
        }

        /// <summary>
        /// 保存为脚本文件
        /// </summary>
        [Command]
        public void OnSaveToScriptFile()
        {
            if (AppCore.ViewModelBase.PVF.SaveFileAsScript(this.File, this.Document.Text))
            {
                SaveSuccessChangeData();
            }
        }

        [Command]
        public void OnGoToLine()
        {
            try
            {
                WindowGotoLine view = new WindowGotoLine
                {
                    WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                    Owner = App.Current.MainWindow
                };
                if (view.ShowDialog().Value)
                {
                    this.Editor.Focus();
                    try
                    {
                        this.Editor.CaretOffset = view.Offset;
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnGoToLine");
            }
        }

        /// <summary>
        /// 复制当前行并粘贴到下一行
        /// </summary>
        [Command]
        public void OnCopyNowLinePasteNextLine()
        {
            try
            {
                var offset = this.Editor.TextArea.Caret.Offset;
                var line = Document.GetLineByOffset(offset);
                if (line.Length > 0)
                {
                    var text = Document.GetText(line);
                    this.Document.Insert(line.EndOffset, $"\r\n{text}");
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnCopyNowLinePasteNextLine");
            }
        }

        /// <summary>
        /// 美化代码
        /// </summary>
        [Command]
        public void BeautifyCode(bool isSelected)
        {
            try
            {
                int offset = this.Editor.TextArea.Caret.Offset;
                this.Document.Text = new Utools.JSBeautify(this.Document.Text, new Utools.JSBeautifyOptions()).GetResult();
                if (offset <= this.Document.TextLength)
                {
                    //至少让光标位置和以前相近
                    this.Editor.TextArea.Caret.Offset = offset;
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.BeautifyCode");
            }
        }

        /// <summary>
        /// 新建lst空行
        /// </summary>
        [Command]
        public void OnInsertLstNullLine()
        {
            try
            {
                if (this.File == null)
                {
                    return;
                }

                var max = AppCore.ViewModelBase.PVF.ListFileTable.GetLstNumMax(this.File.FileName);
                if (max == null)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_CannotAddToNonRegularLst"));
                    return;
                }
                this.Document.Insert(this.Document.TextLength, $"\r\n{max + 1}\t``");

                this.Editor.TextArea.Caret.Offset = this.Document.TextLength - 1;
                this.Editor.ScrollToLine(Document.LineCount);
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnInsertLstNullLine");
            }
        }

        [Command]
        public void OnCopyItemCode()
        {
            try
            {
                if (this.File != null)
                {
                    var itemCode = this.File.ItemCode;
                    if (itemCode != null)
                    {
                        AppCore.CopyString(itemCode.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnCopyItemCode");
            }
        }

        [Command]
        public void OnMovingCurrentRowUpAndDownCommand(bool isUp)
        {
            try
            {
                if (this.File == null)
                {
                    return;
                }

                var offset = this.Editor.TextArea.Caret.Offset;
                var line = Document.GetLineByOffset(offset);
                if (line != null)
                {
                    if (isUp)
                    {
                        if (line.PreviousLine != null)
                        {
                            var currentLineText = Document.GetText(line);
                            var previousLineText = Document.GetText(line.PreviousLine);
                            Document.Replace(line, previousLineText);
                            Document.Replace(line.PreviousLine, currentLineText);
                            this.Editor.TextArea.Caret.Offset = line.PreviousLine.Offset + line.PreviousLine.Length;
                        }
                    }
                    else if (line.NextLine != null)
                    {
                        var currentLineText = Document.GetText(line);
                        var nextLineText = Document.GetText(line.NextLine);
                        Document.Replace(line, nextLineText);
                        Document.Replace(line.NextLine, currentLineText);
                        this.Editor.TextArea.Caret.Offset = line.NextLine.Offset + line.NextLine.Length;
                    }
                }
            }
            catch (Exception ex)
            {
                AppCore.Logger.ErrorUploadDialog(ex, "PvfFileDocument.OnMovingCurrentRowUpAndDownCommand");
            }
        }

        #endregion Commands

        #region 拖拽

        private void TextView_Drop(object sender, DragEventArgs e)
        {
            var dropData = (string)e.Data.GetData(typeof(string));

            if (dropData != null && dropData == TreeListDropGroup.DropKey)
            {
                e.Handled = true;
                TreeListDropGroup.Instance.DropDocument(TreeListDropGroup.Instance.GetFilePaths(), this.Editor, this);
            }
        }

        #endregion 拖拽

        /// <summary>
        /// 销毁
        /// </summary>
        public override void Dispose()
        {
            if (Document == null)
            {
                return;
            }
            this.SearchPanel?.Dispose();
            if (Editor != null)
            {
                Editor.TextArea.SelectionChanged -= TextArea_SelectionChanged;
                Editor.TextArea.Caret.PositionChanged -= Caret_PositionChanged;
                Editor.TextArea.MouseDoubleClick -= TextArea_MouseDoubleClick;
            }
            if (SearchPanel != null)
            {
                SearchPanel.EventSearchPanelVisibilityChanged -= SearchPanel_EventSearchPanelVisibilityChanged;
            }
            SearchPanel = null;
            VerticalScrollBarHighlightedMagager?.Dispose();
            TextEditorPreviewViewModelBase?.Dispose();
            if (Editor != null)
            {
                this.Editor.Dispose2();
            }

            this.Document.Text = String.Empty;

            this.Document = null;
            this.Icon = null;
            this.Editor = null;
            this.File = null;
            //GC.SuppressFinalize(this);
            //int identificador = GC.GetGeneration(this);
            //GC.Collect(identificador, GCCollectionMode.Forced);
        }
    }
}
