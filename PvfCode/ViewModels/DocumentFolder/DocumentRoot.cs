using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Utils.Extensions;
using DevExpress.Xpf.Docking;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.ViewModels.DocumentFolder.Enums;
using PvfCode.ViewModels.DocumentFolder.SearchViewModels;
using PvfCode.ViewModels.PvfDiffTool;
using PvfCode.ViewModels.Store;
using PvfCode.Views.ImportViews;
using Swordfish.NET.Collections;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Utools;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class DocumentRoot : ViewModelBase
    {
        public ObservableCollection<DocumentBase> Documents { get; set; }

        /// <summary>
        /// 文档组 全局搜索管理器
        /// </summary>
        public DocumentsSearchManager DocumentsSearchManager { get; set; }

        public DocumentRoot()
        {
            DocumentsSearchManager = new();
            this.Documents = new();
            ThemeSwitcher.Instance.PvfCodeThemeChangedEvent += Instance_PvfCodeThemeChangedEvent;
        }

        public DocumentBase GetDocument(string filePath)
        {
            var re = Documents.FirstOrDefault(it => it.DocumentPath == filePath);
            return re == null ? null : re;
        }

        /// <summary>
        /// 主题发生改变 应用文档
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void Instance_PvfCodeThemeChangedEvent()
        {
            foreach (PvfFileDocument document in this.Documents.Where(it => it is PvfFileDocument))
            {
                document.SetIHighlighting();
                //避免替换框 这一行切换主题后不显示的BUG 至于为什么会发生这种情况 还不清楚 似乎么有必要花太多时间去了解
                if (document.IsActive && document.SearchPanel.Visibility)
                {
                    document.SearchPanel.ShowReplacePanel = false;
                    document.SearchPanel.ShowReplacePanel = true;
                }
            }
        }

        public void AddDocument(PvfFile file, bool gotoNode = false)
        {
            //new Services.ScriptFileCompiler(AppCore.ViewModelBase.PVF).DecompileDic(file);

            if (file == null)
            {
                return;
            }
            if (this.CheckIsOpen(file.FileName, out DocumentBase? doc))
            {
                doc.IsActive = true;
            }
            else
            {
                var docu = new PvfFileDocument(file)
                {
                    DocumentPath = file.FileName
                };
                this.Documents.Add(docu);
                docu.IsActive = true;
            }
            if (gotoNode)
            {
                Task.Run(() =>
                {
                    App.Current.Dispatcher.BeginInvoke(() =>
                    {
                        AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(file.FileName);
                    });
                });
            }
        }

        public void AddDocument(string filePath, bool gotoNode = false)
        {
            var file = AppCore.ViewModelBase.PVF.GetFile(filePath);
            if (file == null)
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), filePath), true); return;
            }
            AddDocument(file, gotoNode);
        }

        /// <summary>
        /// 向文档组 添加自定义控件
        /// </summary>
        /// <param name="pvfFileDocumentType"></param>
        public DocumentBase AddControl(PvfFileDocumentType pvfFileDocumentType)
        {
            if (this.CheckIsOpen(PvfFileDocumentTypeToString(pvfFileDocumentType), out var doc))
            {
                doc.IsActive = true;
                return doc;
            }
            switch (pvfFileDocumentType)
            {
                case PvfFileDocumentType.书签商店:
                    doc = OpenStoreListView(StoreType.书签);
                    break;

                case PvfFileDocumentType.起始页:
                    doc = new DocumentIndexViewModel();
                    break;

                case PvfFileDocumentType.PVF差异比较器:
                    doc = new PvfDiffToolViewModel();
                    break;

                case PvfFileDocumentType.商店:
                    doc = OpenStoreListView(StoreType.书签);

                    break;

                case PvfFileDocumentType.发布:
                    doc = new ViewPvfReleaseViewModel();

                    break;

                case PvfFileDocumentType.导入文件:

                    doc = new ViewImportFilesViewModel();
                    break;

                case PvfFileDocumentType.chatGPT:
                    doc = new ChatGPTDocumentVm();
                    break;

                default:
                    break;
            }

            if (doc == null)
            {
                return null;
            }
            this.Documents.Add(doc);
            doc.IsActive = true;
            return doc;
        }

        //根据文档类型判断文档名称
        private string PvfFileDocumentTypeToString(PvfFileDocumentType pvfFileDocumentType)
        {
            switch (pvfFileDocumentType)
            {
                case PvfFileDocumentType.宏商店:
                case PvfFileDocumentType.商店:
                case PvfFileDocumentType.书签商店:
                    return AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_ExtensionStore");

                case PvfFileDocumentType.起始页:

                    return AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_StartPage");

                case PvfFileDocumentType.PVF差异比较器:
                    return AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_PvfDiff");

                case PvfFileDocumentType.发布:

                    return AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_Publish");

                case PvfFileDocumentType.chatGPT:

                    return PvfFileDocumentType.chatGPT.ToString();
            }
            return "";
        }

        /// <summary>
        /// 打开商店
        /// </summary>
        /// <param name="storeType"></param>
        public DocumentBase OpenStoreListView(StoreType storeType)
        {
            if (this.CheckIsOpen(AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_ExtensionStore"), out var doc))
            {
                doc.IsActive = true;
                this.Documents.Remove(doc);
            }
            var newDoc = new StoreListViewModel(storeType);
            this.Documents.Add(newDoc);
            newDoc.IsActive = true;
            return newDoc;
        }

        public void BookMarkOpenDocument(string filePath)
        {
            if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadPvfPackFirst")); return;
            }
            if (string.IsNullOrEmpty(System.IO.Path.GetExtension(filePath)))
            {
                BookMarkGoToNode(filePath);
            }
            else
            {
                this.AddDocument(filePath, AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.Any(filePath));
            }
        }

        public void BookMarkGoToNode(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            filePath = filePath.ToLower();
            if (AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.Any(filePath))
            {
                AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(filePath);
            }
            else
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PathNotExist"), filePath));
            }
        }

        public bool CheckIsOpen(string filePath, out DocumentBase? docu)
        {
            docu = this.Documents.FirstOrDefault(it => it.DocumentPath == filePath);
            return docu != null;
        }

        /// <summary>
        /// 更改编辑器高亮语法
        /// </summary>
        public void ChangedTextEditorIHighlightingDefinition()
        {
        }

        /// <summary>
        /// 关闭文档前事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void DockItemClosing(object sender, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            if (e.Item.DataContext is KeyValuePair<string, PvfFileDocument>)
            {
                UiCloseDocumentPanel(e.Item.DataContext, e);
            }
            else if (e.Item is DevExpress.Xpf.Docking.FloatGroup)
            {
                var list = new List<BaseLayoutItem>();
                GetAllItems(e.Item, list);
                foreach (var item in list)
                {
                    UiCloseDocumentPanel(item.DataContext, e);
                }
            }
            else
            {
                e.Cancel = true;
            }
        }

        /// <summary>
        /// 获取浮动面板的 子项目
        /// </summary>
        /// <param name="item"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public List<BaseLayoutItem> GetAllItems(BaseLayoutItem item, List<BaseLayoutItem> list)
        {
            if (item is LayoutGroup group)
                foreach (var child in group.Items)
                    GetAllItems(child, list);
            else
                list.Add(item);

            return list;
        }

        [Command]
        public void OnDocumentClose(DocumentPanel panel)
        {
            var content = (DocumentBase)panel.Content;
            if (this.Documents.Any(it => it.DocumentPath == content.DocumentPath))
            {
                OnClose(content);
                panel = null;
            }
            //var s = panel;
        }

        [Command]
        public void OnClose(DocumentBase doc)
        {
            if (doc is PvfFileDocument fileDoc)
            {
                if (!AppCore.IsSaveAllDocument && fileDoc.TextIsChanged)
                {
                    if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_CloseCurrentDocumentDialog")) != MessageResult.Yes)
                    {
                        return;
                    }
                }
                DocumentNavigationService.Instance.Remove(fileDoc.FullPath);
            }
            doc.Dispose();
            if (this.Documents.Contains(doc))
            {
                this.Documents.Remove(doc);
            }
            else
            {
                //例如导入页面
                AppCore.ViewModelBase.DockLayoutManagerService.ClosePanel(doc);
            }
        }

        private void UiCloseDocumentPanel(object dataContext, DevExpress.Xpf.Docking.Base.ItemCancelEventArgs e)
        {
            var page = (DocumentBase)dataContext;
            if (this.CheckIsOpen(page.DocumentPath, out var docu))
            {
                if (!AppCore.IsSaveAllDocument)
                {
                    if (page is PvfFileDocument doc && doc.TextIsChanged)
                    {
                        if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_CloseCurrentDocumentDialog")) != MessageResult.Yes)
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                }

                //移除导航信息
                if (page.DocumentType == PvfFileDocumentType.PVF文档)
                {
                    DocumentNavigationService.Instance.Remove((page as PvfFileDocument).FullPath);
                }
                //修复 关闭文档时提示框：当前文档尚未保存，您确定要继续关闭吗？ 点击否后文档消失的问题
                page.Dispose();

                this.Documents.Remove(page);
            }
        }

        /// <summary>
        /// 关闭指定文档
        /// </summary>
        /// <param name="filePath"></param>
        public void RemoveDocument(string filePath, bool isShowDialog)
        {
            if (CheckIsOpen(filePath, out var docu))
            {
                if (isShowDialog)
                {
                    if (docu is PvfFileDocument doc && doc.TextIsChanged)
                    {
                        if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_CloseCurrentDocumentDialog")) != MessageResult.Yes)
                        {
                            return;
                        }
                    }
                }
                docu.Dispose();
                this.Documents.Remove(docu);
            }
        }

        public void FloatDocument(DocumentBase doc)
        {
            AppCore.ViewModelBase.DockLayoutManagerService.Float(doc);
        }

        /// <summary>
        /// 检查是否有未保存的文档
        /// </summary>
        /// <returns></returns>
        public bool CheckNotSavedDocumentIsAny()
        {
            return this.Documents.Any(it => it is PvfFileDocument doc && doc.TextIsChanged);
        }

        /// <summary>
        /// 获取未保存的文件集合
        /// </summary>
        /// <returns></returns>
        public List<string> GetNotSaveFiles()
        {
            return this.Documents.Where(it => it is PvfFileDocument doc && doc.TextIsChanged).Select(it => ((PvfFileDocument)it).FullPath).ToList();
        }

        /// <summary>
        /// 批量关闭制定文档
        /// </summary>
        /// <param name="filePaths"></param>
        public void RemoveDocuments(IEnumerable<string> filePaths)
        {
            AppCore.IsSaveAllDocument = true;

            foreach (string filePath in filePaths)
            {
                RemoveDocument(filePath, false);
            }
            AppCore.IsSaveAllDocument = false;
        }

        //保存所有已打开并且已修改的文档
        public void SaveAllDocument()
        {
            foreach (PvfFileDocument item in this.Documents.Where(it => it is PvfFileDocument))
            {
                if (item.TextIsChanged)
                {
                    item.OnSave();
                }
            }
        }

        public void Clear()
        {
            DocumentNavigationService.Instance.Clear();
            DocumentsSearchManager.Clear();
            foreach (var item in Documents)
            {
                item.Dispose();
            }
            this.Documents.Clear();
            //this.Documents.Dispose();
        }
    }
}