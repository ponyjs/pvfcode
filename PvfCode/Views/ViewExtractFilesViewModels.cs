using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Microsoft.WindowsAPICodePack.Dialogs;
using PvfCode.Dot;
using PvfCode.Services.ExtractFilesModel;
using PvfCode.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PvfCode.Views
{
    public class ViewExtractFilesViewModels : ViewModelBase, IDisposable
    {

        public PvfTreeViewModel TreeViewModel { get; set; }

        public ExtractConfig Config
        {
            get { return AppSetting.Instance.PvfConfig.ExtractConfig; }
        }

        private readonly Action Close;
        private IEnumerable<string> TempFiles;

        private readonly PvfGroup Pvf;

        /// <summary>
        /// 是否为差异比较器提取
        /// </summary>
        public bool IsDiffExtract
        {
            get { return GetProperty(() => IsDiffExtract); }
            set { SetProperty(() => IsDiffExtract, value); }
        }
        public bool IsLoading
        {
            get { return GetProperty(() => IsLoading); }
            set { SetProperty(() => IsLoading, value); }
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ViewExtractFilesViewModels(Action close, IEnumerable<string> files = null)
        {
            this.Pvf = AppCore.ViewModelBase.PVF;
            TempFiles = files;
            this.Close = close;
            this.TreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.ExtractFiles);
            if (!this.Config.ExtractTo7zip)
            {
                //设定默认提取目录
                if (string.IsNullOrEmpty(this.Config.TargetPath))
                {
                    this.Config.TargetPath = AppCore.ViewModelBase.PVF.PvfPackDefaultExtractDir;
                }
            }
        }

        /// <summary>
        /// 差异比较器提取 构造函数
        /// </summary>
        public ViewExtractFilesViewModels(Action close, PvfGroup pvf, IEnumerable<string> files = null)
        {
            IsDiffExtract = true;
            this.Pvf = pvf;
            TempFiles = files;
            this.Close = close;
            this.TreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.ExtractFiles);
            if (!this.Config.ExtractTo7zip)
            {
                //设定默认提取目录
                if (string.IsNullOrEmpty(this.Config.TargetPath))
                {
                    this.Config.TargetPath = AppCore.ViewModelBase.PVF.PvfPackDefaultExtractDir;
                }
            }
        }

        private ViewExtractFiles Win;

        public async void Loaded(object sender)
        {
            Win = (ViewExtractFiles)sender;
            Win.SizeToContent = System.Windows.SizeToContent.Manual;
            if (this.TempFiles != null && this.TempFiles.Count() > 0)
            {
                IsLoading = true;
                await this.TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(this.TempFiles));
                IsLoading = false;

                this.TempFiles = null;
            }
        }

        /// <summary>
        /// 选择要提取的文件
        /// </summary>
        /// <param name="isSearchResult">是否从搜索结果选择</param>
        [Command]
        public async void SelectedFiles(bool isSearchResult)
        {
            var files = AppCore.SelectPvfFileList(isSearchResult ? ViewModels.TreeFolder.TreeViewType.SearchResult : ViewModels.TreeFolder.TreeViewType.FileList);
            if (files != null)
            {
                IsLoading = true;

                await this.TreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(files), this.Pvf);
                IsLoading = false;

            }
        }

        /// <summary>
        /// 选择提取目录
        /// </summary>
        [Command]
        public void OnSelectTargetPath()
        {
            if (Config.ExtractTo7zip)
            {
                var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonSaveFileDialog
                {
                    Title = AppSetting.Instance.GetIlogger().GetStr("mess_Select7zFileSavePath"),

                    //fi= "7Z压缩包 (*.7z)|*.7z"
                };
                dialog.Filters.Add(new CommonFileDialogFilter(AppSetting.Instance.GetIlogger()?.GetStr("mess_7zFile"), ".7z"));
                dialog.DefaultFileName = "Script.7z";

                if (dialog.ShowDialog(Win) == CommonFileDialogResult.Ok)
                {
                    this.Config.TargetPath = dialog.FileName;
                }
            }
            else
            {
                var dialog = new CommonOpenFileDialog
                {
                    IsFolderPicker = true,
                    Title = AppSetting.Instance.GetIlogger().GetStr("Title_SelectFolder")
                };
                CommonFileDialogResult result = dialog.ShowDialog(Win);
                if (result == CommonFileDialogResult.Ok)
                {
                    this.Config.TargetPath = dialog.FileName;
                }
            }
        }

        [Command]
        public void OnClearAllFiles()
        {
            this.TreeViewModel.Clear();
        }

        /// <summary>
        /// 开始提取
        /// </summary>
        [Command]
        public async void OnExtractStart()
        {
            this.Config.SourceFiles = this.TreeViewModel.TreeGroupData.GetAllFilePaths().ToHashSet();
            var checkStatus = CheckError();
            if (checkStatus.IsError)
            {
                AppCore.ShowMsg(checkStatus.Msg, true);
                return;
            }

            _ = this.Pvf.ExtractFiles(this.Config);
            await AppSetting.Instance.SaveSetting();
            this.Close?.Invoke();
        }

        private ResultData CheckError()
        {
            ResultData re = new ResultData();
            if (string.IsNullOrEmpty(this.Config.TargetPath))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_InvalidSavePath");
                return re;
            }
            if (Config.SourceFiles == null || Config.SourceFiles.Count == 0)
            {
                re.Msg =AppSetting.Instance.GetIlogger().GetStr("mess_PleaseSelectFileToExtract");
                return re;
            }
            //过滤文件
            if (Config.FileTypes != null && Config.FileTypes.Count > 0)
            {
                var newFiles = new List<string>();
                var has = Config.FileTypes.ToHashSet();
                if (Config.RemoveOrKeepFileType == Models.Pvf.Enums.RemoveOrKeepFileType.保留)
                {
                    foreach (var file in Config.SourceFiles)
                    {
                        if (has.Contains(System.IO.Path.GetExtension(file)))
                        {
                            newFiles.Add(file);
                        }
                    }
                }
                else
                {
                    foreach (var file in Config.SourceFiles)
                    {
                        if (!has.Contains(System.IO.Path.GetExtension(file)))
                        {
                            newFiles.Add(file);
                        }
                    }
                }

                if (newFiles.Count == 0)
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_NoFileCanBeExtractedAfterFilter");
                    return re;
                }
                Config.SourceFiles = newFiles.ToHashSet();
            }
            //验证导出目录
            if (!Config.ExtractTo7zip)
            {
                string? dir = Config.TargetPath;
                if (Config.ExtractTo7zip)
                {
                    dir = System.IO.Path.GetDirectoryName(Config.TargetPath);
                    if (dir == null)
                    {
                        dir = "";
                    }
                }
                if (!System.IO.Directory.Exists(dir))
                {
                    try
                    {
                        System.IO.Directory.CreateDirectory(dir);
                    }
                    catch (Exception ex)
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ErrorWhenCreateFolder"),ex.Message) ;
                        return re;
                    }
                }
            }
            else
            {
            }
            return re;
        }

        public void Dispose()
        {
            this.TreeViewModel.Clear();
            //AppCore.Collect();
            //GC.WaitForPendingFinalizers();
            //GC.Collect();
        }
    }
}