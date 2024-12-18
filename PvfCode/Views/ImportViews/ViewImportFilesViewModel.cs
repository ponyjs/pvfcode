using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Models.Pvf.ImportModels;
using PvfCode.ViewModels;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.ViewModels.DocumentFolder.Enums;
using SevenZip;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Views.ImportViews
{
    public class ViewImportFilesViewModel : DocumentBase
    {
        private ConcurrentDictionary<string, ImportFileItem> DiskFilesDic;

        /// <summary>
        /// 是否从7ZIP文件导入
        /// </summary>
        public bool Is7zip
        {
            get { return GetProperty(() => Is7zip); }
            set { SetProperty(() => Is7zip, value, Is7zipChanged); }
        }

        /// <summary>
        /// 7Z文件路径记录
        /// </summary>
        public string FilePathFrom7zip { get; set; }

        private void Is7zipChanged()
        {
            this.TreeViewModel.Clear();
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ViewImportFilesViewModel() : base("导入文件")
        {
            this.DocumentType = ViewModels.DocumentFolder.Enums.PvfFileDocumentType.导入文件;

            TreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.ImportFiles);
            Clear();
            TreeViewModel.EventDropFile += TreeViewModel_EventDropFile;
            this.TreeViewModel.EventOpenDocumenting += TreeViewModel_EventOpenDocumenting;
        }

        [Command]
        public void Loaded()
        {
            AppCore.ViewModelBase.DockLayoutManagerService.SetFloatPanelAutoHeight(this, System.Windows.SizeToContent.Manual);
        }

        /// <summary>
        /// 打开本地文档
        /// </summary>
        /// <param name="treeFile"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void TreeViewModel_EventOpenDocumenting(PvfTreeFileBase treeFile)
        {
            try
            {
                if (!(treeFile is PvfTreeFileImport))
                {
                    return;
                }
                var tree = (PvfTreeFileImport)treeFile;
                string text = "";
                if (this.Is7zip)
                {
                    var bytes = Get7zipFileText(tree?.ImportItem?.FullPath);
                    if (bytes != null && bytes.Length > 0)
                    {
                        text = Encoding.GetEncoding((int)AppSetting.Instance.PvfConfig.DefaultEncoding).GetString(bytes).TrimEnd(new char[1]);
                    }
                }
                else
                {
                    string? filePath = tree?.ImportItem?.FullPath;
                    var bytes = System.IO.File.ReadAllBytes(filePath);
                    text = Encoding.GetEncoding((int)AppSetting.Instance.PvfConfig.DefaultEncoding).GetString(bytes).TrimEnd(new char[1]);
                }

                AppCore.ShowDefaultScriptEditorWindow(new ViewScriptEditorViewModel(tree?.ImportItem?.FullPath, text)
                {
                    IsReadOnly = true
                }, App.Current.MainWindow);
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
        }

        private void Clear()
        {
            TreeViewModel.Clear();
            DiskFilesDic = null;
            DiskFilesDic = new();
        }

        public PvfTreeViewModel TreeViewModel { get; set; }

        public ImportConfig Config
        {
            get
            {
                return AppSetting.Instance.PvfConfig.ImportConfig;
            }
        }

        /// <summary>
        /// 选择本地文件集
        /// </summary>
        [Command]
        public void SelectDiskFiles()
        {
            var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
            {
                Title = AppSetting.Instance.GetIlogger().GetStr("mess_SelectFileToImport"),
                IsFolderPicker = false,
                Multiselect = true,
                AllowPropertyEditing = true,
                EnsurePathExists = true,
                EnsureValidNames = true,
            };
            if (this.Is7zip)
            {
                dialog.Multiselect = false;
                dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger()?.GetStr("mess_7zFile"), ".7z"));
            }

            if (dialog.ShowDialog(App.Current.MainWindow) == CommonFileDialogResult.Ok)
            {
                LoadMain(dialog.FileNames);
            }
        }

        /// <summary>
        /// 拖放文件完成事件
        /// </summary>
        /// <param name="files"></param>
        private void TreeViewModel_EventDropFile(IEnumerable<string> files)
        {
            LoadMain(files);
        }

        private async void LoadMain(IEnumerable<string> files)
        {
            if (files == null || files.Count() == 0)
            {
                return;
            }
            if (this.Is7zip)
            {
                var zipFilePath = files.ToList()[0];
                var ex = System.IO.Path.GetExtension(zipFilePath);
                if (string.IsNullOrEmpty(ex) || ex.ToLower() != ".7z")
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseDrag7zFile"));
                    return;
                }
                this.TreeViewModel.TreeGroupData.Loading = true;
                this.TreeViewModel.Clear();//压缩包载入前清空树
                FilePathFrom7zip = zipFilePath;
                var items = await Task.Run(() => Load7zipFile(zipFilePath));
                if (items != null && items.Count > 0)
                {
                    await this.TreeViewModel.TreeGroupData.ImportFilesCreateTrees(items, Config.TargetPath, this.Is7zip);
                }
                this.TreeViewModel.TreeGroupData.Loading = false;
            }
            else
            {
                this.TreeViewModel.TreeGroupData.Loading = true;
                var newFiles = await Task.Run(() => LoadDiskFiles(files.ToList()));
                if (newFiles != null)
                {
                    await this.TreeViewModel.TreeGroupData.ImportFilesCreateTrees(newFiles, Config.TargetPath);
                    if (AppSetting.Instance.TreeSetting.ImportTreeListAutoExpandAllNodes)
                    {
                        await App.Current.Dispatcher.BeginInvoke(() =>
                           {
                               this.TreeViewModel.Service.ExpandAllNodes();
                           });
                    }
                }
                this.TreeViewModel.TreeGroupData.Loading = false;
            }
        }

        /// <summary>
        /// 导入目标路径 改变
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async void TargetPath_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            var imports = this.TreeViewModel.TreeGroupData.GetAllImportItems();
            if (imports == null) return;
            this.TreeViewModel.TreeGroupData.Loading = true;
            this.TreeViewModel.TreeGroupData.Clear();
            await this.TreeViewModel.TreeGroupData.ImportFilesCreateTrees(imports, Config.TargetPath, this.Is7zip);
            this.TreeViewModel.TreeGroupData.Loading = false;
        }

        private async Task<IEnumerable<ImportFileItem>> LoadDiskFiles(List<string> diskFiles)
        {
            string dir = diskFiles[0].Remove(diskFiles[0].LastIndexOf('\\'));
            ConcurrentDictionary<string, ImportFileItem> newFiles = new();

            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = 2000,
            };

            await Parallel.ForEachAsync(diskFiles, options, async (path, ct) =>
            {
                if (Directory.Exists(path))//是目录
                {
                    var directoryInfo = new DirectoryInfo(path);
                    var files = directoryInfo.GetFiles("*.*", SearchOption.AllDirectories);
                    await Parallel.ForEachAsync(files, options, async (t, ct2) =>
                   {
                       AddDiskFilesDic(t.FullName, dir, newFiles);
                   });
                }
                else if (File.Exists(path))
                {
                    AddDiskFilesDic(path, dir, newFiles);
                }
            });
            if (newFiles.Count > 0)
            {
                //this.DiskFilesDic.AddRange(newFiles.ToArray());
                return newFiles.Values;
            }
            return null;
        }

        private void AddDiskFilesDic(string filePath, string dir, ConcurrentDictionary<string, ImportFileItem> newFIles)
        {
            if (!newFIles.ContainsKey(filePath))
            {
                newFIles.TryAdd(filePath, new ImportFileItem(filePath, dir));
            }
        }

        /// <summary>
        /// 选择7Z压缩包
        /// </summary>
        public void SelectDisk7zFile()
        {
            var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
            {
                Title = AppSetting.Instance.GetIlogger().GetStr("mess_Select7zFileSavePath"),
                IsFolderPicker = false,
                Multiselect = false

                //fi= "7Z压缩包 (*.7z)|*.7z"
            };
            dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger().GetStr("mess_7zFile"), ".7z"));
            //dialog.DefaultFileName = "Script.7z";
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
            }
        }

        /// <summary>
        /// 清空所有文件
        /// </summary>
        [Command]
        public void OnClearAllFiles()
        {
            this.TreeViewModel.Clear();
            this.DiskFilesDic = null;
            this.DiskFilesDic = new();
        }

        [Command]
        public void OnImportStart()
        {
            var importItems = this.TreeViewModel.TreeGroupData.GetAllImportItems();
            if (importItems == null || importItems.Count == 0)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_NoFileCanBeImported"), true);
                return;
            }
            Config.SourceFiles = importItems.ToHashSet();
            if (this.Is7zip)
            {
                if (Config.SourceFiles.Count > 10000)
                {
                    if (AppCore.Logger.ShowDialog(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportFileCountMoreThan10000")) != MessageResult.Yes)
                    {
                        return;
                    }
                }
            }
            _ = AppCore.ViewModelBase.PVF.ImportFiles(this.Config, this.Is7zip, this.FilePathFrom7zip);
            _ = AppSetting.Instance.SaveSetting();
            //AppCore.ViewModelBase.RootDocument.RemoveDocument(PvfFileDocumentType.导入文件.ToString(), false);
            AppCore.ViewModelBase.DockLayoutManagerService.ClosePanel(this);
        }

        [Command]
        public void OnSelectTarget()
        {
            var dir = AppCore.SelectPvfFolderPath(App.Current.MainWindow);
            if (dir != null)
            {
                this.Config.TargetPath = dir;
            }
        }

        /// <summary>
        /// 加载7Z文件并读取文件内容
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public ConcurrentBag<ImportFileItem> Load7zipFile(string filePath)
        {
            string dllPath = Environment.Is64BitProcess ?
Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z64.dll")
   : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z.dll");
            SevenZipBase.SetLibraryPath(dllPath);
            ConcurrentBag<ImportFileItem> items = new();
            using (SevenZipExtractor sevenZipExtractor = new SevenZipExtractor(filePath))
            {
                ReadOnlyCollection<ArchiveFileInfo> archiveFileData = sevenZipExtractor.ArchiveFileData;
                foreach (var info in archiveFileData)
                {
                    items.Add(new ImportFileItem(info.FileName, string.Empty, info.Index));
                }
            }
            return items;
        }

        private byte[] Get7zipFileText(string filePath)
        {
            string dllPath = Environment.Is64BitProcess ?
Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z64.dll")
: Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "7z.dll");
            SevenZipBase.SetLibraryPath(dllPath);
            using (SevenZipExtractor extr = new SevenZipExtractor(this.FilePathFrom7zip))
            {
                var arr = extr.ArchiveFileData.ToList();
                var item = arr.Find(it => it.FileName == filePath);
                using (var mem = new MemoryStream())
                {
                    extr.ExtractFile(item.Index, mem);
                    //extr.ExtractFile(archiveFileInfo.FileName, mem);
                    //System.IO.File.WriteAllText(mem);
                    //string shortFileName = Path.GetFileName(archiveFileInfo.FileName);
                    return mem.ToArray();

                    //return  Utools.BytesHelper.BytesToString(content);
                    //var g = text;
                    //...
                }
            }
        }

        public override void Dispose()
        {
            this.Clear();
            TreeViewModel.EventDropFile -= TreeViewModel_EventDropFile;
            this.TreeViewModel.EventOpenDocumenting -= TreeViewModel_EventOpenDocumenting;
        }
    }
}