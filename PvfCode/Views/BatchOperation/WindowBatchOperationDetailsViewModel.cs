using Collections.Pooled;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PvfCode.Views.BatchOperation
{
    public class WindowBatchOperationDetailsViewModel : ViewModelBase
    {
        public PvfTreeViewModel SuccessTreeViewModel { get; set; }
        public PvfTreeViewModel ErrorTreeViewModel { get; set; }
        private IEnumerable<string> SuccessFiles { get; set; }
        private IEnumerable<string> ErrorFiles { get; set; }

        public WindowBatchOperationDetailsViewModel(IEnumerable<string> successFiles, IEnumerable<string> errorFiles)
        {
            this.ErrorFiles = errorFiles;
            this.SuccessFiles = successFiles;
            this.SuccessTreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.BatchOperationLog);
            this.ErrorTreeViewModel = new PvfTreeViewModel(ViewModels.TreeFolder.TreeViewType.BatchOperationLog);
        }

        public void Loaded()
        {
            _ = this.SuccessTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(SuccessFiles));
            _ = this.ErrorTreeViewModel.TreeGroupData.CreateTrees(new PooledList<string>(ErrorFiles));
        }

        /// <summary>
        ///导出路径到txt
        /// </summary>
        /// <param name="isError">是错误集</param>
        [Command]
        public async void ImportFilesForTxt(bool isError)
        {
            IEnumerable<string> files;
            string saveFileName = "ErrorList_" + Utools.TimeHelper.ToLogTime(DateTime.Now);
            if (isError)
            {
                files = this.ErrorTreeViewModel.TreeGroupData.GetAllFilePaths();
            }
            else
            {
                files = this.SuccessTreeViewModel.TreeGroupData.GetAllFilePaths();
                saveFileName = "SuccessList_" + Utools.TimeHelper.ToLogTime(DateTime.Now);
            }
            if (files.Any())
            {
                var text = string.Join("\r\n", files);

                var filter = $"{AppSetting.Instance.GetIlogger()?.GetStr("WindowBatchOperationDetails_Title")} (*.txt)|*.txt";

                Microsoft.Win32.SaveFileDialog openFileDialog = new Microsoft.Win32.SaveFileDialog()
                {
                    Filter = filter,
                    FileName = saveFileName
                };
                var openResult = openFileDialog.ShowDialog();
                if (openResult.HasValue && openResult.Value)
                {
                    await System.IO.File.WriteAllTextAsync(openFileDialog.FileName, text);
                }
            }
        }

        public void Clear()
        {
            this.SuccessTreeViewModel.Clear();
            this.ErrorTreeViewModel.Clear();
            this.SuccessFiles = null;
            this.ErrorFiles = null;
        }
    }
}