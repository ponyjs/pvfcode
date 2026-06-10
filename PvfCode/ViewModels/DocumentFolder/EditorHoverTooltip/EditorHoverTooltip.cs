using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Rendering;
using PvfCode.Controls.TextEditorFolder;
using PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels;
using PvfCode.Models.Options.Editor;
using PvfCode.Services;
using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.CommentHoverTooltip;
using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.ItemCodeHoverTooltip;
using PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip.ViewModels;
using PvfCode.ViewModels.DocumentFolder.LinkFolder;
using System;

using System.Collections.Generic;
using System.Linq;

using System.Windows;
using System.Windows.Controls.Primitives;

using System.Windows.Input;

using static PvfCode.ViewModels.DocumentFolder.Foldings.FoldingEnitys.FoldingElementGenerator;
using ViewModels.DocumentFolder.EditorHoverTooltip;

using PvfCode.Dot.Desktop.Enums;

using WinCopies.Linq;

namespace PvfCode.ViewModels.DocumentFolder.EditorHoverTooltip
{
    /// <summary>
    /// 编辑器提示
    /// 所有提示都从此处构造
    /// </summary>
    internal class EditorHoverTooltip : IDisposable
    {
        private readonly TextEditorBase Editor;
        private GeneralHoverTooltip ToolTip;
        private readonly PvfFile File;
        private readonly Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>> ItemCodeHoverConfigSnapshot;

        private TextDocument Document
        {
            get
            {
                return Editor.Document;
            }
        }

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        public EditorHoverTooltip(TextEditorBase editor, PvfFile file)
        {
            this.File = file;
            Editor = editor;
            ItemCodeHoverConfigSnapshot = AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.CreateSnapshot();
            //ToolTip = new GeneralHoverTooltip();
            Editor.TextArea.TextView.MouseHover += TextView_MouseHover;
            Editor.TextArea.TextView.MouseHoverStopped += TextView_MouseHoverStopped;
            Editor.TextArea.TextView.MouseLeftButtonDown += TextView_MouseLeftButtonDown;
            Editor.Unloaded += Editor_Unloaded;

            ToolTip = new GeneralHoverTooltip(null);
            this.ToolTip.MouseLeave += ToolTip_MouseLeave;
            ToolTip.MouseEnter += ToolTip_MouseEnter;
            App.Current.MainWindow.Deactivated += MainWindow_Deactivated;
        }

        private void MainWindow_Deactivated(object? sender, EventArgs e)
        {
            this.TryClose();
        }

        private void Editor_Unloaded(object sender, RoutedEventArgs e)
        {
            TryClose();
        }

        private void TextView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            TryClose();
        }

        private bool MouseEnder = false;

        //鼠标进入ToolTip
        private void ToolTip_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            MouseEnder = true;
        }

        //鼠标离开 ToolTIp
        private void ToolTip_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (!this.Editor.TextArea.TextView.IsMouseOver)
            {
                //如果不考虑右键菜单
                TryClose();
            }
            MouseEnder = false;
        }

        /// <summary>
        /// 文本编辑器悬停停止
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextView_MouseHoverStopped(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (this.ToolTip.IsOpen)
            {
                if (!MouseEnder)
                {
                    var visualLine = this.Editor.TextArea.TextView.GetVisualLineElementFromPosition(e.GetPosition(Editor.TextArea.TextView) + Editor.TextArea.TextView.ScrollOffset);
                    if (ToolTip.CurrentLine != visualLine)
                    {
                        TryClose();
                    }
                    e.Handled = true;
                }
            }
        }

        /// <summary>
        /// 文本编辑器悬停中
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextView_MouseHover(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (this.ToolTip.IsOpen)
            {
                //return;
                this.TryClose();
            }

            var visualLine = this.Editor.TextArea.TextView.GetVisualLineElementFromPosition(e.GetPosition(Editor.TextArea.TextView) + Editor.TextArea.TextView.ScrollOffset);

            if (visualLine == null)
            {
                //AppCore.Logger.Error("NULL");
            }
            else
            {
                ToolTip.CurrentLine = visualLine;
                ToolTipViewModelBase vm = null;
                //是折叠预览
                if (visualLine is FoldingLineElement)
                {
                    //await Task.Delay(100);
                    vm = CreateFoldingTooltip(visualLine);
                    vm.TooltipType = EditorTooltipType.Folding;
                }
                else if (visualLine is ScriptCommentVisualLine)
                {
                    vm = CreateCommentTooltip(visualLine);
                    if (vm != null)
                    {
                        vm.TooltipType = EditorTooltipType.Comment;
                    }
                }
                else if (visualLine is FilePathLinkVisualLine)
                {
                    var line = (FilePathLinkVisualLine)visualLine;

                    vm = new ToolTipViewModel_FilePathHoverTooltip(line.GetFilePath().Replace("`", ""), CreateSelector());
                    vm.TooltipType = EditorTooltipType.FilePath;
                }
                else
                {
                    vm = CreateItemCodehoverToolTip();
                    if (vm != null)
                    {
                        vm.TooltipType = EditorTooltipType.ItemCode;
                    }
                }

                if (vm != null)
                {
                    ToolTip.PlacementTarget = sender as UIElement;
                    ToolTip.Placement = PlacementMode.RelativePoint;

                    var point = e.GetPosition(this.Editor.TextArea.TextView);
                    ToolTip.HorizontalOffset = point.X;
                    ToolTip.VerticalOffset = point.Y + 15;
                    ToolTip.DataContext = vm;

                    ToolTip.Width = double.NaN;
                    ToolTip.Height = double.NaN;
                    ToolTip.IsOpen = true;
                    vm.Loaded();
                    e.Handled = true;
                }
            }
        }

        /// <summary>
        /// 获取提示内容选择器
        /// </summary>
        /// <returns></returns>
        private EditorTooltipDataTemplateSelector CreateSelector()
        {
            return (EditorTooltipDataTemplateSelector)this.ToolTip.TryFindResource("EditorTooltipDataTemplateSelector");
        }

        #region 创建折叠提示

        private ToolTipViewModelBase CreateFoldingTooltip(VisualLineElement visualLineElement)
        {
            this.Editor.GetMouseOffset();
            var line = (FoldingLineElement)visualLineElement;
            TextSegment seg = new TextSegment()
            {
                StartOffset = Editor.Document.GetLineByOffset(line.fs.StartOffset).Offset,
                EndOffset = line.fs.EndOffset
            };
            ToolTipViewModel_FoldingTooltip vm = new ToolTipViewModel_FoldingTooltip(this.File, seg, this.Editor, CreateSelector());
            return vm;
        }

        #endregion 创建折叠提示

        #region 创建翻译提示

        private ToolTipViewModelBase CreateCommentTooltip(VisualLineElement visualLineElement)
        {
            //判断是字符串还是标签
            var visualLine = (ScriptCommentVisualLine)visualLineElement;
            var seg = visualLine.GetSegment();

            Dot.Desktop.Enums.PvfCommentType pvfCommentType = this.Editor.Document.GetCharAt(seg.StartOffset) == '[' ?
                PvfCommentType.Section : PvfCommentType.String;//是否为标签
            var text = Editor.Document.GetText(seg);
            if (text == null || string.IsNullOrEmpty(text) || text.Length > 60)
            {
                //长度大于60基本不考虑！
                return null;
            }
            //包含中文不翻译
            if (Utools.StrHelper.HasChinese(text))
            {
                return null;
            }
            bool success = false;
            switch (AppSetting.Instance.EditConfig.EditorCommentHoverTooltipMode)
            {
                case Models.Options.Enums.HoverTooltipMode.鼠标移入:
                    success = true;
                    break;

                case Models.Options.Enums.HoverTooltipMode.按住Ctrl鼠标移入:

                    var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                    if (isCtrl)
                    {
                        success = true;
                    }
                    break;

                case Models.Options.Enums.HoverTooltipMode.按住Alt鼠标移入:

                    var alt = (Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt;
                    if (alt)
                    {
                        success = true;
                    }
                    break;

                default:
                    return null;
            }
            if (!success)
            {
                return null;
            }
            var res = new Dot.Desktop.PvfCommentDtoRes()
            {
                FileType = this.File.FileType,
                PvfCommentType = pvfCommentType,
                Section = text
            };
            ToolTipViewModel_SectionComment vm = new ToolTipViewModel_SectionComment(res, this.CreateSelector());
            CreateItemCodeBackgroundRenderers(new HighlightedSection
            {
                Offset = seg.StartOffset,
                Length = seg.Length,
            });
            return vm;
        }

        #endregion 创建翻译提示

        #region 创建 代码提示

        private ToolTipViewModelBase CreateItemCodehoverToolTip()
        {
            if (File.FileType == PvfFileType.tbl)
            {
                return null;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            if (!pvf.PvfIsOpen) return null;
            int? offset = Editor.GetMouseOffset();
            if (offset == null) return null;
            ToolTipViewModelBase vm = null;
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            var alt = (Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt;
            switch (AppSetting.Instance.EditConfig.EditorItemCodeHoverTooltipMode)
            {
                case Models.Options.Enums.HoverTooltipMode.鼠标移入:

                    vm = Parsing(offset.Value);

                    break;

                case Models.Options.Enums.HoverTooltipMode.按住Ctrl鼠标移入:
                    if (!isCtrl) return null;

                    vm = Parsing(offset.Value);

                    break;

                case Models.Options.Enums.HoverTooltipMode.按住Alt鼠标移入:
                    if (!alt) return null;

                    vm = Parsing(offset.Value);

                    break;

                default:

                    break;
            }
            return vm;
        }

        private ToolTipViewModelBase Parsing(int offSet)
        {
            int errCode = 0;
            try
            {
                DocumentLine line = Editor.Document.GetLineByOffset(offSet);
                errCode++;
                if (IsIndependent_dropFile())
                {
                    return ParsingIndependent_drop(offSet, line);
                }
                errCode++;

                if (IsUicontrols(line.LineNumber))
                {
                    return ParsingUiControls(offSet, line);
                }
                errCode++;

                var section = Editor.GetHigSectionAndIndex(Dot.Desktop.Enums.HighlightingType.Digits, line, offSet, out int index);
                if (section == null)
                {
                    return null;
                }
                //获取当前数字所属标签
                //向上查找
                errCode++;

                var document = Editor.Document;
                ItemCodeHoverInfoBase info = null;
                string sectionText = document.GetText(section);
                if (sectionText == "-1") return null;
                errCode++;

                if (!int.TryParse(sectionText, out int itemCode)) return null;
                errCode++;

                //获取当前行的父标签
                var paSectionText = GetParentSection(line, out var parLineNumber);
                if (paSectionText == null)
                {
                    return null;
                }
                errCode++;

                if (File.FileType == PvfFileType.dgn && paSectionText == "[special passive object item]")
                {
                    return Parsing_special_passive_object_item(offSet, line);
                }
                errCode++;

                var infos = ItemCodeConvertItemNameConfiger.Get(ItemCodeHoverConfigSnapshot, File.FileName, paSectionText, index, itemCode);
                if (infos == null)
                {
                    return null;
                }
                errCode++;

                List<KeyValuePair<string, ItemCodeHoverInfoBase>> notParentSectionNameList = new();
                foreach (var item in infos)
                {
                    var val = item.Value;
                    //优先满足要查找父节点的
                    if (!string.IsNullOrEmpty(val.ParentSectionName))
                    {
                        if (CheckParentSection(parLineNumber, val.ParentSectionName, paSectionText))
                        {
                            if (ValidationSection(item.Value.ValidationSectionList, line))
                            {
                                info = item.Value;
                                break;
                            }
                        }
                    }
                    else
                    {
                        notParentSectionNameList.Add(item);
                    }
                }
                errCode++;

                if (info == null && !notParentSectionNameList.Any())
                {
                    return null;
                }
                errCode++;

                if (info == null)
                {
                    foreach (var item in notParentSectionNameList)
                    {
                        var temp = item.Value;
                        //验证节点内容
                        if (ValidationSection(temp.ValidationSectionList, line))
                        {
                            info = temp;
                        }
                    }
                }
                errCode++;

                if (info == null)
                {
                    return null;
                }
                errCode++;

                info = info.Get(index, itemCode);
                if (info == null)
                {
                    return null;
                }
                errCode++;

                string? filePath = null;
                foreach (var lstName in info.LstFileNames)
                {
                    if (string.IsNullOrEmpty(lstName))
                    {
                        AppCore.Logger.Error( string.Format(AppSetting.Instance.GetIlogger()?.GetStr("EditorHoverTooltip_ConfigFileError_lstNameNull"), info.ParentSectionName)) ;
                        return null;
                    }
                    filePath = Pvf.ListFileTable.ItemCodeConvertFilePath(lstName, itemCode);
                    if (filePath != null)
                    {
                        break;
                    }
                }
                errCode++;

                //构建背景渲染器
                CreateItemCodeBackgroundRenderers(section);
                errCode++;

                //构建VM
                ToolTipViewModel_ItemCodeHoverTooltip vm = new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, info, this.CreateSelector());
                return vm;
            }
            catch (Exception ex)
            {
                string msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("EditorHoverTooltip_ConfigFileError"), errCode, ex.Message) ;
                AppCore.Logger.Error(msg);
                return null;
            }
        }

        /// <summary>
        /// 验证 节点内容
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private bool ValidationSection(List<KeyValuePair<string, ValidationSectionData>> list, DocumentLine line)
        {
            if (list == null || !list.Any()) return true;//空则不验证

            Dictionary<string, string>? dic = null;
            string[]? lineArray = null;
            int success = 0;
            foreach (var item in list)
            {
                if (item.Value.CurrentLine != null && item.Value.CurrentLine.Value)
                {
                    //验证当前行的内容
                    if (lineArray == null)
                    {
                        string lineText = Document.GetText(line);
                        if (string.IsNullOrEmpty(lineText)) return false;
                        lineArray = lineText.Split("\t", options: StringSplitOptions.RemoveEmptyEntries);//这里要测试"[asdf asdf asdf]"这种类型的是否会受影响
                        if (lineArray == null || lineArray.Length == 0) return false;
                    }
                    int index = item.Value.Index == null ? 0 : item.Value.Index.Value;
                    if (lineArray.Length < index)
                    {
                        return false;
                    }
                    if (lineArray[index] == item.Value.Value)
                    {
                        success++;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    if (dic == null)
                    {
                        ScriptFileCompilerOl comp = new ScriptFileCompilerOl(AppCore.ViewModelBase.PVF);
                        var newFile = new PvfFile(File.FileName);
                        var bytes = comp.Compile(new PvfFile(File.FileName), Document.Text);
                        if (bytes == null)
                        {
                            return false;
                        }
                        newFile.WriteFileData(bytes);
                        dic = comp.DecompileDic(newFile);
                        if (dic == null)
                        {
                            return false;
                        }
                    }
                    if (dic.TryGetValue(item.Key, out var val))
                    {
                        if (item.Value.Index != null)
                        {
                            if (!string.IsNullOrEmpty(val))
                            {
                                var arr = val.Split("\t", options: StringSplitOptions.RemoveEmptyEntries);
                                if (arr != null && arr.Any())
                                {
                                    if (item.Value.Index.Value < arr.Count() && arr[item.Value.Index.Value] == item.Value.Value)
                                    {
                                        success++;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (item.Value.Value == val.Replace("\t", string.Empty))
                            {
                                success++;
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return list.Count == success;
        }

        #region 独立掉落解析

        /// <summary>
        /// 是否为独立掉落文件
        /// </summary>
        /// <returns></returns>
        private bool IsIndependent_dropFile()
        {
            return File.FileName == "etc/independent_drop.etc";
        }

        /// <summary>
        /// 独立掉落文件解析
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        private ToolTipViewModel_ItemCodeHoverTooltip ParsingIndependent_drop(int offset, DocumentLine line)
        {
            var section = Editor.GetHigSectionAndIndex(Dot.Desktop.Enums.HighlightingType.Digits, line, offset, out int index);
            if (section == null) return null;

            //var line = this.Document.GetLineByOffset(offset);
            if (!CheckParentSection(line.LineNumber, "[dungeon drop rate balance]", null))
            {
                string sectionText = Document.GetText(section);
                if (sectionText == "-1") return null;
                if (!int.TryParse(sectionText, out int itemCode)) return null;
                var lineText = Document.GetText(line);
                var codeArr = lineText.Split("\t", options: StringSplitOptions.RemoveEmptyEntries);
                if (codeArr.Count() == 17)
                {
                    if (index == 1)
                    {
                        if (codeArr[0] == "0")
                        {
                            CreateItemCodeBackgroundRenderers(section);
                            //怪物代码
                            var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("monster", itemCode);
                            return new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, new ItemCodeHoverInfoDefault
                            {
                                Description = AppSetting.Instance.GetIlogger().GetStr("Luang_MonsterName")
                            }, this.CreateSelector());
                        }
                        else if (codeArr[0] == "1")
                        {
                            CreateItemCodeBackgroundRenderers(section);

                            //APC代码
                            var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("aicharacter", itemCode);
                            return new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, new ItemCodeHoverInfoDefault { Description = "APC" }, this.CreateSelector());
                        }
                    }
                    else if (index == 2)
                    {
                        if (itemCode != 0)
                        {
                            if (codeArr[16] == "0")
                            {
                                CreateItemCodeBackgroundRenderers(section);

                                var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("equipment", itemCode);
                                if (filePath == null)
                                {
                                    filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("stackable", itemCode);
                                }

                                return new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, new ItemCodeHoverInfoDefault { Description = AppSetting.Instance.GetIlogger()?.GetStr("EditorHoverTooltip_Description_DropItemName"), LstFileNames = new List<string>() { "equipment", "stackable" } }, this.CreateSelector());
                            }
                            else
                            {
                                //这里只能是0不能是掉落的物品代码
                                return new ToolTipViewModel_ItemCodeHoverTooltip(AppSetting.Instance.GetIlogger()?.GetStr("mess_Independent_drop_OnlyZeroCanBeInputErr"), new ItemCodeHoverInfoDefault
                                {
                                    Description = "错误信息"
                                }, this.CreateSelector());
                            }
                        }
                    }
                }
                else if (codeArr.Count() == 2)
                {
                    if (index == 0)
                    {
                        CreateItemCodeBackgroundRenderers(section);

                        var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("equipment", itemCode);
                        if (filePath == null)
                        {
                            filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("stackable", itemCode);
                        }

                        return new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, new ItemCodeHoverInfoDefault
                        {
                            Description = AppSetting.Instance.GetIlogger()?.GetStr("EditorHoverTooltip_Description_DropItemName"),
                            LstFileNames = new List<string>()
                              {
                                  "equipment","stackable"
                              }
                        }, this.CreateSelector());
                    }
                }
                else if (codeArr.Count() == 1)
                {
                    CreateItemCodeBackgroundRenderers(section);

                    var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("independentdrop", itemCode);

                    //这里还可以优化下 直接显示关联的文件内容 并且关联的内部内容再次允许提示和跳转

                    return new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, new ItemCodeHoverInfoDefault
                    {
                        Description = AppSetting.Instance.GetIlogger()?.GetStr("EditorHoverTooltip_Description_DropListName"),
                    }, this.CreateSelector());

                    //etc/independentdrop.lst 去这里查找编号
                }
                else
                {
                    return null;
                }
            }
            return null;
        }

        #endregion 独立掉落解析

        #region 副本接口解析

        private bool IsUicontrols(int lineNumber)
        {
            if (File.FileType == PvfFileType.ui)
            {
                if (CheckTopSectionTextName(lineNumber, "[ui controls]", out int outLineNumber))
                {
                    if (Document.LineCount > outLineNumber)
                    {
                        var text = Document.GetText(Document.GetLineByNumber(outLineNumber + 1));
                        if (!string.IsNullOrEmpty(text))
                        {
                            var te = text.Replace(" ", "").Replace("\t", "");
                            switch (text.Replace(" ", "").Replace("\t", ""))
                            {
                                case "`[switchbox]`":
                                case "`[balloon]`":
                                    return true;

                            }
                    
                        }
                    }
                }
            }
            return false;
        }

        private ToolTipViewModelBase ParsingUiControls(int offSet, DocumentLine line)
        {
            var section = Editor.GetHigSectionAndIndex(Dot.Desktop.Enums.HighlightingType.Digits, line, offSet, out int index);
            if (section == null)
            {
                return null;
            }

            if (index != 4)
            {
                return null;
            }

            var document = Editor.Document;
            ItemCodeHoverInfoBase info = null;
            string sectionText = document.GetText(section);
            if (sectionText == "-1") return null;

            if (!int.TryParse(sectionText, out int itemCode)) return null;

            var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("dungeon", itemCode);

            //构建背景渲染器
            CreateItemCodeBackgroundRenderers(section);
            info = new ItemCodeHoverInfoDefault
            {
                Description = AppSetting.Instance.GetIlogger().GetStr("EditorHoverTooltip_Description_DungeonInterface"),
            };
            //构建VM
            ToolTipViewModel_ItemCodeHoverTooltip vm = new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, info, this.CreateSelector());
            return vm;
        }

        #endregion 副本接口解析

        #region [special passive object item] 解析

        private ToolTipViewModelBase Parsing_special_passive_object_item(int offSet, DocumentLine line)
        {
            var section = Editor.GetHigSectionAndIndex(Dot.Desktop.Enums.HighlightingType.Digits, line, offSet, out int index);
            if (section == null)
            {
                return null;
            }

            if (index <= 2)
            {
                return null;
            }
            if (index % 2 == 0)
            {
                return null;
            }
            var document = Editor.Document;
            ItemCodeHoverInfoBase info = null;
            string sectionText = document.GetText(section);
            if (sectionText == "-1") return null;

            if (!int.TryParse(sectionText, out int itemCode)) return null;

            var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("equipment", itemCode);
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Pvf.ListFileTable.ItemCodeConvertFilePath("stackable", itemCode);
            }
            //构建背景渲染器
            CreateItemCodeBackgroundRenderers(section);
            info = new ItemCodeHoverInfoDefault
            {
                Description = AppSetting.Instance.GetIlogger()?.GetStr("EditorHoverTooltip_Description_SpecialPassiveObjectItem"),
            };
            //构建VM
            ToolTipViewModel_ItemCodeHoverTooltip vm = new ToolTipViewModel_ItemCodeHoverTooltip(filePath, itemCode, info, this.CreateSelector());
            return vm;
        }

        #endregion [special passive object item] 解析

        /// <summary>
        /// 检查当前行的父标签是否与之匹配
        /// 验证父标签时 记得父标签树level不能再次小于0
        /// </summary>
        private bool CheckParentSection(int lineNumber, string parentSectionName, string currentSectionName)
        {
            foreach (var row in Editor.FoldingStrategyBaseHelper.lineNumberSectionDic.ToArray())
            {
                if (row.Key < lineNumber)
                {
                    //这里解析有待提升 因为这样解析太慢了！ 推荐直接从文件进行反编译判断！
                    if (!string.IsNullOrEmpty(currentSectionName))
                    {
                        if (row.Value != currentSectionName && row.Value == parentSectionName)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (row.Value == parentSectionName)
                        {
                            return true;
                        }
                        break;
                    }
                }
            }
            return false;
        }

        private string GetParentSection(DocumentLine line, out int lineNumber)
        {
            lineNumber = line.LineNumber;
            if (Editor == null || Editor.FoldingStrategyBaseHelper == null)
            {
                lineNumber = -1;
                return null;
            }
            foreach (var row in Editor.FoldingStrategyBaseHelper.lineNumberSectionDic.ToArray())
            {
                if (row.Key < lineNumber)
                {
                    lineNumber = row.Key;
                    return row.Value;
                }
            }
            lineNumber = -1;
            return null;
        }

        /// <summary>
        /// 检查顶部是否有指定的SectionText
        /// </summary>
        /// <param name="lineNumber"></param>
        /// <param name="sectionText"></param>
        /// <returns></returns>
        public bool CheckTopSectionTextName(int lineNumber, string sectionText, out int outLineNumber)
        {
            outLineNumber = -1;
            if (Editor.FoldingStrategyBaseHelper.HigSectionDic != null)
            {
                foreach (var item in Editor.FoldingStrategyBaseHelper.HigSectionDic.ToArray())
                {
                    if (item.Key < lineNumber)
                    {
                        if (item.Value.Value == sectionText)
                        {
                            outLineNumber = item.Key;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        #endregion 创建 代码提示

        /// <summary>
        /// 构建背景渲染器
        /// </summary>
        private void CreateItemCodeBackgroundRenderers(HighlightedSection section)
        {
            var itemCodeBackgroundRenderers = new ItemCodeBackgroundRenderers();

            itemCodeBackgroundRenderers.ItemTextSegment = new TextSegment()
            {
                StartOffset = section.Offset,
                EndOffset = section.EndOffset,
                Length = section.Length
            };

            Editor.TextArea.TextView.BackgroundRenderers.Add(itemCodeBackgroundRenderers);

            //Editor.TextArea.TextView.Redraw(ItemCodeBackgroundRenderers.ItemTextSegment);
        }

        //关闭提示
        private void TryClose()
        {
            if (ToolTip != null)
            {
                var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
                if (isCtrl) { return; }
                if (Editor != null)
                {
                    foreach (var item in Editor.TextArea.TextView.BackgroundRenderers.ToArray())
                    {
                        if (item is ItemCodeBackgroundRenderers)
                        {
                            Editor.TextArea.TextView.BackgroundRenderers.Remove(item);
                            //AppCore.Logger.Error("remove");
                        }
                    }
                }

                ToolTip.IsOpen = false;
            }
            //this.ToolTip.IsOpen = false;
        }

        public void Dispose()
        {
            TryClose();
            Editor.TextArea.TextView.MouseHover -= TextView_MouseHover;
            Editor.TextArea.TextView.MouseHoverStopped -= TextView_MouseHoverStopped;
            Editor.TextArea.TextView.MouseLeftButtonDown -= TextView_MouseLeftButtonDown;
            Editor.Unloaded -= Editor_Unloaded;
            this.ToolTip.MouseLeave -= ToolTip_MouseLeave;
            ToolTip.MouseEnter -= ToolTip_MouseEnter;
            App.Current.MainWindow.Deactivated -= MainWindow_Deactivated;
            ToolTip.DataContext = null;
            this.ToolTip = null;
        }
    }
}
